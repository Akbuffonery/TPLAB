using System.ComponentModel.DataAnnotations;

namespace CalculatorMVC.Models
{
    public class CalculatorModel
    {
        [Required(ErrorMessage = "Введите целое число")]
        public long Operand1 { get; set; }

        [Required(ErrorMessage = "Введите число")]
        [RegularExpression(@"^-?\d+[,.]?\d*$", ErrorMessage = "Введите корректное число")]
        public decimal Operand2 { get; set; }

        [Required(ErrorMessage = "Выберите операцию")]
        public string Operation { get; set; }

        public decimal Result { get; set; }
    }
}