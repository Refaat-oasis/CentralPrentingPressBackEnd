using System;
using System.Collections.Generic;

namespace CentralPress.API.ViewModels;

public class PagedResultViewModel<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int ActiveCount { get; set; }
    public int InactiveCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }

    public PagedResultViewModel()
    {
    }

    public PagedResultViewModel(
        List<T> items,
        int totalCount,
        int page,
        int pageSize,
        int activeCount = 0,
        int inactiveCount = 0)
    {
        int safePageSize = Math.Max(1, pageSize);
        int safePage = Math.Max(1, page);
        Items = items;
        TotalCount = totalCount;
        ActiveCount = activeCount;
        InactiveCount = inactiveCount;
        Page = safePage;
        PageSize = safePageSize;
        TotalPages = totalCount <= 0 ? 1 : (int)Math.Ceiling(totalCount / (double)safePageSize);
    }

    public static PagedResultViewModel<T> Create(
        List<T> items,
        int totalCount,
        int page,
        int pageSize,
        int activeCount = 0,
        int inactiveCount = 0)
    {
        int safePageSize = Math.Max(1, pageSize);
        int safePage = Math.Max(1, page);
        int totalPages = totalCount <= 0 ? 1 : (int)Math.Ceiling(totalCount / (double)safePageSize);
        return new PagedResultViewModel<T>
        {
            Items = items,
            TotalCount = totalCount,
            ActiveCount = activeCount,
            InactiveCount = inactiveCount,
            Page = safePage,
            PageSize = safePageSize,
            TotalPages = totalPages
        };
    }
}
