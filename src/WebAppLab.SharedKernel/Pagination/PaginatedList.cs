namespace WebAppLab.SharedKernel.Pagination;

public class PaginatedList<T> : List<T> //where T : class
{
    public int Count { get; }
    public int PageIndex { get; }
    public int TotalPages { get; }
    public int PageSize { get; }

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        Count = count;
        PageIndex = pageIndex;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        PageSize = pageSize;
        AddRange(items);
    }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
    public bool HasFirstPage => PageIndex != 1;
    public bool HasLastPage => PageIndex != TotalPages;

    public static PaginatedList<T> Empty(int pageIndex, int pageSize)
    {
        return new PaginatedList<T>(new List<T>(), 0, pageIndex, pageSize);
    }
}
