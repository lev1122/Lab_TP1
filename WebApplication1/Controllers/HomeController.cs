using WebApplication1.Models;
using System;
using System.Web.Mvc;

namespace CalculatorMVC.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View(new Calculator());
        }

        [HttpPost]
        public ActionResult Index(Calculator model, string action)
        {
            if (action == "Clear")
            {
                ModelState.Clear();
                return View(new Calculator { Operation = "+" });
            }

            if (action == "Calc")
            {
                if (ModelState.IsValid)
                {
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
                            {
                                model.Result = (decimal)model.Operand1 / model.Operand2;
                            }
                            else
                            {
                                ModelState.AddModelError("Operand2", "Деление на ноль невозможно!");
                            }
                            break;
                        default:
                            ModelState.AddModelError("Operation", "Выберите корректную операцию");
                            break;
                    }

                    ViewBag.TargetValue = 100m;

                    string operationString = $"{model.Operand1} {model.Operation} {model.Operand2} = {model.Result}";
                    Session["LastOperation"] = operationString;
                }
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Details()
        {
            string operationString = Session["LastOperation"] as string;

            if (!string.IsNullOrEmpty(operationString))
            {
                char[] searchChars = { '=' };
                int index = operationString.IndexOfAny(searchChars);

                if (index != -1)
                {
                    string leftPart = operationString.Substring(0, index);
                    string rightPart = operationString.Substring(index + 1);
                    operationString = leftPart + "равно" + rightPart;
                }
            }
            ViewBag.ProcessedOperation = operationString;
            return View();
        }
    }
}