using System.ComponentModel.DataAnnotations;

namespace DateMe.Models;

public class Application
{
    [Key]
    public int ApplicationID { get; set; }

    [Required]
    public string FirstName { get; set; } = "";

    [Required]
    public string LastName { get; set; } = "";

    [Range(0, 130)]
    public int Age { get; set; }

    [Required]
    public string PhoneNumber { get; set; } = "";

    // user selects this from the dropdown
    [Range(1, int.MaxValue, ErrorMessage = "Please select a major.")]
    public int MajorID { get; set; }

    // navigation property (NOT posted from the form)
    public Major? Major { get; set; }

    public bool CreeperStalker { get; set; }
}