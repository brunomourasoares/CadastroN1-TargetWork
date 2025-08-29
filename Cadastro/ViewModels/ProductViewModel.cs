using System.ComponentModel.DataAnnotations;
using Cadastro.Domain.Entities;

namespace Cadastro.ViewModels
{
    public class ProductViewModel
    {
        [Key]
        [Display(Name = "Código")]
        [Required(ErrorMessage = "O código é requerido.")]
        public int Id { get; set; }

        [Display(Name = "Nome do Produto")]
        [Required(ErrorMessage = "O nome é requerido.")]
        public string Name { get; set; }

        [Display(Name = "Valor")]
        [Required(ErrorMessage = "O valor é requerido.")]
        public string Value { get; set; }

        [Display(Name = "Disponível")]
        public bool Active { get; set; }
        
        [Display(Name = "Categoria")]
        [Required(ErrorMessage = "A categoria é requerida.")]
        public int IdCategory { get; set; }
        
        [Display(Name = "Cliente")]
        [Required(ErrorMessage = "O nome do cliente é requerido.")]
        public int IdClient { get; set; }
        
        public Category Category { get; set; }
        
        public Client Client { get; set; }
    }
}