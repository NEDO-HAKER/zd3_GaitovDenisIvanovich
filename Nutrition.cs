using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace zd3_GaitovDenisIvanovich
{
    public class Nutrition : Food
    {
        private int calories;
        private DateTime meal_date;

        private static Hashtable nutritions = new Hashtable();

        public static Hashtable GetNutrition() => nutritions; 

        public int Calories // Каллории
        {
            get { return calories; }
            set { calories = value; }
        }
        public DateTime Meal_date // Дата приема пищи
        {
            get { return meal_date; }
            set { meal_date = value; }
        }

        public override double Quality() // Метод расчета качества
        {
            return base.Quality() * 1.2 + calories * 7;
        }

        public static void AddNutrition(string name, Nutrition nutrition) // Добавление приема пищи
        {
            nutritions.Add(name, nutrition);
        }

        public static void RemNutrition(string name) // Удаление приема пищи
        {
            nutritions.Remove(name);
        }

        public static Nutrition GetNutrition(string name) // Получение приема пищи по названию еды
        {
            return (Nutrition)nutritions[name];
        }
    }
}
