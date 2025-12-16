# Описание программы (Лабораторная работа №6 - C#)

## Код программы

Программа представляет собой систему управления тренировками и прогрессом спортсмена, реализованную на C# с использованием наследования, полиморфизма, интерфейсов и различных техник объектно-ориентированного программирования.

### Основные изменения в лабораторной работе №6:

#### 1. Производные классы

**Созданы производные классы от базовых:**

- `StrengthExercise` - наследуется от абстрактного класса `BaseExercise` и реализует интерфейсы `IExercisable`, `ICloneableExercise` (множественное наследование)
  - Добавлены поля: `Sets`, `Reps`, `WeightKg` (protected)
  - Специализированные методы для силовых упражнений
  
- `CardioExercise` - наследуется от `BaseExercise` и реализует интерфейсы `IExercisable`, `ICloneableExercise`
  - Добавлены поля: `DistanceKm`, `SpeedKmh`, `DurationMinutes` (protected)
  - Специализированные методы для кардио упражнений

- `AdvancedTrainingSession` - наследуется от `TrainingSession` и реализует `IDisposable`
  - Добавлены поля: `_notes`, `CreatedAt`
  - Демонстрация виртуального `Dispose` метода

**Пример использования:**
```csharp
var strength = new StrengthExercise("str_001", "Приседания", 3, 10, 100.0);
var cardio = new CardioExercise("card_001", "Бег", 5.0, 10.0);
var advancedSession = new AdvancedTrainingSession("adv_001", "Advanced Session");
```

#### 2. Модификатор protected

**Демонстрация использования protected:**

- В базовом классе `BaseExercise`: свойства `Category` и `DifficultyLevel` объявлены как `protected`
- Защищенный метод `ValidateDifficulty()` доступен только в производных классах
- Производные классы имеют прямой доступ к protected свойствам и методам базового класса

**Пример:**
```csharp
public class StrengthExercise : BaseExercise
{
    public StrengthExercise(string id, string name, int sets, int reps, double weightKg)
        : base(id, name, "strength")
    {
        this.Sets = sets;
        this.DifficultyLevel = CalculateDifficulty(); // Доступ к protected свойству
        this.ValidateDifficulty(); // Доступ к protected методу
    }
    
    public void UpdateCategory(string newCategory)
    {
        this.Category = newCategory; // Прямой доступ к protected свойству
    }
}
```

#### 3. Перегрузка методов базового класса

**Демонстрация переопределения методов:**

**С вызовом базового метода (через `base`):**
- `StrengthExercise.GetInstructions()` - переопределяет виртуальный метод и вызывает `base.GetInstructions()`

**БЕЗ вызова базового метода:**
- `CardioExercise.GetInstructions()` - переопределяет виртуальный метод без вызова базового
- `CardioExercise.GetDescription()` - полностью переопределяет описание

**Пример:**
```csharp
// С вызовом base
public override string GetInstructions()
{
    string baseInstructions = base.GetInstructions(); // Вызов базового метода
    return $"{baseInstructions}\n  Выполните {this.Sets} подходов...";
}

// БЕЗ вызова base
public override string GetInstructions()
{
    return $"Пробегите {this.DistanceKm} км..."; // Без вызова base
}
```

#### 4. Виртуальные функции

**Демонстрация виртуальных функций:**

- `BaseExercise.CanPerform()` - абстрактный метод (обязателен для переопределения)
- `BaseExercise.GetInstructions()` - виртуальный метод с реализацией по умолчанию
- `BaseExercise.GetDescription()` - виртуальный метод с реализацией по умолчанию
- `BaseExercise.PerformCheck()` - невиртуальный метод, который вызывает виртуальную функцию `CanPerform()`

