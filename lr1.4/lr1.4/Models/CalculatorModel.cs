using System.ComponentModel.DataAnnotations;

namespace CalculatorMVC.Models
{
    public class CalculatorModel
    {
        [Required(ErrorMessage = "Введите первое число")]
        public decimal Operand1 { get; set; }

        [Required(ErrorMessage = "Введите второе число")]
        [Compare("Operand1", ErrorMessage = "Второе число должно совпадать с первым числом")]
        public decimal Operand2 { get; set; }

        [Required(ErrorMessage = "Выберите операцию")]
        public string Operation { get; set; }

        public decimal Result { get; set; }
    }
}