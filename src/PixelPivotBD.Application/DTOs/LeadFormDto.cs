using System.ComponentModel.DataAnnotations;
using PixelPivotBD.Domain.Enums;

namespace PixelPivotBD.Application.DTOs;

/// <summary>
/// Bound by the contact / quote / callback forms. Validation lives here rather than on the
/// entity so the public surface can be stricter than the storage model.
/// </summary>
public class LeadFormDto
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 150 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200)]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^[+]?[0-9\s\-().]{7,20}$", ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(50)]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Subject")]
    public string? Subject { get; set; }

    [StringLength(4000, ErrorMessage = "Message cannot exceed 4000 characters.")]
    [Display(Name = "Your Message")]
    public string? Message { get; set; }

    [StringLength(150)]
    [Display(Name = "Service Required")]
    public string? ServiceInterest { get; set; }

    [StringLength(250)]
    [Display(Name = "Moving From")]
    public string? MovingFrom { get; set; }

    [StringLength(250)]
    [Display(Name = "Moving To")]
    public string? MovingTo { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Preferred Date")]
    public DateTime? PreferredDate { get; set; }

    [StringLength(100)]
    [Display(Name = "Estimated Budget")]
    public string? Budget { get; set; }

    public LeadSource Source { get; set; } = LeadSource.ContactForm;

    [Display(Name = "I agree to the Privacy Policy")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "Please accept the privacy policy to continue.")]
    public bool ConsentGiven { get; set; }

    /// <summary>
    /// Honeypot. Real users never see this input, so any value means a bot filled the form.
    /// </summary>
    public string? Website { get; set; }
}

/// <summary>Footer / popup newsletter sign-up.</summary>
public class NewsletterDto
{
    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Name { get; set; }

    [StringLength(100)]
    public string? SourceSection { get; set; }

    /// <summary>Honeypot, see <see cref="LeadFormDto.Website"/>.</summary>
    public string? Website { get; set; }
}
