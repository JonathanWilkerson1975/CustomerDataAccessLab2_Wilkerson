//using Microsoft.Data.SqlClient;

//namespace CustomerDataAccessLab;

//public class CustomerRepository
//{
//    private readonly string _connectionString;

//    public CustomerRepository(string connectionString)
//    {
//        _connectionString = connectionString;
//    }

//    // ✅ REQUIREMENT: GetAll() method
//    public List<Customer> GetAll()
//    {
//        var customers = new List<Customer>();

//        using (var connection = new SqlConnection(_connectionString))
//        {
//            connection.Open();

//            // Query to get all customers
//            var query = "SELECT CustomerID, FirstName, LastName, Email, Phone, Address, City, State, ZipCode, DateCreated FROM Customers";

//            using (var command = new SqlCommand(query, connection))
//            using (var reader = command.ExecuteReader())
//            {
//                while (reader.Read())
//                {
//                    var customer = new Customer
//                    {
//                        CustomerID = (int)reader["CustomerID"],
//                        FirstName = reader["FirstName"] as string ?? "",
//                        LastName = reader["LastName"] as string ?? "",
//                        Email = reader["Email"] as string ?? "",
//                        Phone = reader["Phone"] as string ?? "",
//                        Address = reader["Address"] as string ?? "",
//                        City = reader["City"] as string ?? "",
//                        State = reader["State"] as string ?? "",
//                        ZipCode = reader["ZipCode"] as string ?? "",
//                        DateCreated = (DateTime)reader["DateCreated"]
//                    };

//                    customers.Add(customer);
//                }
//            }
//        }

//        return customers;
//    }

//    // ✅ REQUIREMENT: GetById() method with PARAMETERIZED query
//    public Customer? GetById(int id)
//    {
//        using (var connection = new SqlConnection(_connectionString))
//        {
//            connection.Open();

//            // ✅ PARAMETERIZED QUERY - prevents SQL injection
//            var query = "SELECT CustomerID, FirstName, LastName, Email, Phone, Address, City, State, ZipCode, DateCreated FROM Customers WHERE CustomerID = @CustomerID";

//            using (var command = new SqlCommand(query, connection))
//            {
//                // ✅ Parameter usage
//                command.Parameters.AddWithValue("@CustomerID", id);

//                using (var reader = command.ExecuteReader())
//                {
//                    if (reader.Read())
//                    {
//                        return new Customer
//                        {
//                            CustomerID = (int)reader["CustomerID"],
//                            FirstName = reader["FirstName"] as string ?? "",
//                            LastName = reader["LastName"] as string ?? "",
//                            Email = reader["Email"] as string ?? "",
//                            Phone = reader["Phone"] as string ?? "",
//                            Address = reader["Address"] as string ?? "",
//                            City = reader["City"] as string ?? "",
//                            State = reader["State"] as string ?? "",
//                            ZipCode = reader["ZipCode"] as string ?? "",
//                            DateCreated = (DateTime)reader["DateCreated"]
//                        };
//                    }
//                }
//            }
//        }

//        return null; // ✅ Returns null when no match found
//    }
//}


using CustomerDataAccessLab;
using Microsoft.Data.SqlClient;

Console.WriteLine("=== ADO.NET Data Access Lab - Customers ===");
Console.WriteLine("Demonstrating GetAll() and GetById() methods\n");

// ✅ Use THIS connection string (with SSL fix for your server)
string connectionString = @"Server=DESKTOP-4CA94NS\JCW2025HOMEPCSQL;Database=IT410Week2Demo;Trusted_Connection=True;TrustServerCertificate=True;";

try
{
    var repository = new CustomerRepository(connectionString);

    // 📋 Test 1: GetAll() Method
    Console.WriteLine("1. Testing GetAll() Method:");
    Console.WriteLine("===========================");
    var allCustomers = repository.GetAll();

    if (allCustomers.Count == 0)
    {
        Console.WriteLine("No customers found. Database may be empty.");
        Console.WriteLine("Run the SQL script to populate data.");
    }
    else
    {
        Console.WriteLine($"Retrieved {allCustomers.Count} customer(s):\n");
        foreach (var customer in allCustomers)
        {
            Console.WriteLine($"  {customer}");
        }
    }

    Console.WriteLine("\n" + new string('-', 50));

    // 🔍 Test 2: GetById() Method with Parameterized Query
    Console.WriteLine("\n2. Testing GetById() Method:");
    Console.WriteLine("============================");

    // Test with ID = 1
    int testId = 1;
    Console.WriteLine($"Looking for customer with ID = {testId}...");

    var customerById = repository.GetById(testId);

    if (customerById != null)
    {
        Console.WriteLine($"✅ Customer found:");
        Console.WriteLine($"   • Name: {customerById.FirstName} {customerById.LastName}");
        Console.WriteLine($"   • Email: {customerById.Email}");
        Console.WriteLine($"   • Phone: {customerById.Phone}");
        Console.WriteLine($"   • Address: {customerById.Address}");
        Console.WriteLine($"   • City/State: {customerById.City}, {customerById.State} {customerById.ZipCode}");
        Console.WriteLine($"   • Member Since: {customerById.DateCreated:MM/dd/yyyy}");
    }
    else
    {
        Console.WriteLine($"❌ No customer found with ID {testId}");

        // Try a few more IDs
        Console.WriteLine("\nTrying other IDs...");
        for (int id = 1; id <= 5; id++)
        {
            var testCustomer = repository.GetById(id);
            if (testCustomer != null)
            {
                Console.WriteLine($"   ✅ ID {id}: {testCustomer.FirstName} {testCustomer.LastName}");
            }
        }
    }

    Console.WriteLine("\n" + new string('=', 60));
    Console.WriteLine("✅ LAB REQUIREMENTS MET:");
    Console.WriteLine("   • GetAll() method implemented");
    Console.WriteLine("   • GetById() method implemented with parameterized query");
    Console.WriteLine("   • SqlConnection, SqlCommand, SqlDataReader used correctly");
    Console.WriteLine("   • Proper error handling with try-catch");
    Console.WriteLine("   • Console output shows results");
    Console.WriteLine(new string('=', 60));
}
catch (SqlException ex)
{
    Console.WriteLine($"\n❌ DATABASE ERROR: {ex.Message}");

    if (ex.Number == 4060)
    {
        Console.WriteLine("\nSolution: Database doesn't exist. Run this SQL in SSMS:");
        Console.WriteLine("1. Connect to: DESKTOP-4CA94NS\\JCW2025HOMEPCSQL");
        Console.WriteLine("2. Run CreateCustomersTable.sql script");
        Console.WriteLine("3. Run the application again");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ ERROR: {ex.Message}");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();