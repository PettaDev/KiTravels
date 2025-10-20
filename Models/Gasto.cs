using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Models;

[Table("gastos")]
[Index("ViagemId", "CategoriaId", "DataGasto", Name = "idx_gastos_viagem_categoria_data")]
public partial class Gasto
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("viagem_id")]
    public Guid ViagemId { get; set; }

    [Column("roteiro_item_id")]
    public Guid? RoteiroItemId { get; set; }

    [Column("usuario_pagou_id")]
    public Guid? UsuarioPagouId { get; set; }

    [Column("categoria_id")]
    public Guid CategoriaId { get; set; }

    [Column("valor")]
    [Precision(12, 2)]
    public decimal Valor { get; set; }

    [Column("moeda")]
    [StringLength(3)]
    public string? Moeda { get; set; }

    [Column("data_gasto")]
    public DateOnly? DataGasto { get; set; }

    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("criado_em", TypeName = "timestamp without time zone")]
    public DateTime? CriadoEm { get; set; }

    [ForeignKey("CategoriaId")]
    [InverseProperty("Gastos")]
    public virtual CategoriasGasto Categoria { get; set; } = null!;

    [ForeignKey("RoteiroItemId")]
    [InverseProperty("Gastos")]
    public virtual RoteiroItem? RoteiroItem { get; set; }

    [ForeignKey("UsuarioPagouId")]
    [InverseProperty("Gastos")]
    public virtual Usuario? UsuarioPagou { get; set; }

    [ForeignKey("ViagemId")]
    [InverseProperty("Gastos")]
    public virtual Viagem Viagem { get; set; } = null!;
}
