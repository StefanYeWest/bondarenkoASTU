using System;
using System.Collections.Generic;

namespace AltstuLab4.Domain
{
    /// <summary>
    /// Обертка для упражнения с поддержкой клонирования
    /// Демонстрирует поверхностное и глубокое клонирование
    /// </summary>
    public class ExerciseWrapper : ICloneable
    {
        public BaseExercise Exercise { get; set; }
        public List<string> Tags { get; set; }
        public Dictionary<string, object> Metadata { get; set; }
        
        public ExerciseWrapper(BaseExercise exercise)
        {
            this.Exercise = exercise ?? throw new ArgumentNullException(nameof(exercise));
            this.Tags = new List<string>();
            this.Metadata = new Dictionary<string, object>();
        }
        
        // Защищенный конструктор для клонирования
        protected ExerciseWrapper(ExerciseWrapper other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            // Поверхностное клонирование - копируем ссылку на Exercise
            this.Exercise = other.Exercise;
            // Поверхностное клонирование - копируем ссылку на коллекции
            this.Tags = other.Tags;
            this.Metadata = other.Metadata;
        }
        
        // Поверхностное клонирование (ICloneable)
        public object Clone()
        {
            return this.ShallowClone();
        }
        
        // Поверхностное клонирование - копируются только ссылки
        public ExerciseWrapper ShallowClone()
        {
            var clone = new ExerciseWrapper(this.Exercise)
            {
                Tags = this.Tags, // Копируется ссылка на список
                Metadata = this.Metadata // Копируется ссылка на словарь
            };
            return clone;
        }
        
        // Глубокое клонирование - создаются новые объекты
        public ExerciseWrapper DeepClone()
        {
            // Клонируем само упражнение (если оно поддерживает клонирование)
            BaseExercise? clonedExercise = null;
            if (this.Exercise is StrengthExercise strength)
            {
                clonedExercise = strength.Clone();
            }
            else if (this.Exercise is CardioExercise cardio)
            {
                clonedExercise = cardio.Clone();
            }
            else
            {
                // Если упражнение не поддерживает клонирование, используем ссылку
                clonedExercise = this.Exercise;
            }
            
            // Создаем новый объект с глубоким клонированием коллекций
            var clone = new ExerciseWrapper(clonedExercise)
            {
                // Глубокое клонирование списка
                Tags = new List<string>(this.Tags),
                // Глубокое клонирование словаря (поверхностное для значений)
                Metadata = new Dictionary<string, object>(this.Metadata)
            };
            
            return clone;
        }
        
        public override string ToString()
        {
            return $"ExerciseWrapper: {this.Exercise?.Name ?? "null"} [Tags: {this.Tags.Count}, Metadata: {this.Metadata.Count}]";
        }
    }
}

