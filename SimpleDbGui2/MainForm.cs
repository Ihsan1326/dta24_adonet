using MySql.Data.MySqlClient;
using SimpleDbGui.Data;
using SimpleDbGui.DataSources;
using System.Configuration;
using System.Data;

namespace SimpleDbGui
{
    public partial class MainForm : Form
    {
        private object _lock = new object();
        private IDatabaseAccess? _db;

        private OrderView _orderDialog = new OrderView();

        protected Customer? CurrentCustomer => (gridCustomers.CurrentRow != null) && (_db != null)
                                               ? gridCustomers.CurrentRow.DataBoundItem as Customer
                                               : null;

        private class DataSourceConfig
        {
            private Type _type;

            public Type Type => _type;

            public DataSourceConfig(Type t)
            {
                _type = t;
            }

            public override string ToString()
            {
                return Type.Name;
            }
        }

        public MainForm()
        {
            InitializeComponent();

            PopulateDataSources();

            txtDbName.Text = LoadFromSettings("DbName", "SqlTeacherDb");
            txtHostname.Text = LoadFromSettings("Host", "localhost");
            txtUsername.Text = LoadFromSettings("User", "mysqladmin");
            txtPassword.Text = LoadFromSettings("Pass", "Riethuesli>12345");

            UpdateConnectionStatus();
        }

        private void PopulateDataSources()
        {
            cbSource.Items.Clear();

            var sources = GetType().Assembly.GetTypes().Where(x => typeof(IDatabaseAccess).IsAssignableFrom(x))
                                                       .Where(x => !x.IsAbstract && !x.IsInterface)
                                                       .Select(x => new DataSourceConfig(x));
            foreach (var source in sources)
            {
                cbSource.Items.Add(source);
            }

            cbSource.SelectedIndex = 0;
        }

        private string LoadFromSettings(string key, string defaultValue)
        {
            var result = defaultValue;

            try
            {
                var valueRead = ConfigurationManager.AppSettings[key];

                result = string.IsNullOrWhiteSpace(valueRead) ? defaultValue : valueRead;
            }
            catch
            {
            }

            return result;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                var additions = LoadFromSettings("AdditionalConnectionString", "");
                var type = (DataSourceConfig)cbSource.SelectedItem!;

                _db = (IDatabaseAccess)Activator.CreateInstance(type.Type)!;
                _db.Connect(txtDbName.Text, txtHostname.Text, txtUsername.Text, txtPassword.Text, additions);

                DisplayCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Couldn't connect to database.\n\n{0}", ex.Message));
            }

            UpdateConnectionStatus();
        }

        private void DisplayCustomers()
        {
            if (_db == null)
            {
                gridCustomers.DataSource = null;
                return;
            }

            gridCustomers.DataSource = _db.GetCustomers();
            gridCustomers.Columns.Clear();
            gridCustomers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Name",
                HeaderText = "Name",
            });
            gridCustomers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Firstname",
                HeaderText = "Firstname",
            });
            gridCustomers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "OrderCount",
                HeaderText = "Order Count",
            });
            FillUiFromCustomer(CurrentCustomer);
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            lock (_lock)
            {
                try
                {
                    _db?.Disconnect();
                    _db?.Dispose();
                    _db = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format("Couldn't disconnect from database.\n\n{0}", ex.Message));
                }

                UpdateConnectionStatus();
                DisplayCustomers();
            }
        }

        private void UpdateConnectionStatus()
        {
            bool connected = _db != null;

            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            grpCustomer.Enabled = connected;

            if (!connected)
            {
                EmptyTextboxes(grpCustomer.Controls);
            }
        }

        private void FillUiFromCustomer(Customer? customer)
        {
            if (customer != null)
            {
                txtID.Text = customer.Id.ToString();
                txtName.Text = customer.Name;
                txtFirstname.Text = customer.Firstname;
                txtStreet.Text = customer.Street;
                txtZip.Text = customer.ZipCode;
                txtCity.Text = customer.City;
            }
            else
            {
                EmptyTextboxes(grpCustomer.Controls);
            }
        }

        private void FillCustomerFromUi(Customer? customer)
        {
            if (customer != null)
            {
                customer.Name = txtName.Text;
                customer.Firstname = txtFirstname.Text;
                customer.Street = txtStreet.Text;
                customer.ZipCode = txtZip.Text;
                customer.City = txtCity.Text;
            }
            else
            {
                EmptyTextboxes(grpCustomer.Controls);
            }
        }

        private void EmptyTextboxes(Control.ControlCollection controls)
        {
            foreach (var control in controls)
            {
                var box = control as TextBox;
                if (box != null)
                {
                    box.Text = "";
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer != null && _db != null)
            {
                FillCustomerFromUi(CurrentCustomer);
                DisplayCustomers();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer != null && _db != null)
            {
                var customerToDelete = CurrentCustomer;
                // Avoid updating issues with the selection
                SelectPreviousRecordIfLastSelected();
                _db.Remove(customerToDelete);
                DisplayCustomers();
            }
        }

        private void SelectPreviousRecordIfLastSelected()
        {
            var rowIndex = gridCustomers.CurrentRow.Index;
            if (rowIndex == gridCustomers.Rows.Count - 1)
            {
                gridCustomers.ClearSelection();
                if (rowIndex > 0)
                {
                    gridCustomers.CurrentCell = gridCustomers.Rows[rowIndex - 1].Cells[0];
                }
            }
        }

        private void btnRevert_Click(object sender, EventArgs e)
        {
            FillUiFromCustomer(CurrentCustomer);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (_db != null)
            {
                _db.Save(new Customer());
                DisplayCustomers();
                EmptyTextboxes(grpCustomer.Controls);
            }
        }

        private void btnShowOrders_Click(object sender, EventArgs e)
        {
            if (CurrentCustomer != null)
            {
                OrderView orderDialog = new();
                orderDialog.Orders = CurrentCustomer.Orders;
                orderDialog.Show();
            }
        }

        private void gridCustomers_SelectionChanged(object sender, EventArgs e)
        {
            FillUiFromCustomer(CurrentCustomer);
        }
    }
}