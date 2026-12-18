using System;
using System.Collections.Generic;
using System.Text;
using YourSystem.Database.AppDbContextModels;

namespace YourSystem.Domain.Features.CustomerFeature;

public class CustomerService
{
    // dependency injection 
    // constructor injection
    // method injection
    // property injection


    // Ctrl + .
    private readonly AppDbContext _db;

    public CustomerService(AppDbContext db)
    {
        _db = db;
    }

    // one method => one request / one response

    // 1 page => 10 rows
    //  1 to 10 => 1 
    // 11 to 20 => 2 = (page no - 1) * pagesize = 3 - 1 = 2 * 10 = 20
    // 21 to 30 => 3 

    // end row no => page size * page no => 10 * 1 = 10, 10 * 2 = 20
    // start row no => end row no - page size => 10 - 10 = 0 + 1 => 1, 20 - 10 = 10 + 1 = 1
    public CustomerListResponse CustomerList(CustomerListRequest request)
    {
        //request.PageNo = 2;
        var lst = _db.Customers
            .Skip((request.PageNo - 1) * request.PageSize)
            .Take(request.PageSize) // 10
            .ToList(); // 1000

        CustomerListResponse response = new CustomerListResponse();
        List<CustomerDto> customers = new List<CustomerDto>();
        foreach (Customer item in lst)
        {
            CustomerDto customer = new CustomerDto();
            customer.ContactName = item.ContactName;
            customer.CustomerName = item.CustomerName;

            customers.Add(customer);
        }
        response.CustomerList = customers;

        return response;
    }

    public CustomerEditResponse CustomerCreate(CustomerEditRequest request)
    {
        var item = _db.Customers.FirstOrDefault(x => x.CustomerId == request.CustomerId);
        if(item is null)
        {
            throw new Exception("Customer not found");
        }

        CustomerEditResponse response = new CustomerEditResponse()
        {
            CustomerId = item.CustomerId,
            CustomerName = item.CustomerName,
            ContactName = item.ContactName,
            Address = item.Address,
            City = item.City,
            PostalCode = item.PostalCode,
            Country = item.Country
        };

        return response;
    }

    public void CustomerEdit()
    {

    }

    public void CustomerUpdate()
    {

    }

    public void CustomerDelete()
    {

    }
}
