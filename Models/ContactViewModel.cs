using System.ComponentModel.DataAnnotations;

namespace BlueNexoResort.Models;

public class ContactViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a subject.")]
    [StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a message.")]
    [StringLength(4000)]
    public string Message { get; set; } = string.Empty;
}
