using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace People.Models;

[Table("people")]
[Index(nameof(Name), IsUnique = true)]
public class Person
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [StringLength(250)]
    public string Name { get; set; } = string.Empty;

    public int Edad { get; set; }

    public DateOnly Nacimiento { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public bool Activo { get; set; }

    public bool RecibirAvisos { get; set; }

    [StringLength(150)]
    public string Curso { get; set; } = string.Empty;

    public double Nota { get; set; } = 5.0;
}