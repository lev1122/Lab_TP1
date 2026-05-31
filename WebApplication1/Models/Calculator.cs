using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class Calculator
    {
        [Display(Name = "Первый операнд")]
        [Required(ErrorMessage = "Пожалуйста, введите первое число.")]
        public byte Operand1 { get; set; }

        [Display(Name = "Второй операнд")]
        [Compare("Operand1", ErrorMessage = "Второе число должно совпадать с первым.")]
        public byte Operand2 { get; set; }

        [Display(Name = "Операция")]
        public string Operation { get; set; }

        [Display(Name = "Результат вычисления")]
        public decimal Result { get; set; }
    }
}