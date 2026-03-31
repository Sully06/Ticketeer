/*
 * Name: Sully
 * Assignment: Web Site Add Validation 
 * I certify that this is my own original work. 
 * No unauthorized assistance was used in this application.
 */
using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "please enter a title for the ticket.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "title must be between 3 and 50 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "please provide a description of the issue.")]
        [MaxLength(500, ErrorMessage = "description cannot exceed 500 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "priority level is required.")]
        public string Priority { get; set; }
    }
}
