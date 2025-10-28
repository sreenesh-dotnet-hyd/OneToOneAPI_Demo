using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPI_Demo.Models
{
    public class Passport
    {
        [Key]
        public int PassportNumber { get; set; }

        [ForeignKey("Person")]
        public int PersonId { get; set; }

        public Person? Person { get; set; }


        public DateOnly IssueDate { get; set; }

        public DateOnly ExpiryDate { get; set; }


    }
}
