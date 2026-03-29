namespace ProIdentity.Shared.Responses
{
    public class PagedResponse<T> : ApiResponse<T>
    {
        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalRecords { get; set; }

        public PagedResponse(T data, int pageNumber, int pageSize, int total)
        {
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = total;
            Success = true;
        }
    }
}
