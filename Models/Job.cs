using System. ComponentModel.DataAnnotations;

namespace JobsApi.Models;

/// <summary>
/// Un empLeo. Se usa tanto para Leer de La base de datos como para el JSON del frontend.
/// [Required] hace que La API responda 400 automáticamente si falta el dato.
/// </summary>
public class Job
{
public int Id { get; set; }

[Required]
public string Title { get; set; } = "";

[Required]
public string Type { get; set; } = ""; // FuLL-Time, Part-Time, Remote, Internship

public string? Description { get; set; }

[Required]
public string Location { get; set; } = "";

[Required]
public string Salary { get; set; } = "";

[Required]
public Company Company { get; set; } = new();
}