////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace CustomerDataAccessLab2
////{
////    internal class Customer
////    {
////    }
////}
//namespace CustomerDataAccessLab;

//public class Customer
//{
//    public int CustomerID { get; set; }
//    public string FirstName { get; set; } = string.Empty;
//    public string LastName { get; set; } = string.Empty;
//    public string Email { get; set; } = string.Empty;
//    public string Phone { get; set; } = string.Empty;
//    public string Address { get; set; } = string.Empty;
//    public string City { get; set; } = string.Empty;
//    public string State { get; set; } = string.Empty;
//    public string ZipCode { get; set; } = string.Empty;
//    public DateTime DateCreated { get; set; } = DateTime.Now;

//    public override string ToString()
//    {
//        return $"ID: {CustomerID}, Name: {FirstName} {LastName}, Email: {Email}, City: {City}, State: {State}";
//    }
//}

namespace CustomerDataAccessLab;

public class Customer
{
    public int CustomerID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; } = DateTime.Now;

    public override string ToString()
    {
        return $"ID: {CustomerID}, Name: {FirstName} {LastName}, Email: {Email}, City: {City}, State: {State}";
    }
}