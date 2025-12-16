using System;

namespace AltstuLab4.Domain
{
    /// <summary>
    /// Производный класс для силовых упражнений
    /// Демонстрирует наследование, protected, переопределение методов
    /// Множественное наследование: от абстрактного класса BaseExercise и интерфейсов IExercisable, ICloneableExercise
    /// </summary>
    public class StrengthExercise : BaseExercise, IExercisable, ICloneableExercise
    {
        // Protected поля для демонстрации protected
        protected int Sets { get; set; }
        protected int Reps { get; set; }
        protected double WeightKg { get; set; }
        
        // Вызов конструктора базового класса через base()
        public StrengthExercise(string id, string name, int sets, int reps, double weightKg)
            : base(id, name, "strength") // Вызов конструктора базового класса
        {
            this.Sets = sets;
            this.Reps = reps;
            this.WeightKg = weightKg;
            this.DifficultyLevel = CalculateDifficulty(); // Использование protected поля
            this.ValidateDifficulty(); // Использование protected метода
        }
        
        // Конструктор копирования с вызовом base
        protected StrengthExercise(StrengthExercise other)
            : base(other) // Вызов защищенного конструктора копирования базового класса
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            this.Sets = other.Sets;
            this.Reps = other.Reps;
            this.WeightKg = other.WeightKg;
        }
        
        // Переопределение абстрактного метода (обязательно)
        public override bool CanPerform(AthleteAccount athlete)
        {
            // Использование protected метода базового класса
            this.ValidateDifficulty();
            // Проверка доступности инвентаря
            return athlete.Prefers("barbell") || athlete.Prefers("dumbbells");
        }
        
        // Переопределение виртуального метода С вызовом базового метода
        public override string GetInstructions()
        {
            // Вызов базового метода через base
            string baseInstructions = base.GetInstructions();
            return $"{baseInstructions}\n  Выполните {this.Sets} подходов по {this.Reps} повторений с весом {this.WeightKg} кг";
        }
        
        // Переопределение виртуального метода БЕЗ вызова базового метода
        public override string GetDescription()
        {
            // Переопределение БЕЗ вызова base.GetDescription()
            return $"Strength Exercise: {this.Id} - {this.Name} [{this.Sets}x{this.Reps} @ {this.WeightKg}kg, Difficulty: {this.DifficultyLevel}]";
        }
        
        // Новый метод, не переопределяющий базовый
        public string GetWorkoutDetails()
        {
            // Доступ к protected полю базового класса
            return $"Силовое упражнение: {this.Name}, категория: {this.Category}, подходы: {this.Sets}, повторения: {this.Reps}";
        }
        
        // Метод для демонстрации доступа к protected полям
        public void UpdateCategory(string newCategory)
        {
            // Прямой доступ к protected свойству базового класса
            this.Category = newCategory;
        }
        
        private int CalculateDifficulty()
        {
            // Простой расчет сложности на основе веса и повторений
            // Ограничиваем значение диапазоном 0-10
            int difficulty = (int)(this.WeightKg / 10.0 + this.Reps / 5.0);
            return Math.Max(0, Math.Min(10, difficulty)); // Ограничение диапазоном 0-10
        }
        
        // Метод для присваивания от базового класса (аналог перегрузки оператора присваивания)
        public void AssignFrom(BaseExercise baseExercise)
        {
            if (baseExercise == null) throw new ArgumentNullException(nameof(baseExercise));
            // В C# нельзя напрямую присвоить, но можно скопировать доступные свойства
            // Это демонстрация концепции
            this.DifficultyLevel = baseExercise.GetDifficultyLevel();
        }
        
        // Метод для создания копии (для клонирования)
        public StrengthExercise Clone()
        {
            return new StrengthExercise(this);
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

