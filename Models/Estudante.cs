using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StudentAPI.Models;

public class Estudante : IEntity
{
    [ Key ]
public int Id { get; set; }

[Required(ErrorMessage = "O nome é obrigatório")]
[StringLength(80)]
public string? Nome { get; set; }

[Required]
[StringLength(18)]
[EmailAddress]
public string? Email { get; set; } 

[Required]
[StringLength(9)]
public string? Telefone { get; set; }

[ForeignKey("CursoId")]
public int CursoId { get; set; }
public Curso? Course { get; set; } //Variável de navegação para a entidade de domínioCurso
ICollection<Matricula>? Matriculas { get; set; } = new List<Matricula>();

}
