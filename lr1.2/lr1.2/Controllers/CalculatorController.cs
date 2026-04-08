using Microsoft.AspNetCore.Mvc;
using CalculatorMVC.Models;
using System.Globalization;

namespace CalculatorMVC.Controllers
{
    public class CalculatorController : Controller
    {
        private static decimal? _previousResult = null;

        [HttpGet]
        public IActionResult Index()
        {
            _previousResult = null;
            return View(new CalculatorModel());
        }

        [HttpPost]
        public IActionResult Index(CalculatorModel model, string button)
        {
            // Пункт 5: Проверка по значению атрибута value
            if (button == "clear")
            {
                model.Operand1 = 0;
                model.Operand2 = 0;
                model.Operation = null;
                model.Result = 0;
                _previousResult = null;
                ViewBag.Message = "Поля очищены";
                return View(model);
            }

            // Ручная обработка Operand2 для поддержки точки и запятой
            if (Request.Form.ContainsKey("Operand2"))
            {
                string operand2Str = Request.Form["Operand2"].ToString();
                operand2Str = operand2Str.Replace(',', '.');
                if (decimal.TryParse(operand2Str, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal operand2))
                {
                    model.Operand2 = operand2;
                }
                else
                {
                    ModelState.AddModelError("Operand2", "Введите корректное десятичное число");
                }
            }

            if (ModelState.IsValid)
            {
                decimal? oldResult = _previousResult;

                switch (model.Operation)
                {
                    case "+":
                        model.Result = (decimal)model.Operand1 + model.Operand2;
                        break;
                    case "-":
                        model.Result = (decimal)model.Operand1 - model.Operand2;
                        break;
                    case "*":
                        model.Result = (decimal)model.Operand1 * model.Operand2;
                        break;
                    case "/":
                        if (model.Operand2 != 0)
                            model.Result = (decimal)model.Operand1 / model.Operand2;
                        else
                            ModelState.AddModelError("", "Деление на ноль!");
                        break;
                }

                // Пункт 2: Проверка равенства с предыдущим результатом
                if (ModelState.IsValid)
                {
                    if (oldResult.HasValue)
                    {
                        if (model.Result == oldResult.Value)
                            ViewBag.Message = $"Результат {model.Result} совпадает с предыдущим {oldResult.Value}";
                        else
                            ViewBag.Message = $"Результат изменился: {oldResult.Value} → {model.Result}";
                    }
                    else
                    {
                        ViewBag.Message = $"Результат: {model.Result}";
                    }
                    _previousResult = model.Result;
                }
            }

            return View(model);
        }
    }
}