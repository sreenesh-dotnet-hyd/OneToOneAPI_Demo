using System.ComponentModel.DataAnnotations;

namespace OneToOneAPI_Demo.Models
{
    public class Person
    {
        public int PersonId { get; set; }

        [Required]
        public string Name { get; set; }

     
        public Passport? Passport { get; set; }
    
    }

}
