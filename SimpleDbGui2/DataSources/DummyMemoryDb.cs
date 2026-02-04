using SimpleDbGui.Data;

namespace SimpleDbGui.DataSources
{
    public class DummyMemoryDb : IDatabaseAccess
    {
        private List<Customer> _customers = new List<Customer>(new Customer[]
            {
                new Customer()
                {
                    Name = "Dent",
                    Firstname = "Arthur",
                },
                new Customer()
                {
                    Name = "Prefect",
                    Firstname = "Ford"
                },
                new Customer()
                {
                    Name = "Adams",
                    Firstname = "Douglas"
                }
            });

        public DummyMemoryDb()
        {
            foreach (var customer in _customers)
            {
                var orderCount = Random.Shared.Next(10);
                for (int i = 0; i < orderCount; i++)
                {
                    customer.Orders.Add(GenerateFakeOrder(customer));
                }
            }
        }

        private Order GenerateFakeOrder(Customer customer)
        {
            var processingDuration = Random.Shared.NextDouble() * 5;
            var baseDate = DateTime.Now.Subtract(TimeSpan.FromDays(Random.Shared.NextDouble() * 10));
            var orderDate = baseDate.Subtract(TimeSpan.FromDays(processingDuration));
            DateTime? deliveryDate = (Random.Shared.NextDouble() > 0.5) ? baseDate : null;

            return new Order()
            {
                OrderDate = orderDate,
                Customer = customer,
                Balance = Random.Shared.NextDouble() * 1000,
                DeliveryDate = deliveryDate,
            };
        }

        public void Connect(string dbname, string host, string user, string password, string additions)
        {
            // Normally we'd build the connection string and try to connect using the given information
        }

        public IEnumerable<Customer> GetCustomers()
        {
            // Return the customers from the database
            return _customers;
        }

        public void Save(Customer customer)
        {
            // Insert a new customer into the database
            _customers.Add(customer);
        }

        public void Remove(Customer customer)
        {
            // Remove a customer from the database
            _customers.Remove(customer);
        }

        public void Disconnect()
        {
            // Close the connection to the database
        }

        public void Dispose()
        {
            Disconnect();
        }

        public override string ToString()
        {
            // Return a user readable string describing the data source
            return "Dummy In-Memory Database";
        }


    }
}
