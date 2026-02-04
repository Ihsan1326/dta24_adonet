using SimpleDbGui.Data;

namespace SimpleDbGui
{
    public partial class OrderView : Form
    {
        private IEnumerable<Order>? _orders;

        public IEnumerable<Order>? Orders
        {
            get
            {
                return _orders;
            }
            set
            {
                _orders = value;
                RefreshData();
            }
        }

        public OrderView()
        {
            InitializeComponent();
        }

        private void Orders_Shown(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void RefreshData()
        {
            if (Orders != null)
            {
                gridOrders.DataSource = Orders;
            }
        }
    }
}
