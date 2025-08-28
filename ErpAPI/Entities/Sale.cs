namespace ErpAPI.Entities
{
    public class Sale
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid ClientId { get; set; }
        public Client Client { get; set; }
        public float Price { get; set; }
        public int Quantity { get; set; }
    }
}