**Вызов виртуальной функции через невиртуальную функцию базового класса:**
```csharp
public string PerformCheck(AthleteAccount athlete)
{
    // Невиртуальная функция вызывает виртуальную функцию
    bool canDo = this.CanPerform(athlete); // Виртуальный вызов
    return canDo ? $"Can perform: {this.GetInstructions()}" : "Cannot perform";
}
```

**Вызов через динамические объекты базового и производного классов:**
```csharp
BaseExercise strength = new StrengthExercise("str_001", "Приседания", 3, 10, 100.0);
BaseExercise cardio = new CardioExercise("card_001", "Бег", 5.0, 10.0);

// Полиморфизм - вызывается переопределенная версия
Console.WriteLine(strength.GetDescription()); // Вызов StrengthExercise.GetDescription()
Console.WriteLine(cardio.GetDescription()); // Вызов CardioExercise.GetDescription()

// Вызов через невиртуальную функцию
Console.WriteLine(strength.PerformCheck(athlete)); // Внутри вызывается виртуальный CanPerform()
```

**Демонстрация изменения работы программы, если функция не виртуальная:**
- В C# методы по умолчанию не виртуальные
- Без ключевого слова `virtual` и `override` вызывается версия базового класса
- С `virtual`/`override` работает полиморфизм - вызывается версия производного класса

#### 5. Клонирование (поверхностное и глубокое)

**Класс `ExerciseWrapper` демонстрирует оба типа клонирования:**

**Поверхностное клонирование (`ShallowClone`):**
- Копируются только ссылки на объекты
- Изменения в коллекциях клона отражаются в оригинале

**Глубокое клонирование (`DeepClone`):**
- Создаются новые объекты для всех вложенных структур
- Изменения в клоне не влияют на оригинал

**Пример:**
```csharp
var strength = new StrengthExercise("str_001", "Приседания", 3, 10, 100.0);
var wrapper = new ExerciseWrapper(strength);
wrapper.Tags.Add("upper body");

// Поверхностное клонирование
var shallowClone = wrapper.ShallowClone();
shallowClone.Tags.Add("modified");
// wrapper.Tags также содержит "modified" - коллекция общая!

// Глубокое клонирование
var deepClone = wrapper.DeepClone();
deepClone.Tags.Add("deep modified");
// wrapper.Tags не изменился - создана новая коллекция
```

#### 6. Вызов конструктора базового класса

**Демонстрация вызова конструктора базового класса через `base()`:**

- `StrengthExercise` вызывает `base(id, name, "strength")`
- `CardioExercise` вызывает `base(id, name, "cardio")`
- `AdvancedTrainingSession` вызывает `base(sessionId, title)`

**Пример:**
```csharp
public StrengthExercise(string id, string name, int sets, int reps, double weightKg)
    : base(id, name, "strength") // Вызов конструктора базового класса
{
    this.Sets = sets;
    this.Reps = reps;
    this.WeightKg = weightKg;
}
```

#### 7. Абстрактный класс

**Класс `BaseExercise` - абстрактный класс:**

- Объявлен как `abstract class BaseExercise`
- Содержит абстрактный метод `CanPerform()` - обязателен для реализации в производных классах
- Нельзя создать экземпляр абстрактного класса напрямую
- Можно создать только производные классы

**Пример:**
```csharp
// Ошибка компиляции:
// BaseExercise exercise = new BaseExercise("id", "name", "cat");

// Правильно:
BaseExercise strength = new StrengthExercise("str_001", "Приседания", 3, 10, 100.0);
BaseExercise cardio = new CardioExercise("card_001", "Бег", 5.0, 10.0);
```

#### 8. Интерфейсы

**Созданы интерфейсы для демонстрации множественного наследования:**

- `IExercisable` - интерфейс для упражнений
  - Свойства: `Code`, `Title`
  - Методы: `CanPerform()`, `GetInstructions()`

- `ICloneableExercise` - интерфейс для клонирования упражнений
  - Методы: `Clone()`, `ShallowClone()`

