using System.ComponentModel.DataAnnotations;

namespace FeriDockerCI.Models;

public class ApiItem
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
