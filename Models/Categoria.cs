using System.ComponentModel.DataAnnotations;

public class Categoria
{
    [Key]
    public int IdCategoria { get; set; }

    public string NombreCategoria { get; set; } = string.Empty;
}