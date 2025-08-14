using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MVC_Core.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; } = default!;
        [Required, StringLength(150)]
        public string Address { get; set; } = default!;
        [Required, Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BusinessStart { get; set; }
        [Required, StringLength(50)]
        public string Phone { get; set; } = default!;
        [Required, StringLength(50)]
        public string SupplierType { get; set; } = default!;
        [Required, StringLength(50)]
        public string Email { get; set; } = default!;
        [Required, Column(TypeName = "money")]
        public decimal CreditLimit { get; set; }
        public string? Logo { get; set; } = default!;
        // navigation property
        public virtual ICollection<SupplyAddress> SupplyAddresses { get; set; } = new List<SupplyAddress>();
    }

    public class SupplyAddress
    {
        public int SupplyAddressId { get; set; }
        [Required, ForeignKey("Supplier")]
        public int SupplierId { get; set; }
        [Required]
        public string ContactPerson { get; set; } = default!;
        [Required, Phone]
        public string Phone { get; set; } = default!;
        public string Address { get; set; } = default!;
        public virtual Supplier? Supplier { get; set; }
    }
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Supplier> Suppliers { get; set; } = default!;
        public DbSet<SupplyAddress> SupplyAddresses { get; set; } = default!;
    }
}
