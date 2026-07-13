using System.ComponentModel.DataAnnotations;

namespace GLFeedbackApp
{
    public class Feedbacks
    {
        [Required(ErrorMessage ="Please fill out your name.")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Please insert your email address.")]
        public string Email { get; set;  }

        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters")]
        public string Comment { get; set; }


    }
}
