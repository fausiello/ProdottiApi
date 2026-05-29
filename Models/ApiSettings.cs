// Models/ApiSettings.cs
using System.ComponentModel.DataAnnotations;

namespace ProdottiApi.Models;

public class ApiSettings
{
    [Required]
    public string AppName { get; set; } = "";

    [Range(1, 100)]
    public int MaxPageSize { get; set; } = 50;

    public bool EnableDetailedErrors { get; set; }
}
