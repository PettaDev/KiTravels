using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Models;

[Table("categorias_gastos")]
[Index("Codigo", Name = "categorias_gastos_codigo_key", IsUnique = true)]
public partial class CategoriasGasto
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("codigo")]
    [StringLength(50)]
    public string Codigo { get; set; } = null!;

    [Column("nome")]
    [StringLength(100)]
    public string Nome { get; set; } = null!;

    [Column("descricao")]
    public string? Descricao { get; set; }

    [InverseProperty("Categoria")]
    public virtual ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();
}
