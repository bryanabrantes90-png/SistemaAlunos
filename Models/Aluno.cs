using System.ComponentModel.DataAnnotations;

namespace SistemaAlunos.Models
{
    public class Aluno
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A idade é obrigatória.")]
        [Range(1, 120, ErrorMessage = "Digite uma idade válida.")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "O curso é obrigatório.")]
        public string Curso { get; set; }
    }
}