using Microsoft.AspNetCore.Mvc;
using CalculatorMVC.Models;
using Microsoft.AspNetCore.Http;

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
            // Очищаем все ошибки
            ModelState.Clear();

            if (button == "clear")
            {
                model.Operand1 = 0;
                model.Operand2 = 0;
                model.Operation = null;
                model.Result = 0;
                _previousResult = null;
                ViewBag.Message = "Поля очищены";
                ViewBag.MessageType = "success";
                return View(model);
            }

            // Получаем значения из формы
            string operand1Str = Request.Form["Operand1"];
            string operand2Str = Request.Form["Operand2"];
            string operation = Request.Form["Operation"];

            bool hasError = false;

            // ПРОВЕРКА 1: Первое число
            if (string.IsNullOrWhiteSpace(operand1Str))
            {
                ModelState.AddModelError("Operand1", "Введите первое число");
                hasError = true;
            }
            else if (!decimal.TryParse(operand1Str, out decimal val1))
            {
                ModelState.AddModelError("Operand1", "Введите корректное число");
                hasError = true;
            }
            else
            {
                model.Operand1 = val1;
            }

            // ПРОВЕРКА 2: Второе число
            if (string.IsNullOrWhiteSpace(operand2Str))
            {
                ModelState.AddModelError("Operand2", "Введите второе число");
                hasError = true;
            }
            else if (!decimal.TryParse(operand2Str, out decimal val2))
            {
                ModelState.AddModelError("Operand2", "Введите корректное число");
                hasError = true;
            }
            else
            {
                model.Operand2 = val2;
            }

            // ПРОВЕРКА 3: Операция
            if (string.IsNullOrWhiteSpace(operation))
            {
                ModelState.AddModelError("Operation", "Выберите операцию");
                hasError = true;
            }
            else
            {
                model.Operation = operation;
            }

            // ПРОВЕРКА 4: Compare (числа равны)
            bool operand1Valid = !ModelState.ContainsKey("Operand1") || ModelState["Operand1"].Errors.Count == 0;
            bool operand2Valid = !ModelState.ContainsKey("Operand2") || ModelState["Operand2"].Errors.Count == 0;

            if (operand1Valid && operand2Valid && !hasError)
            {
                if (model.Operand1 != model.Operand2)
                {
                    ModelState.AddModelError("Operand2", "Второе число должно совпадать с первым числом");
                    hasError = true;
                }
            }

            // ПРОВЕРКА 5: Деление на ноль
            if (model.Operation == "/" && model.Operand2 == 0 && operand2Valid && !hasError)
            {
                ModelState.AddModelError("Operand2", "Деление на ноль невозможно!");
                hasError = true;
            }

            // Если есть ошибки - показываем
            if (hasError)
            {
                int errorCount = ModelState.Values.SelectMany(v => v.Errors).Count();
                ViewBag.Message = $"Найдено {errorCount} ошибок. Пожалуйста, исправьте их.";
                ViewBag.MessageType = "warning";
                return View(model);
            }

            // ВЫЧИСЛЕНИЕ
            decimal? oldResult = _previousResult;

            switch (model.Operation)
            {
                case "+":
                    model.Result = model.Operand1 + model.Operand2;
                    break;
                case "-":
                    model.Result = model.Operand1 - model.Operand2;
                    break;
                case "*":
                    model.Result = model.Operand1 * model.Operand2;
                    break;
                case "/":
                    if (model.Operand2 != 0)
                        model.Result = model.Operand1 / model.Operand2;
                    break;
            }

            // СОХРАНЯЕМ ДАННЫЕ В SESSION (вариант 3)
            // Формат: "1 + 2 = 3"
            string operationText = "";
            switch (model.Operation)
            {
                case "+": operationText = "+"; break;
                case "-": operationText = "-"; break;
                case "*": operationText = "×"; break;
                case "/": operationText = "/"; break;
            }

            string operationInfo = $"{model.Operand1} {operationText} {model.Operand2} = {model.Result}";
            HttpContext.Session.SetString("LastOperation", operationInfo);
            HttpContext.Session.SetString("LastOperand1", model.Operand1.ToString());
            HttpContext.Session.SetString("LastOperand2", model.Operand2.ToString());
            HttpContext.Session.SetString("LastOperationSymbol", operationText);
            HttpContext.Session.SetString("LastResult", model.Result.ToString());

            // Сравнение с предыдущим результатом
            if (oldResult.HasValue)
            {
                if (model.Result == oldResult.Value)
                {
                    ViewBag.Message = $"Результат {model.Result} совпадает с предыдущим результатом {oldResult.Value}";
                    ViewBag.MessageType = "info";
                }
                else
                {
                    ViewBag.Message = $"Результат изменился: {oldResult.Value} → {model.Result}";
                    ViewBag.MessageType = "success";
                }
            }
            else
            {
                ViewBag.Message = $"Результат вычисления: {model.Result}";
                ViewBag.MessageType = "success";
            }

            _previousResult = model.Result;

            return View(model);
        }

        // НОВОЕ ДЕЙСТВИЕ ДЛЯ ВТОРОГО ПРЕДСТАВЛЕНИЯ
        public IActionResult History()
        {
            // Получаем данные из Session
            string lastOperation = HttpContext.Session.GetString("LastOperation");
            string lastOperand1 = HttpContext.Session.GetString("LastOperand1");
            string lastOperand2 = HttpContext.Session.GetString("LastOperand2");
            string lastOperationSymbol = HttpContext.Session.GetString("LastOperationSymbol");
            string lastResult = HttpContext.Session.GetString("LastResult");

            // Передаем данные через ViewBag
            ViewBag.LastOperation = lastOperation;
            ViewBag.LastOperand1 = lastOperand1;
            ViewBag.LastOperand2 = lastOperand2;
            ViewBag.LastOperationSymbol = lastOperationSymbol;
            ViewBag.LastResult = lastResult;

            return View();
        }
    }
}