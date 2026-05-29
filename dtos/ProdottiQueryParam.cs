namespace ProdottiApi.dtos;

public record ProdottiQueryParams
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    public int Page { get; init; } = 1;
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize =
            Math.Min(value, MaxPageSize);
    }
    public string? Categoria { get; init; }
    public string? OrderBy { get; init; }
}
