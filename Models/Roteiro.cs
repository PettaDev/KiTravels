using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Models;

[Table("roteiros")]
public partial class Roteiro
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("viagem_id")]
    public Guid ViagemId { get; set; }

    [Column("nome")]
    [StringLength(200)]
    public string Nome { get; set; } = null!;

    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("criado_em", TypeName = "timestamp without time zone")]
    public DateTime? CriadoEm { get; set; }

    [InverseProperty("Roteiro")]
    public virtual ICollection<RoteiroItem> RoteiroItens { get; set; } = new List<RoteiroItem>();

    [ForeignKey("ViagemId")]
    [InverseProperty("Roteiros")]
    public virtual Viagem Viagem { get; set; } = null!;
}
