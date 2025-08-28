namespace ErpAPI.Entities
{
    public class Client
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public virtual List<Sale> Sales { get; set; }
    }
}
