using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Models;

[Table("viagens")]
public partial class Viagem
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("usuario_id")]
    public Guid UsuarioId { get; set; }

    [Column("titulo")]
    [StringLength(255)]
    public string Titulo { get; set; } = null!;

    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("data_inicio")]
    public DateOnly? DataInicio { get; set; }

    [Column("data_fim")]
    public DateOnly? DataFim { get; set; }

    [Column("moeda")]
    [StringLength(3)]
    public string? Moeda { get; set; }

    [Column("criado_em", TypeName = "timestamp without time zone")]
    public DateTime? CriadoEm { get; set; }

    [InverseProperty("Viagem")]
    public virtual ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();

    [InverseProperty("Viagem")]
    public virtual ICollection<Roteiro> Roteiros { get; set; } = new List<Roteiro>();

    [ForeignKey("UsuarioId")]
    [InverseProperty("Viagens")]
    public virtual Usuario Usuario { get; set; } = null!;

    [InverseProperty("Viagem")]
    public virtual ICollection<Voo> Voos { get; set; } = new List<Voo>();
}
