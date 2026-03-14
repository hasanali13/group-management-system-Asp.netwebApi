namespace GroupBooking.Application.Common;

public abstract class PaginationQuery
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
