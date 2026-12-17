namespace SnackBarManager.Models
{
    public class Filters
    {
        public string FilterString { get; set; }
        public string CategoryId { get; set; }
        public string TransactionId { get; set; }
        public string OperationDate { get; set; }

        public Filters (string filterString)
        {
            FilterString = filterString ?? "all-all-all";
            string[] filters = FilterString.Split('-');
            CategoryId = filters[0];
            OperationDate = filters[1];
            TransactionId = filters[2];
        }

        public bool HasCategory => CategoryId.ToLower() != "all";
        public bool HasOperationDate => OperationDate.ToLower() != "all";
        public bool HasTransaction => TransactionId.ToLower() != "all";

        public static Dictionary<string, string> DtaOperationValue = new Dictionary<string, string>
        {
            {"past", "Past" },
            {"present", "Present" },
            {"future", "Future" }
        };

        public bool IsPast => OperationDate.ToLower() == "past";
        public bool IsPresent => OperationDate.ToLower() == "present";
        public bool IsFuture => OperationDate.ToLower() == "future";
    }
}
