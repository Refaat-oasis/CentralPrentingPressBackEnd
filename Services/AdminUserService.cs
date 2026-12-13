using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using CentralPress.API.Data;
using CentralPress.API.DTOs;
using CentralPress.API.Entities;
using CentralPress.API.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace CentralPress.API.Services;

public class AdminUserService : IAdminUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AdminUserService> _logger;

    public AdminUserService(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        IEmailService emailService,
        ITokenService tokenService,
        ILogger<AdminUserService> logger)
    {
        _userManager = userManager;
        _context = context;
        _emailService = emailService;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<List<EmployeeSummaryViewModel>> GetAllEmployeesAsync(CancellationToken cancellationToken = default)
    {
        var baseQuery = await BuildBaseEmployeesQueryAsync(null, null, cancellationToken);

        return await baseQuery
            .OrderBy(u => u.EmployeeCode)
            .Select(u => new EmployeeSummaryViewModel
            {
                Id = u.Id,
                EmployeeCode = u.EmployeeCode,
                FullName = u.FullName,
                Email = u.Email,
                PhotoUrl = u.PhotoUrl,
                JobTitleId = u.JobTitleId,
                JobTitleName = u.JobTitle != null ? u.JobTitle.TitleNameAr : "غير محدد",
                IsActive = u.IsActive,
                MustChangePassword = u.MustChangePassword,
                CreatedAtUtc = u.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResultViewModel<EmployeeSummaryViewModel>> GetPagedEmployeesAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        bool? isActive = null,
        int? jobTitleId = null,
        CancellationToken cancellationToken = default)
    {
        int safePage = Math.Max(1, page);
        int safePageSize = Math.Clamp(pageSize, 1, 200);

        var baseQuery = await BuildBaseEmployeesQueryAsync(search, jobTitleId, cancellationToken);
        int activeCount = await baseQuery.CountAsync(u => u.IsActive, cancellationToken);
        int inactiveCount = await baseQuery.CountAsync(u => !u.IsActive, cancellationToken);

        var filtered = isActive.HasValue ? baseQuery.Where(u => u.IsActive == isActive.Value) : baseQuery;
        int totalCount = isActive.HasValue ? (isActive.Value ? activeCount : inactiveCount) : activeCount + inactiveCount;

        var items = await filtered
            .OrderBy(u => u.EmployeeCode)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(u => new EmployeeSummaryViewModel
            {
                Id = u.Id,
                EmployeeCode = u.EmployeeCode,
                FullName = u.FullName,
                Email = u.Email,
                PhotoUrl = u.PhotoUrl,
                JobTitleId = u.JobTitleId,
                JobTitleName = u.JobTitle != null ? u.JobTitle.TitleNameAr : "غير محدد",
                IsActive = u.IsActive,
                MustChangePassword = u.MustChangePassword,
                CreatedAtUtc = u.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return PagedResultViewModel<EmployeeSummaryViewModel>.Create(items, totalCount, safePage, safePageSize, activeCount, inactiveCount);
    }

    private async Task<IQueryable<ApplicationUser>> BuildBaseEmployeesQueryAsync(
        string? search,
        int? jobTitleId,
        CancellationToken cancellationToken)
    {
        var developerRoleId = await _context.Roles
            .AsNoTracking()
            .Where(r => r.NormalizedName == "DEVELOPER")
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var developerUserIds = developerRoleId != null
            ? await _context.UserRoles
                .AsNoTracking()
                .Where(ur => ur.RoleId == developerRoleId)
                .Select(ur => ur.UserId)
                .ToListAsync(cancellationToken)
            : new List<string>();

        var query = _context.Users
            .AsNoTracking()
            .Where(u => u.EmployeeCode != "DEV001" && !developerUserIds.Contains(u.Id));

        if (jobTitleId.HasValue)
        {
            query = query.Where(u => u.JobTitleId == jobTitleId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            string trimmed = search.Trim();
            query = query.Where(u =>
                u.FullName.Contains(trimmed) ||
                u.EmployeeCode.Contains(trimmed) ||
                (u.Email != null && u.Email.Contains(trimmed)) ||
                (u.JobTitle != null && u.JobTitle.TitleNameAr.Contains(trimmed)));
        }

        return query;
    }

    public async Task<EmployeeDetailViewModel?> GetEmployeeByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Include(u => u.JobTitle)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null) return null;

        return new EmployeeDetailViewModel
        {
            Id = user.Id,
            EmployeeCode = user.EmployeeCode,
            FullName = user.FullName,
            Email = user.Email,
            PhotoUrl = user.PhotoUrl,
            JobTitleId = user.JobTitleId,
            JobTitleName = user.JobTitle != null ? user.JobTitle.TitleNameAr : "غير محدد",
            IsActive = user.IsActive,
            MustChangePassword = user.MustChangePassword,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }

    public async Task<(bool Succeeded, string Message, EmployeeDetailViewModel? Employee, bool EmailSent, string? EmailError)> CreateEmployeeAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.EmployeeCode) || string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email))
            return (false, "يرجى ملء كافة الحقول الأساسية (الكود، الاسم، البريد)", null, false, null);

        if (await _context.Users.AnyAsync(u => u.EmployeeCode == dto.EmployeeCode, cancellationToken))
            return (false, "كود الموظف مستخدم بالفعل", null, false, null);

        if (await _context.Users.AnyAsync(u => u.Email == dto.Email, cancellationToken))
            return (false, "البريد الإلكتروني مستخدم بالفعل", null, false, null);

        var user = new ApplicationUser
        {
            UserName = dto.Email.Trim(),
            Email = dto.Email.Trim(),
            EmployeeCode = dto.EmployeeCode.Trim(),
            FullName = dto.FullName.Trim(),
            JobTitleId = dto.JobTitleId,
            PhotoUrl = dto.PhotoUrl?.Trim(),
            MustChangePassword = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Always generate a unique, cryptographically secure temporary password for new employees
        string passwordToSet = GenerateSecureTemporaryPassword();

        var result = await _userManager.CreateAsync(user, passwordToSet);
        if (!result.Succeeded)
        {
            return (false, string.Join(", ", result.Errors.Select(e => e.Description)), null, false, null);
        }

        // Assign default Employee role if no role assigned
        await _userManager.AddToRoleAsync(user, "Employee");

        // Send invitation email cleanly and report actual dispatch outcome without exposing secrets
        bool emailSent = false;
        string? emailError = null;
        try
        {
            var (sent, err) = await _emailService.SendNewUserInvitationCodeAsync(user.Email, user.FullName, user.EmployeeCode, passwordToSet);
            emailSent = sent;
            emailError = err;
            if (!sent)
            {
                _logger.LogWarning("Invitation email dispatch failed for {Email}: {Error}", user.Email, err);
            }
        }
        catch (Exception ex)
        {
            emailError = ex.Message;
            _logger.LogError(ex, "Unexpected exception sending invitation email for {Email}", user.Email);
        }

        var jobTitle = user.JobTitleId.HasValue ? await _context.JobTitles.FindAsync([user.JobTitleId.Value], cancellationToken) : null;

        var vm = new EmployeeDetailViewModel
        {
            Id = user.Id,
            EmployeeCode = user.EmployeeCode,
            FullName = user.FullName,
            Email = user.Email,
            PhotoUrl = user.PhotoUrl,
            JobTitleId = user.JobTitleId,
            JobTitleName = jobTitle?.TitleNameAr ?? "غير محدد",
            IsActive = user.IsActive,
            MustChangePassword = user.MustChangePassword,
            CreatedAtUtc = user.CreatedAtUtc
        };

        string responseMessage = emailSent
            ? "تمت إضافة الموظف بنجاح وإرسال كود الدخول المبدئي إلى بريده الإلكتروني"
            : "تمت إضافة الموظف بنجاح ولكن تعذر إرسال البريد الإلكتروني. يمكنك استخدام زر إعادة الدعوة بعد التحقق من إعدادات SMTP.";

        return (true, responseMessage, vm, emailSent, emailError);
    }

    public async Task<(bool Succeeded, string Message)> UpdateEmployeeAsync(string id, UpdateEmployeeDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return (false, "الموظف غير موجود");

        if (string.IsNullOrWhiteSpace(dto.EmployeeCode) || string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email))
            return (false, "يرجى ملء كافة الحقول الأساسية");

        if (await _context.Users.AnyAsync(u => u.EmployeeCode == dto.EmployeeCode && u.Id != id, cancellationToken))
            return (false, "كود الموظف مستخدم لدى حساب آخر");

        if (await _context.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id, cancellationToken))
            return (false, "البريد الإلكتروني مستخدم لدى حساب آخر");

        user.EmployeeCode = dto.EmployeeCode.Trim();
        user.FullName = dto.FullName.Trim();
        user.Email = dto.Email.Trim();
        user.UserName = dto.Email.Trim();
        user.JobTitleId = dto.JobTitleId;
        user.PhotoUrl = dto.PhotoUrl?.Trim();

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        return (true, "تم تحديث بيانات الموظف بنجاح");
    }

    public async Task<(bool Succeeded, string Message, bool IsActive)> ToggleActiveAsync(string id, string currentUserId, CancellationToken cancellationToken = default)
    {
        // MED-05: Prevent self-deactivation
        if (id == currentUserId)
        {
            return (false, "لا يمكن للمستخدم تعطيل حسابه الشخصي", false);
        }

        // Use IgnoreQueryFilters so we can find deactivated accounts
        var user = await _context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user == null) return (false, "الموظف غير موجود", false);

        // MED-05: Protect Developer accounts from deactivation
        if (await _userManager.IsInRoleAsync(user, "Developer"))
        {
            return (false, "لا يمكن تعطيل حساب مطور النظام", user.IsActive);
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        // If deactivated, revoke all active refresh tokens immediately
        if (!user.IsActive)
        {
            await _tokenService.RevokeAllUserTokensAsync(user.Id, null);
        }

        string msg = user.IsActive ? "تم تفعيل حساب الموظف بنجاح" : "تم تعطيل حساب الموظف بنجاح";
        return (true, msg, user.IsActive);
    }

    public async Task<List<UserPermissionOverrideViewModel>> GetUserOverridesAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserPermissionOverrides
            .Where(o => o.UserId == userId)
            .Select(o => new UserPermissionOverrideViewModel
            {
                OverrideId = o.OverrideId,
                UserId = o.UserId,
                ModuleId = o.ModuleId,
                CanAccess = o.CanAccess,
                CanCreate = o.CanCreate,
                CanUpdate = o.CanUpdate,
                CanToggleActive = o.CanToggleActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<(bool Succeeded, string Message)> SaveUserOverridesAsync(string userId, SaveOverridesDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return (false, "الموظف غير موجود");

        // HIGH-22: Wrap multi-step mutations in database transaction with provider safety check
        await using IDbContextTransaction? transaction = _context.Database.IsRelational()
            ? await _context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        try
        {
            var existing = await _context.UserPermissionOverrides
                .Where(o => o.UserId == userId)
                .ToListAsync(cancellationToken);

            _context.UserPermissionOverrides.RemoveRange(existing);

            if (dto.Overrides != null && dto.Overrides.Any())
            {
                var newOverrides = dto.Overrides
                    .Where(o => o.CanAccess.HasValue || o.CanCreate.HasValue || o.CanUpdate.HasValue || o.CanToggleActive.HasValue)
                    .Select(o => new UserPermissionOverride
                    {
                        UserId = userId,
                        ModuleId = o.ModuleId,
                        CanAccess = o.CanAccess,
                        CanCreate = o.CanCreate,
                        CanUpdate = o.CanUpdate,
                        CanToggleActive = o.CanToggleActive
                    });

                await _context.UserPermissionOverrides.AddRangeAsync(newOverrides, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);

            if (transaction != null)
            {
                await transaction.CommitAsync(cancellationToken);
            }

            return (true, "تم حفظ الصلاحيات الاستثنائية بنجاح");
        }
        catch (Exception ex)
        {
            if (transaction != null)
            {
                await transaction.RollbackAsync(cancellationToken);
            }
            _logger.LogError(ex, "Error saving user permission overrides for {UserId}", userId);
            return (false, "حدث خطأ غير متوقع أثناء حفظ الصلاحيات الاستثنائية.");
        }
    }

    public async Task<(bool Succeeded, string Message)> DeleteEmployeeAsync(string id, string currentUserId, CancellationToken cancellationToken = default)
    {
        if (id == currentUserId)
        {
            return (false, "لا يمكن حذف حسابك الشخصي");
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user == null) return (false, "الموظف غير موجود");

        // HIGH-05: Dynamic role check instead of hardcoded email/EMP001 check
        if (await _userManager.IsInRoleAsync(user, "Developer"))
        {
            return (false, "لا يمكن حذف حساب مطور النظام");
        }

        // HIGH-22: Transactional cleanup with provider safety check
        await using IDbContextTransaction? transaction = _context.Database.IsRelational()
            ? await _context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        try
        {
            // Remove overrides and refresh tokens
            var overrides = await _context.UserPermissionOverrides.Where(o => o.UserId == id).ToListAsync(cancellationToken);
            _context.UserPermissionOverrides.RemoveRange(overrides);

            var tokens = await _context.RefreshTokens.Where(t => t.UserId == id).ToListAsync(cancellationToken);
            _context.RefreshTokens.RemoveRange(tokens);

            await _context.SaveChangesAsync(cancellationToken);

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync(cancellationToken);
                }
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            if (transaction != null)
            {
                await transaction.CommitAsync(cancellationToken);
            }

            return (true, "تم حذف حساب الموظف بنجاح");
        }
        catch (Exception ex)
        {
            if (transaction != null)
            {
                await transaction.RollbackAsync(cancellationToken);
            }
            _logger.LogError(ex, "Error deleting employee {UserId}", id);
            return (false, "حدث خطأ غير متوقع أثناء حذف الموظف.");
        }
    }

    public async Task<(bool Succeeded, string Message, bool EmailSent)> ResendInvitationAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return (false, "معرف الموظف غير صالح", false);

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return (false, "الموظف غير موجود", false);

        if (!user.IsActive)
            return (false, "لا يمكن إعادة إرسال بيانات الدخول لموظف تم تعطيل حسابه", false);

        var isDeveloper = await _userManager.IsInRoleAsync(user, "Developer");
        if (isDeveloper)
            return (false, "لا يمكن إعادة تعيين أو إرسال بيانات دخول حساب المطور من إدارة الموظفين", false);

        var newTemporaryPassword = GenerateSecureTemporaryPassword();

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var resetResult = await _userManager.ResetPasswordAsync(user, resetToken, newTemporaryPassword);
        if (!resetResult.Succeeded)
        {
            _logger.LogError("Failed to reset password during resend invitation for {Email}: {Errors}", user.Email, string.Join(", ", resetResult.Errors.Select(e => e.Description)));
            return (false, "فشل إعادة تعيين كلمة المرور المؤقتة للموظف", false);
        }

        user.MustChangePassword = true;
        await _userManager.UpdateAsync(user);

        bool emailSent = false;
        string? emailError = null;
        try
        {
            var (sent, err) = await _emailService.SendNewUserInvitationCodeAsync(user.Email!, user.FullName, user.EmployeeCode, newTemporaryPassword);
            emailSent = sent;
            emailError = err;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected exception sending invitation email for {Email}", user.Email);
            emailError = ex.Message;
        }

        if (!emailSent)
        {
            _logger.LogWarning("Resend invitation email dispatch failed for {Email}: {Error}", user.Email, emailError);
            return (true, "تم توليد كلمة مرور مؤقتة جديدة ولكن تعذر إرسال البريد الإلكتروني. يرجى التحقق من اتصال خادم SMTP.", false);
        }

        return (true, "تم توليد كلمة مرور مؤقتة جديدة وإرسالها إلى بريد الموظف بنجاح.", true);
    }

    private static string GenerateSecureTemporaryPassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnopqrstuvwxyz";
        const string digits = "23456789";
        const string all = upper + lower + digits + "!@#$%";

        var chars = new char[12];
        chars[0] = upper[RandomNumberGenerator.GetInt32(upper.Length)];
        chars[1] = lower[RandomNumberGenerator.GetInt32(lower.Length)];
        chars[2] = digits[RandomNumberGenerator.GetInt32(digits.Length)];
        chars[3] = '!';
        for (int i = 4; i < chars.Length; i++)
        {
            chars[i] = all[RandomNumberGenerator.GetInt32(all.Length)];
        }

        // Fisher-Yates shuffle
        for (int i = chars.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }

        return new string(chars);
    }
}
