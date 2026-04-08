using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TP1LAB.Models;

namespace TP1LAB.Controllers
{
    public class CalculatorController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Результат ещё не вычислен";
            return View(new CalculatorModel());
        }

        [HttpPost]
        public ActionResult Index(CalculatorModel model, string calculatorAction)
        {
            //кнопка clear
            if (calculatorAction == "Clear")
            {
                ModelState.Clear();
                return View(new CalculatorModel());
            }

            //вычисление
            if (ModelState.IsValid)
            {
                switch (model.Operation)
                {
                    case "+":
                        model.Result = Convert.ToDouble(model.Operand1) + model.Operand2;
                        break;
                    case "-":
                        model.Result = Convert.ToDouble(model.Operand1) - model.Operand2;
                        break;
                    case "*":
                        model.Result = Convert.ToDouble(model.Operand1) * model.Operand2;
                        break;
                    case "/":
                        if (model.Operand2 != 0)
                            model.Result = Convert.ToDouble(model.Operand1) / model.Operand2;
                        else
                            ModelState.AddModelError("", "Деление на ноль!");
                        break;
                }
            }

            if (model.Result.HasValue)
            {
                if (model.Result.Value == 42)
                    ViewBag.Message = "Ура! Результат равен 42!";
                else
                    ViewBag.Message = $"Результат: {model.Result.Value}";
            }
            else
            {
                ViewBag.Message = "Ошибка ввода или деление на ноль";
            }

            if (model.Operand1.HasValue && model.Operand2.HasValue && model.Result.HasValue)
            {
                HttpCookie cookie = new HttpCookie("CalcData");
                cookie["Expression"] = $"{model.Operand1} {model.Operation} {model.Operand2} = {model.Result}";
                cookie.Expires = DateTime.Now.AddDays(1);
                Response.Cookies.Add(cookie);
            }

            return View(model);
        }

        public ActionResult ShowResult()
        {
            return View();
        }
    }
}