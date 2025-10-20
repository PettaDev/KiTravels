using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Models;

[Table("roteiro_itens")]
[Index("RoteiroId", "DataItem", "Ordem", Name = "idx_roteiro_itens_data_ordem")]
public partial class RoteiroItem
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("roteiro_id")]
    public Guid RoteiroId { get; set; }

    [Column("data_item")]
    public DateOnly DataItem { get; set; }

    [Column("hora_inicio")]
    public TimeOnly? HoraInicio { get; set; }

    [Column("hora_fim")]
    public TimeOnly? HoraFim { get; set; }

    [Column("ordem")]
    public int? Ordem { get; set; }

    [Column("titulo")]
    [StringLength(255)]
    public string Titulo { get; set; } = null!;

    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("localizacao")]
    [StringLength(255)]
    public string? Localizacao { get; set; }

    [Column("custo_estimado")]
    [Precision(10, 2)]
    public decimal? CustoEstimado { get; set; }

    [Column("moeda")]
    [StringLength(3)]
    public string? Moeda { get; set; }

    [Column("criado_em", TypeName = "timestamp without time zone")]
    public DateTime? CriadoEm { get; set; }

    [InverseProperty("RoteiroItem")]
    public virtual ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();

    [ForeignKey("RoteiroId")]
    [InverseProperty("RoteiroItens")]
    public virtual Roteiro Roteiro { get; set; } = null!;
}
