using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace E_Ticket_Web_APP.Models
{
    public class Cinema
    {
        [Key]
        //prop is use as Shortcut for public int Id { get; set; } property
        public int Id { get; set; } 
        public string Logo { get; set; }
        public string Name { get; set; }    
        public string Description { get; set; }

        //Relationships

        public List<Movie> Movies { get; set; }

    }
}
