using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd3_GaitovDenisIvanovich
{
    public class Food
    {
        public string name;
        private int proteins;
        private int carbohydrates;
        private int fats;
        private double weight;

        private static List<Food> foods = new List<Food>();

        public static List<Food> GetFoods() => foods; // Лист из объектов класса

        public int Proteins // Белки
        {
            get { return proteins; }
            set { proteins = value; }
        }
        public int Carbohydrates // Углеводы
        {
            get { return carbohydrates; }
            set { carbohydrates = value; }
        }
        public int Fats // Жиры
        {
            get { return fats; }
            set { fats = value; }
        }
        public double Weight // Вес
        {
            get { return weight; }
            set { weight = value; }
        }

        public Food() // Конструктор
        {

        }

        public Food(string _name, int _protein, int _carbohydrates, int _fats, double _weight) // Конструктор
        {
            name = _name;
            proteins = _protein;
            carbohydrates = _carbohydrates;
            fats = _fats;
            weight = _weight;
        }

        public virtual double Quality() // Метод расчета качества
        {
            return carbohydrates * 4 + proteins * 4;
        }

        public static string Info() // Метод вывода информации об объекте
        {
            string rez = "";
            foreach (Food food in foods) rez += $"{food.name}\nОбщий вес: {food.weight}г\nБелок: {food.proteins}г\nУглеводов: {food.carbohydrates}г\nЖиров: {food.fats}\n\n";
            return rez;
        }

        public static void AddFood(Food food) // Добавление объекта
        {
            foods.Add(food);
        }
        public static void AddFood(string _name, int _proteins, int _carbohydrates, int _fats, double _weight) // Добавление по полям
        {
            foods.Add(new Food{
                name = _name,
                Proteins = _proteins,
                Carbohydrates = _carbohydrates,
                Fats = _fats,
                Weight = _weight
            });
        }
        public static void AddFood(Food food, double _newWeight) // Добавление существующего с новым весом
        {
            Food new_food = new Food();
            new_food.name = food.name;
            new_food.Proteins = food.Proteins;
            new_food.Carbohydrates = food.Carbohydrates;
            new_food.Fats = food.Fats;
            new_food.Weight = _newWeight;

            foods.Add(new_food);
        }

        public static void RemFood(Food food) // Удаление объекта
        {
            foods.Remove(food);
        }
        public static void RemFood(string _name) // Удаление по имени
        {
            Food food = foods.FirstOrDefault(f => f.name == _name);

            foods.Remove(food);
        }
        public static void RemFood(int index) // Удаление по индексу
        {
            foods = foods
                    .Where((food, i) => i != index)
                    .ToList();
        }
    }
}
