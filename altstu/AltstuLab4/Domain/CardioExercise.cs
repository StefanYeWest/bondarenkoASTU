using System;

namespace AltstuLab4.Domain
{
    /// <summary>
    /// Производный класс для кардио упражнений
    /// Демонстрирует наследование, переопределение методов без вызова base
    /// Множественное наследование: от абстрактного класса BaseExercise и интерфейсов IExercisable, ICloneableExercise
    /// </summary>
    public class CardioExercise : BaseExercise, IExercisable, ICloneableExercise
    {
        // Protected поля
        protected double DistanceKm { get; set; }
        protected double SpeedKmh { get; set; }
        protected int DurationMinutes { get; set; }
        
        // Вызов конструктора базового класса через base()
        public CardioExercise(string id, string name, double distanceKm, double speedKmh)
            : base(id, name, "cardio") // Вызов конструктора базового класса
        {
            this.DistanceKm = distanceKm;
            this.SpeedKmh = speedKmh;
            this.DurationMinutes = (int)(distanceKm / speedKmh * 60);
            this.DifficultyLevel = CalculateDifficulty();
            this.ValidateDifficulty(); // Использование protected метода
        }
        
        // Конструктор копирования
        protected CardioExercise(CardioExercise other)
            : base(other) // Вызов защищенного конструктора копирования базового класса
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            this.DistanceKm = other.DistanceKm;
            this.SpeedKmh = other.SpeedKmh;
            this.DurationMinutes = other.DurationMinutes;
        }
        
        // Переопределение абстрактного метода
        public override bool CanPerform(AthleteAccount athlete)
        {
            // Для кардио не требуется специального инвентаря
            return true;
        }
        
        // Переопределение виртуального метода БЕЗ вызова базового метода
        public override string GetInstructions()
        {
            // Переопределение БЕЗ вызова base.GetInstructions()
            return $"Пробегите {this.DistanceKm} км со скоростью {this.SpeedKmh} км/ч (время: {this.DurationMinutes} минут)";
        }
        
        // Переопределение виртуального метода БЕЗ вызова базового метода
        public override string GetDescription()
        {
            // Переопределение БЕЗ вызова base.GetDescription()
            return $"Cardio Exercise: {this.Id} - {this.Name} [{this.DistanceKm} км @ {this.SpeedKmh} км/ч, Duration: {this.DurationMinutes} мин]";
        }
        
        private int CalculateDifficulty()
        {
            // Расчет сложности на основе дистанции и скорости
            // Ограничиваем значение диапазоном 0-10
            int difficulty = (int)(this.DistanceKm * 1.5 + this.SpeedKmh / 3.0);
            return Math.Max(0, Math.Min(10, difficulty)); // Ограничение диапазоном 0-10
        }
        
        // Метод для присваивания от базового класса
        public void AssignFrom(BaseExercise baseExercise)
        {
            if (baseExercise == null) throw new ArgumentNullException(nameof(baseExercise));
            this.DifficultyLevel = baseExercise.GetDifficultyLevel();
        }
        
        // Метод для создания копии
        public CardioExercise Clone()
        {
            return new CardioExercise(this);
        }
        
        // Реализация интерфейса IExercisable
        string IExercisable.Code => this.Id;
        string IExercisable.Title => this.Name;
        bool IExercisable.CanPerform(AthleteAccount athlete) => this.CanPerform(athlete);
        string IExercisable.GetInstructions() => this.GetInstructions();
        
        // Реализация интерфейса ICloneableExercise
        IExercisable ICloneableExercise.Clone() => this.Clone();
        IExercisable ICloneableExercise.ShallowClone() => this.Clone(); // Для упражнений shallow = deep
    }
}

