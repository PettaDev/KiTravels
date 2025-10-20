using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Models;

[Table("usuarios")]
[Index("Email", Name = "usuarios_email_key", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("nome")]
    [StringLength(150)]
    public string Nome { get; set; } = null!;

    [Column("email")]
    [StringLength(255)]
    public string Email { get; set; } = null!;

    [Column("senha_hash")]
    public byte[] SenhaHash { get; set; } = null!;

    [Column("senha_salt")]
    public byte[] SenhaSalt { get; set; } = null!;

    [Column("telefone")]
    [StringLength(30)]
    public string? Telefone { get; set; }

    [Column("criado_em", TypeName = "timestamp without time zone")]
    public DateTime? CriadoEm { get; set; }

    [InverseProperty("UsuarioPagou")]
    public virtual ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();

    [InverseProperty("Usuario")]
    public virtual ICollection<Viagem> Viagens { get; set; } = new List<Viagem>();
}
