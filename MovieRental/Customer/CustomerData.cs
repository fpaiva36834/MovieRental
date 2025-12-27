using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieRental.Customer
{
    public class CustomerData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public CustomerData() 
            :this(0, string.Empty, null, null)
        { }

        public CustomerData(CustomerData c)
            : this(c.Id, c.Name, c.Name, c.Phone)
        { }

        public CustomerData(int id, string name, string? email, string? phone)
        {
            Id = id;
            Name = name;
            Email = email;
            Phone = phone;
        }
    }
}
