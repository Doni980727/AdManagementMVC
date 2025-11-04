public class AdCreationViewModel
{
    public string UserType { get; set; } // "subscriber" eller "company"
    public string? SubscriptionNumber { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public string PostalCode { get; set; }
    public string City { get; set; }

    public string? OrganizationNumber { get; set; }
    public string? InvoiceAddress { get; set; }

    public string Title { get; set; }
    public string Content { get; set; }
    public decimal ItemPrice { get; set; }

    public decimal AdPrice
    {
        get
        {
            return UserType == "subscriber" ? 0 : 40;
        }
    }
}
