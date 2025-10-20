using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Models;

[Table("voos")]
[Index("ViagemId", "Partida", Name = "idx_voos_viagem_partida")]
public partial class Voo
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("viagem_id")]
    public Guid ViagemId { get; set; }

    [Column("numero_voo")]
    [StringLength(30)]
    public string? NumeroVoo { get; set; }

    [Column("companhia")]
    [StringLength(100)]
    public string? Companhia { get; set; }

    [Column("origem")]
    [StringLength(100)]
    public string? Origem { get; set; }

    [Column("destino")]
    [StringLength(100)]
    public string? Destino { get; set; }

    [Column("partida", TypeName = "timestamp without time zone")]
    public DateTime? Partida { get; set; }

    [Column("chegada", TypeName = "timestamp without time zone")]
    public DateTime? Chegada { get; set; }

    [Column("preco")]
    [Precision(10, 2)]
    public decimal? Preco { get; set; }

    [Column("moeda")]
    [StringLength(3)]
    public string? Moeda { get; set; }

    [Column("classe_assento")]
    [StringLength(50)]
    public string? ClasseAssento { get; set; }

    [Column("observacoes")]
    public string? Observacoes { get; set; }

    [Column("criado_em", TypeName = "timestamp without time zone")]
    public DateTime? CriadoEm { get; set; }

    [ForeignKey("ViagemId")]
    [InverseProperty("Voos")]
    public virtual Viagem Viagem { get; set; } = null!;
}
