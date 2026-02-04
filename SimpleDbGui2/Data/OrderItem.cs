namespace SimpleDbGui.Data
{
    public class OrderItem
    {
        public int Id { get; set; } = -1;
        public Order Order { get; set; } = Order.NONE;
        public string Dummy { get; set; } = string.Empty;
    }
}
