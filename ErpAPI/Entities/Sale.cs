namespace ErpAPI.Entities
{
    public class Sale
    {
        public Guid Id { get; set; }

        public int IdProduct { get; set; }
        public int IdClient { get; set; }
        public int Quantity { get; set; }

    }
}
