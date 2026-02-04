using SimpleDbGui.Data;

namespace SimpleDbGui.DataSources
{
    public interface IDatabaseAccess : IDisposable
    {
        /// <summary>
        /// Init the database connection
        /// </summary>
        /// <param name="dbname">Name of the database to connect to</param>
        /// <param name="host">Hostname of the database server</param>
        /// <param name="user">User to logon with</param>
        /// <param name="password">Password to authenticate with</param>
        /// <param name="additions">Potential additional stuff for the connection string. The basic 
        /// idea is, the content of this variable is simply added to the connection string. 
        /// null if nothing to add</param>
        void Connect(string dbname, string host, string user, string password, string? additions);
        /// <summary>
        /// Terminates the database connection, does nothing if not connected.
        /// </summary>
        void Disconnect();
        /// <summary>
        /// Add or update the given customer to the database. 
        /// </summary>
        /// <param name="customer"></param>
        void Save(Customer customer);
        /// <summary>
        /// Remove a given customer from the database.
        /// </summary>
        /// <param name="customer"></param>
        void Remove(Customer customer);
        /// <summary>
        /// Read all customers from the database
        /// </summary>
        /// <returns>Customers read, empty enumerable if no customers available</returns>
        IEnumerable<Customer> GetCustomers();
    }
}