using System.ComponentModel.DataAnnotations;

namespace AdManagementMVC.Models
{
    public class Ad
    {
        [Key]
        public int Id { get; set; }

        // Varan
        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public decimal ItemPrice { get; set; }

        public decimal AdPrice { get; set; } // 0 kr för prenumerant, 40 kr för företag

        // Annonsskapare (gemensamma fält)
        public string AdvertiserName { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public string PostalCode { get; set; }

        public string City { get; set; }

        // Företagsunika fält
        public string? OrganizationNumber { get; set; }

        public string? InvoiceAddress { get; set; }

        public bool IsCompany { get; set; }
    }
}
