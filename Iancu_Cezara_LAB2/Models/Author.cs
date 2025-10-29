using System.ComponentModel.DataAnnotations;

namespace Iancu_Cezara_LAB2.Models
{
    public class Author
    {
        public int ID { get; set; }
        [Required, StringLength(100)]
        public string FirstName { get; set; }

        [Required, StringLength(100)]
        public string LastName { get; set; }

        [Display(Name = "Full Name")] 
        public string FullName
        {
            get 
            {
                return FirstName + " " + LastName;
            }
        }
        public ICollection<Book>? Books { get; set; }
    }
}