**Демонстрация использования интерфейсов:**
```csharp
public class StrengthExercise : BaseExercise, IExercisable, ICloneableExercise
{
    // Реализация интерфейса IExercisable
    string IExercisable.Code => this.Id;
    string IExercisable.Title => this.Name;
    bool IExercisable.CanPerform(AthleteAccount athlete) => this.CanPerform(athlete);
    string IExercisable.GetInstructions() => this.GetInstructions();
    
    // Реализация интерфейса ICloneableExercise
    IExercisable ICloneableExercise.Clone() => this.Clone();
    IExercisable ICloneableExercise.ShallowClone() => this.Clone();
}
```

#### 9. Множественное наследование

**В C# множественное наследование классов запрещено, но разрешено множественное наследование интерфейсов:**

- `StrengthExercise` и `CardioExercise` наследуются от:
  - Абстрактного класса `BaseExercise` (один базовый класс)
  - Интерфейсов `IExercisable` и `ICloneableExercise` (несколько интерфейсов)

**Пример:**
```csharp
public class StrengthExercise : BaseExercise, IExercisable, ICloneableExercise
{
    // Наследование от BaseExercise (абстрактный класс)
    // Реализация IExercisable (интерфейс)
    // Реализация ICloneableExercise (интерфейс)
}
```

#### 10. Присваивание от базового класса

**В C# нет перегрузки оператора присваивания, но можно реализовать метод:**

- Метод `AssignFrom()` в производных классах демонстрирует присваивание свойств от базового класса

**Пример:**
```csharp
public void AssignFrom(BaseExercise baseExercise)
{
    if (baseExercise == null) throw new ArgumentNullException(nameof(baseExercise));
    // Копирование доступных свойств от базового класса
    this.DifficultyLevel = baseExercise.GetDifficultyLevel();
}
```

#### 11. Запрет копирования

**Класс `NonCopyableSession` демонстрирует запрет копирования:**

- Приватный конструктор копирования предотвращает создание копий
- В C# нет конструкторов копирования по умолчанию, но можно явно запретить клонирование

**Пример:**
```csharp
public sealed class NonCopyableSession
{
    // Приватный конструктор копирования - запрещает копирование
    private NonCopyableSession(NonCopyableSession other)
    {
        throw new NotSupportedException("Copying of NonCopyableSession is not allowed");
    }
}
```

#### 12. Виртуальный Dispose (IDisposable)

**Класс `AdvancedTrainingSession` демонстрирует виртуальный `Dispose`:**

- Реализует интерфейс `IDisposable`
- Виртуальный метод `Dispose()` для переопределения в производных классах
- Защищенный виртуальный метод `Dispose(bool disposing)` для правильной очистки ресурсов
- Финализатор для очистки неуправляемых ресурсов

**Пример:**
```csharp
public class AdvancedTrainingSession : TrainingSession, IDisposable
{
    private bool _disposed = false;
    
    // Виртуальный метод Dispose
    public virtual void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    // Защищенный виртуальный метод для переопределения
    protected virtual void Dispose(bool disposing)
    {
        if (!this._disposed)
        {
            if (disposing)
            {
                // Освобождение управляемых ресурсов
                this._notes.Clear();
            }
            this._disposed = true;
        }
    }
    
    // Финализатор
    ~AdvancedTrainingSession()
    {
        this.Dispose(false);
    }
}
```

**Использование с `using` statement:**
```csharp
using (var session = new AdvancedTrainingSession("adv_001", "Session"))
{
    session.AddNote("Заметка");
} // Dispose вызывается автоматически здесь
```

## Структура программы

### Основные классы:

1. **BaseExercise** (абстрактный класс)
   - Базовый класс для всех упражнений
   - Protected поля: `Category`, `DifficultyLevel`
   - Абстрактный метод: `CanPerform()`
   - Виртуальные методы: `GetInstructions()`, `GetDescription()`

