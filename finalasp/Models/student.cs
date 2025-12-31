using System.ComponentModel.DataAnnotations

using System.ComponentModel.DataAnnotations.Schema;

namespace finalasp.Models
{
    public class student
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string department { get; set; }
        
    }
}
