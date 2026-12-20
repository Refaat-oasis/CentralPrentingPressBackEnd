using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CentralPress.API.Data;
using CentralPress.API.DTOs;
using CentralPress.API.Entities;
using CentralPress.API.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CentralPress.API.Services;

public class MaterialService : IMaterialService
{
    private readonly ApplicationDbContext _context;

    public MaterialService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MaterialViewModel>> GetAllAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var list = await BuildBaseMaterialQuery(activeOnly, null, null).ToListAsync(ct);

        // LOW-03: Culture-aware Arabic sorting (ar-EG)
        var culture = new CultureInfo("ar-EG");
        var comparer = StringComparer.Create(culture, false);

        return list
            .OrderBy(m => m.MaterialNameAr, comparer)
            .Select(MapToViewModel)
            .ToList();
    }

    public async Task<PagedResultViewModel<MaterialViewModel>> GetPagedAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        bool? isActive = null,
        bool activeOnly = false,
        string? unitName = null,
        CancellationToken ct = default)
    {
        int safePage = Math.Max(1, page);
        int safePageSize = Math.Clamp(pageSize, 1, 200);

        var baseQuery = BuildBaseMaterialQuery(activeOnly, search, unitName);
        int activeCount = await baseQuery.CountAsync(m => m.IsActive, ct);
        int inactiveCount = await baseQuery.CountAsync(m => !m.IsActive, ct);

        var filtered = isActive.HasValue ? baseQuery.Where(m => m.IsActive == isActive.Value) : baseQuery;
        int totalCount = isActive.HasValue ? (isActive.Value ? activeCount : inactiveCount) : activeCount + inactiveCount;

        var list = await filtered
            .OrderBy(m => m.MaterialNameAr)
            .ThenBy(m => m.MaterialId)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(ct);

        return PagedResultViewModel<MaterialViewModel>.Create(list.Select(MapToViewModel).ToList(), totalCount, safePage, safePageSize, activeCount, inactiveCount);
    }

    private IQueryable<Material> BuildBaseMaterialQuery(bool activeOnly, string? search, string? unitName)
    {
        var query = _context.Materials
            .AsNoTracking()
            .AsQueryable();

        if (activeOnly) query = query.Where(m => m.IsActive);

        if (!string.IsNullOrWhiteSpace(unitName))
        {
            string trimmedUnit = unitName.Trim();
            query = query.Where(m => m.UnitNameAr == trimmedUnit);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            string trimmed = search.Trim();
            query = query.Where(m =>
                m.MaterialNameAr.Contains(trimmed) ||
                m.UnitNameAr.Contains(trimmed));
        }

        return query;
    }

    public async Task<MaterialViewModel?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.Materials
            .FirstOrDefaultAsync(m => m.MaterialId == id, ct);
        return item == null ? null : MapToViewModel(item);
    }

    public async Task<MaterialViewModel> CreateAsync(MaterialDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.MaterialNameAr))
            throw new ArgumentException("يرجى كتابة اسم الخامة", nameof(dto.MaterialNameAr));

        var item = new Material
        {
            MaterialNameAr = dto.MaterialNameAr.Trim(),
            UnitNameAr = string.IsNullOrWhiteSpace(dto.UnitNameAr) ? "فرخ" : dto.UnitNameAr.Trim(),
            IsActive = true
        };

        _context.Materials.Add(item);
        await _context.SaveChangesAsync(ct);

        return MapToViewModel(item);
    }

    public async Task<MaterialViewModel?> UpdateAsync(int id, MaterialDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var item = await _context.Materials
            .FirstOrDefaultAsync(m => m.MaterialId == id, ct);
        if (item == null) return null;

        if (string.IsNullOrWhiteSpace(dto.MaterialNameAr))
            throw new ArgumentException("يرجى كتابة اسم الخامة", nameof(dto.MaterialNameAr));

        item.MaterialNameAr = dto.MaterialNameAr.Trim();
        item.UnitNameAr = string.IsNullOrWhiteSpace(dto.UnitNameAr) ? "فرخ" : dto.UnitNameAr.Trim();

        await _context.SaveChangesAsync(ct);
        return MapToViewModel(item);
    }

    public async Task<bool> ToggleActiveAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.Materials
            .FirstOrDefaultAsync(m => m.MaterialId == id, ct);
        if (item == null) return false;

        item.IsActive = !item.IsActive;
        await _context.SaveChangesAsync(ct);
        return item.IsActive;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.Materials
            .FirstOrDefaultAsync(m => m.MaterialId == id, ct);
        if (item == null) return false;

        item.IsActive = false;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    private static MaterialViewModel MapToViewModel(Material m) => new()
    {
        MaterialId = m.MaterialId,
        MaterialNameAr = m.MaterialNameAr,
        UnitNameAr = m.UnitNameAr,
        StandardUnitPrice = 0m,
        CategoryAr = null,
        IsActive = m.IsActive
    };
}
