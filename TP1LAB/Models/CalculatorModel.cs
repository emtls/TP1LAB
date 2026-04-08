using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TP1LAB.Models
{
    public class CalculatorModel
    {
        [Required(ErrorMessage = "Поле Operand1 обязательно для заполнения")]
        public sbyte? Operand1 { get; set; }

        [Required(ErrorMessage = "Подтвердите Operand1")]
        [Compare("Operand1", ErrorMessage = "Значения не совпадают")]
        public sbyte? ConfirmOperand1 { get; set; }

        [Required(ErrorMessage = "Поле Operand2 обязательно для заполнения")]
        public double? Operand2 { get; set; }

        public string Operation { get; set; }
        public double? Result { get; set; }
    }
}