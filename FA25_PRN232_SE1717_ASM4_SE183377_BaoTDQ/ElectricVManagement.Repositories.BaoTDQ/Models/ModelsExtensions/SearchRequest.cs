namespace ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions
{
    public class SearchRequest
    {
        public int currentPage { get; set; }

        public int pageSize { get; set; }
    }

    public class CustomerBaoTdqSearchRequest : SearchRequest
    {
        public string? FullName { get; set; }
        public bool? IsVip { get; set; } = null;
        public int? SalesConsultantId { get; set; }
    }
}
