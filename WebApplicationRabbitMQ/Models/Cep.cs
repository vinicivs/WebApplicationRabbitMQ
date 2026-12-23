using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationRabbitMQ.Models
{
    [Table("cep")] // nome da tabela no banco
    public class Cep
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("codigo")]
        [Required(ErrorMessage = "O CEP é obrigatório")]
        [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "Formato válido: 00000-000")]
        public string Codigo { get; set; } = string.Empty;

        [Column("logradouro")]
        [Required(ErrorMessage = "O logradouro é obrigatório")]
        [StringLength(200, ErrorMessage = "Máximo de 200 caracteres")]
        public string Logradouro { get; set; } = string.Empty;
        [Column("numero")]
        public string? Numero { get; set; }
        [Column("complemento")]
        public string? Complemento { get; set; }

        [Column("bairro")]
        [Required(ErrorMessage = "O bairro é obrigatório")]
        [StringLength(100)]
        public string Bairro { get; set; } = string.Empty;

        [Column("cidade")]
        [Required(ErrorMessage = "A cidade é obrigatória")]
        [StringLength(100)]
        public string Cidade { get; set; } = string.Empty;

        [Column("uf")]
        [Required(ErrorMessage = "O estado é obrigatório")]
        [StringLength(2, ErrorMessage = "Use a sigla do estado (ex: SP)")]
        public string Uf { get; set; } = string.Empty;
    }

}
