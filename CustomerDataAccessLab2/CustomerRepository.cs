////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace CustomerDataAccessLab2
////{
////    internal class CustomerRepository
////    {
////    }
////}
//using Microsoft.Data.SqlClient;

//namespace CustomerDataAccessLab;

//public class CustomerRepository
//{
//    private readonly string _connectionString;

//    public CustomerRepository(string connectionString)
//    {
//        _connectionString = connectionString;
//    }

//    // GetAll() method
//    public List<Customer> GetAll()
//    {
//        var customers = new List<Customer>();

//        using var connection = new SqlConnection(_connectionString);
//        connection.Open();

//        var query = "SELECT * FROM Customers ORDER BY LastName, FirstName";

//        using var command = new SqlCommand(query, connection);
//        using var reader = command.ExecuteReader();

//        while (reader.Read())
//        {
//            var customer = new Customer
//            {
//                CustomerID = (int)reader["CustomerID"],
//                FirstName = reader["FirstName"] as string ?? "",
//                LastName = reader["LastName"] as string ?? "",
//                Email = reader["Email"] as string ?? "",
//                Phone = reader["Phone"] as string ?? "",
//                Address = reader["Address"] as string ?? "",
//                City = reader["City"] as string ?? "",
//                State = reader["State"] as string ?? "",
//                ZipCode = reader["ZipCode"] as string ?? "",
//                DateCreated = (DateTime)reader["DateCreated"]
//            };

//            customers.Add(customer);
//        }

//        return customers;
//    }

//    // GetById() method with parameterized query
//    public Customer? GetById(int id)
//    {
//        using var connection = new SqlConnection(_connectionString);
//        connection.Open();

//        var query = "SELECT * FROM Customers WHERE CustomerID = @CustomerID";

//        using var command = new SqlCommand(query, connection);
//        command.Parameters.AddWithValue("@CustomerID", id);

//        using var reader = command.ExecuteReader();

//        if (reader.Read())
//        {
//            return new Customer
//            {
//                CustomerID = (int)reader["CustomerID"],
//                FirstName = reader["FirstName"] as string ?? "",
//                LastName = reader["LastName"] as string ?? "",
//                Email = reader["Email"] as string ?? "",
//                Phone = reader["Phone"] as string ?? "",
//                Address = reader["Address"] as string ?? "",
//                City = reader["City"] as string ?? "",
//                State = reader["State"] as string ?? "",
//                ZipCode = reader["ZipCode"] as string ?? "",
//                DateCreated = (DateTime)reader["DateCreated"]
//            };
//        }

//        return null;
//    }
//}

using Microsoft.Data.SqlClient;

namespace CustomerDataAccessLab;

public class CustomerRepository
{
    private readonly string _connectionString;

    // Constructor
    public CustomerRepository(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    // GetAll() method
    public List<Customer> GetAll()
    {
        var customers = new List<Customer>();

        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();

            var query = "SELECT * FROM Customers ORDER BY LastName, FirstName";

            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var customer = new Customer
                    {
                        CustomerID = (int)reader["CustomerID"],
                        FirstName = reader["FirstName"] as string ?? "",
                        LastName = reader["LastName"] as string ?? "",
                        Email = reader["Email"] as string ?? "",
                        Phone = reader["Phone"] as string ?? "",
                        Address = reader["Address"] as string ?? "",
                        City = reader["City"] as string ?? "",
                        State = reader["State"] as string ?? "",
                        ZipCode = reader["ZipCode"] as string ?? "",
                        DateCreated = (DateTime)reader["DateCreated"]
                    };

                    customers.Add(customer);
                }
            }
        }

        return customers;
    }

    // GetById() method with parameterized query
    public Customer? GetById(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();

            var query = "SELECT * FROM Customers WHERE CustomerID = @CustomerID";

            using (var command = new SqlCommand(query, connection))
            {
                // Parameterized query
                command.Parameters.AddWithValue("@CustomerID", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Customer
                        {
                            CustomerID = (int)reader["CustomerID"],
                            FirstName = reader["FirstName"] as string ?? "",
                            LastName = reader["LastName"] as string ?? "",
                            Email = reader["Email"] as string ?? "",
                            Phone = reader["Phone"] as string ?? "",
                            Address = reader["Address"] as string ?? "",
                            City = reader["City"] as string ?? "",
                            State = reader["State"] as string ?? "",
                            ZipCode = reader["ZipCode"] as string ?? "",
                            DateCreated = (DateTime)reader["DateCreated"]
                        };
                    }
                }
            }
        }

        return null;
    }
}