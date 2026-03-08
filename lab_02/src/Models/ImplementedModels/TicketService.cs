using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlitzFlug.Models
{
    public class TicketService
    {
        [Key]
        [ForeignKey("Ticket")]
        public Int64 TicketId { get; set; }
        [Key]
        [ForeignKey("Service")]
        public Int64 ServiceId { get; set; }
        public Ticket Ticket { get; set; } = null!;
        public Service Service { get; set; } = null!;
    }
}
