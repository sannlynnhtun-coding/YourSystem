using System;
using System.Collections.Generic;
using System.Text;

namespace YourSystem.Domain.Features.CustomerFeature;

internal class CustomerModels
{
}

// Pagination
// 100 rows => 10 pages
public class CustomerListRequest
{
    public int PageNo { get; set; } // 1 page
    public int PageSize { get; set; } // 10 row
}
public class CustomerListResponse
{
    public List<CustomerDto> CustomerList { get; set; }
}

public class CustomerDto
{
    public string CustomerName { get; set; }
    public string ContactName { get; set; }
}

public class CustomerEditRequest
{
    public int CustomerId { get; set; }
}

public class CustomerEditResponse
{
    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = null!;

    public string? ContactName { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }
}