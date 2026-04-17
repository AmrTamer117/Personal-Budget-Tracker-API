namespace Personal_Budget_Tracker_Api.DTO
{
    public class TransactionsRequestDTO
    {
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public int CategoryId { get; set; }
       

    }
}