2. **StrengthExercise** (производный класс)
   - Наследуется от `BaseExercise`
   - Реализует `IExercisable`, `ICloneableExercise`
   - Protected поля: `Sets`, `Reps`, `WeightKg`
   - Переопределяет методы с вызовом `base` и без

3. **CardioExercise** (производный класс)
   - Наследуется от `BaseExercise`
   - Реализует `IExercisable`, `ICloneableExercise`
   - Protected поля: `DistanceKm`, `SpeedKmh`, `DurationMinutes`
   - Переопределяет методы без вызова `base`

4. **ExerciseWrapper** (класс для клонирования)
   - Реализует `ICloneable`
   - Методы: `ShallowClone()`, `DeepClone()`

5. **AdvancedTrainingSession** (производный класс)
   - Наследуется от `TrainingSession`
   - Реализует `IDisposable`
   - Виртуальный `Dispose()` метод

6. **NonCopyableSession** (класс с запретом копирования)
   - Приватный конструктор копирования
   - Демонстрация запрета копирования

### Интерфейсы:

1. **IExercisable**
   - Определяет контракт для упражнений
   - Свойства: `Code`, `Title`
   - Методы: `CanPerform()`, `GetInstructions()`

2. **ICloneableExercise**
   - Определяет контракт для клонирования упражнений
   - Методы: `Clone()`, `ShallowClone()`

## Демонстрации в Program.cs

Программа демонстрирует все аспекты наследования и полиморфизма:

1. **Наследование и производные классы** - создание объектов производных классов
2. **Использование protected модификатора** - доступ к protected полям и методам
3. **Переопределение методов** - с вызовом `base` и без
4. **Виртуальные функции** - полиморфизм через виртуальные методы
5. **Клонирование** - поверхностное и глубокое клонирование
6. **Вызов конструктора базового класса** - через `base()`
7. **Абстрактный класс** - использование абстрактного класса `BaseExercise`
8. **Присваивание от базового класса** - метод `AssignFrom()`
9. **Запрет копирования** - класс `NonCopyableSession`
10. **Виртуальный Dispose** - использование `IDisposable` с `using` statement

## Особенности реализации

1. **Множественное наследование в C#:**
   - C# не поддерживает множественное наследование классов
   - Но поддерживает множественное наследование интерфейсов
   - Класс может наследоваться от одного базового класса и реализовывать несколько интерфейсов

2. **Виртуальные методы:**
   - В C# методы по умолчанию не виртуальные
   - Для виртуального метода нужно ключевое слово `virtual`
   - Для переопределения нужно ключевое слово `override`
   - Без `virtual`/`override` работает статическое связывание

3. **Абстрактные классы:**
   - Нельзя создать экземпляр абстрактного класса
   - Абстрактные методы обязательны для реализации в производных классах
   - Могут содержать как абстрактные, так и виртуальные методы с реализацией

4. **Интерфейсы:**
   - Определяют контракт, который должен быть реализован
   - Класс может реализовывать несколько интерфейсов
   - Интерфейсы не содержат реализации (до C# 8.0)

5. **IDisposable:**
   - Паттерн для освобождения ресурсов
   - Используется с `using` statement для автоматической очистки
   - Виртуальный `Dispose()` позволяет переопределение в производных классах

## Выводы

Лабораторная работа №6 демонстрирует:
- Создание и использование производных классов
- Применение модификатора `protected` для инкапсуляции
- Переопределение методов с вызовом базового метода и без
- Использование виртуальных функций для полиморфизма
- Поверхностное и глубокое клонирование объектов
- Вызов конструктора базового класса из производного
- Использование абстрактных классов для определения общего интерфейса
- Реализацию интерфейсов для множественного наследования
- Виртуальный `Dispose` для правильного управления ресурсами
- Запрет копирования через приватный конструктор

Все концепции объектно-ориентированного программирования успешно применены в контексте системы управления тренировками.

