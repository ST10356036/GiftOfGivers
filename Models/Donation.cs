namespace GiftOfGivers.Web.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public string DonorName { get; set; }
        public decimal Amount { get; set; }
        public string Date { get; set; }
    }
}
