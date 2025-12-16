using AltstuLab4.Domain;
using System;
using System.IO;

namespace AltstuLab4
{
    internal class Program
    {
        private static void Main()
        {
            Console.WriteLine("=== Демонстрация работы C# версии лабораторной 5 ===\n");

            Console.WriteLine("1. Статическая инициализация объектов:");
            DemonstrateStaticInitialization();
            Console.WriteLine();

            Console.WriteLine("2. Динамическая инициализация объектов:");
            DemonstrateDynamicInitialization();
            Console.WriteLine();

            Console.WriteLine("3. Работа по ссылкам:");
            DemonstrateReferences();
            Console.WriteLine();

            Console.WriteLine("4. Динамический массив объектов класса:");
            DemonstrateDynamicArrayOfObjects();
            Console.WriteLine();

            Console.WriteLine("5. Массив динамических объектов класса:");
            DemonstrateArrayOfDynamicObjects();
            Console.WriteLine();

            Console.WriteLine("6. Использование оператора this:");
            DemonstrateThisOperator();
            Console.WriteLine();

            Console.WriteLine("7. Статические поля и методы:");
            DemonstrateStaticMembers();
            Console.WriteLine();

            Console.WriteLine("8. Свойства с валидацией (get/set):");
            DemonstrateProperties();
            Console.WriteLine();

            Console.WriteLine("9. Обработка исключений (try-catch-throw):");
            DemonstrateExceptionHandling();
            Console.WriteLine();

            Console.WriteLine("10. Использование using statement (IDisposable):");
            DemonstrateUsingStatement();
            Console.WriteLine();
            
            Console.WriteLine("=== Демонстрация работы C# версии лабораторной 6 ===\n");
            
            Console.WriteLine("1. Наследование и производные классы:");
            DemonstrateInheritance();
            Console.WriteLine();
            
            Console.WriteLine("2. Использование protected модификатора:");
            DemonstrateProtectedMembers();
            Console.WriteLine();
            
            Console.WriteLine("3. Переопределение методов (с base и без):");
            DemonstrateMethodOverriding();
            Console.WriteLine();
            
            Console.WriteLine("4. Виртуальные функции:");
            DemonstrateVirtualFunctions();
            Console.WriteLine();
            
            Console.WriteLine("5. Клонирование (поверхностное и глубокое):");
            DemonstrateCloning();
            Console.WriteLine();
            
            Console.WriteLine("6. Вызов конструктора базового класса:");
            DemonstrateBaseConstructor();
            Console.WriteLine();
            
            Console.WriteLine("7. Абстрактный класс:");
            DemonstrateAbstractClass();
            Console.WriteLine();
            
            Console.WriteLine("8. Присваивание от базового класса:");
            DemonstrateDerivedAssignment();
            Console.WriteLine();
            
            Console.WriteLine("9. Запрет копирования:");
            DemonstrateNonCopyable();
            Console.WriteLine();
            
            Console.WriteLine("10. Виртуальный Dispose (IDisposable):");
            DemonstrateVirtualDispose();
            Console.WriteLine();
        }

        private static void DemonstrateStaticInitialization()
        {
            var athlete = new AthleteAccount("acc001", "Иван Иванов", GoalCode.Bulk)
            {
                ExperienceBand = 1
            };
            athlete.AddGear("barbell");
            athlete.AddGear("dumbbells");

            Console.WriteLine($"  Создан спортсмен: {athlete.DisplayName} с целью {(int)athlete.PrimaryGoal}");

            var metrics = new BodyMetrics("acc001", 75.5, 180);
            metrics.RestingHeartRate = 65;
            metrics.RecalculateDerived();

            Console.WriteLine($"  Метрики: вес {metrics.WeightKg} кг, рост {metrics.StatureCm} см, BMI {metrics.Bmi:F2}");

            var movement = new Movement("squat_001", "Приседания", "strength")
            {
                DifficultyBand = 1
            };
            movement.AddTarget("quads");
            movement.AddTarget("glutes");
            movement.AddGearNeed("barbell");

            Console.WriteLine($"  Движение: {movement.Title} (код: {movement.Code})");
        }

        private static void DemonstrateDynamicInitialization()
        {
            var athlete = new AthleteAccount("acc002", "Петр Петров", GoalCode.Cut)
            {
                ExperienceBand = 2
            };
            athlete.AddGear("kettlebell");
            athlete.AddGear("resistance_bands");

            Console.WriteLine($"  Создан спортсмен (динамически): {athlete.DisplayName}");
            athlete.UpdateGoal(GoalCode.Shape);
            Console.WriteLine($"  Новая цель: {(int)athlete.PrimaryGoal}");

            var session = new TrainingSession("sess_001", "FullBody A");
            session.PlannedAt = DateTime.Parse("2025-11-05 10:00");
            session.Start();

            Console.WriteLine($"  Сессия создана: {session.Title}");

            var telemetry = new SessionTelemetry
            {
                Duration = 45,
                Calories = 350
            };
            session.Finalize(telemetry);

            Console.WriteLine("  Сессия завершена");
        }

        private static void DemonstrateReferences()
        {
            var athlete = new AthleteAccount("acc003", "Анна Смирнова", GoalCode.Health);
            var athleteRef = athlete;

            athleteRef.AddGear("yoga_mat");
            athleteRef.ExperienceBand = 0;

            Console.WriteLine($"  Работа по ссылке: {athleteRef.DisplayName} имеет инвентарь: {string.Join(", ", athleteRef.AllowedGear)}");

            var metrics = new BodyMetrics("acc003", 60.0, 165)
            {
                SleepHours = 7.5
            };
            metrics.RecalculateDerived();

            Console.WriteLine($"  Работа по ссылке: BMI = {metrics.Bmi:F2}, BMR = {metrics.BmrKcal} ккал");
            Console.WriteLine($"  TDEE (коэффициент 1.5): {metrics.Tdee(1.5)} ккал");

            var newerMetrics = new BodyMetrics("acc003", 61.0, 165);
            var merged = metrics.MergeWith(newerMetrics);
            Console.WriteLine($"  Объединенные метрики: вес {merged.WeightKg} кг");
        }

        private static void DemonstrateDynamicArrayOfObjects()
        {
            var movements = new[]
            {
                new Movement("push_001", "Отжимания", "strength")
                {
                    DifficultyBand = 0
                },
                new Movement("pull_001", "Подтягивания", "strength")
                {
                    DifficultyBand = 1
                },
                new Movement("run_001", "Бег", "cardio")
                {
                    DifficultyBand = 0
                }
            };

            movements[0].AddTarget("chest");
            movements[0].AddTarget("triceps");

            movements[1].AddTarget("lats");
            movements[1].AddTarget("biceps");
            movements[1].AddGearNeed("pullup_bar");

            movements[2].AddTarget("legs");

            Console.WriteLine("  Динамический массив движений:");
            for (var i = 0; i < movements.Length; i++)
            {
                Console.WriteLine($"    [{i}] {movements[i].Title} (сложность: {movements[i].DifficultyBand})");
            }
        }

        private static void DemonstrateArrayOfDynamicObjects()
        {
            var metricsArray = new BodyMetrics[3];

            metricsArray[0] = new BodyMetrics("acc004", 70.0, 175) { RestingHeartRate = 70 };
            metricsArray[1] = new BodyMetrics("acc005", 80.0, 185) { RestingHeartRate = 65, SleepHours = 8.0 };
            metricsArray[2] = new BodyMetrics("acc006", 65.0, 170) { RestingHeartRate = 72 };

            foreach (var metrics in metricsArray)
            {
                metrics.RecalculateDerived();
            }

            Console.WriteLine("  Массив динамических объектов BodyMetrics:");
            for (var i = 0; i < metricsArray.Length; i++)
            {
                var metrics = metricsArray[i];
                Console.WriteLine($"    [{i}] ID: {metrics.AthleteId}, вес: {metrics.WeightKg} кг, BMI: {metrics.Bmi:F2}, BMR: {metrics.BmrKcal} ккал");
            }

            var library = new MovementLibrary(1);
            library.AddMovement(new Movement("deadlift_001", "Становая тяга", "strength"));
            library.AddMovement(new Movement("bench_001", "Жим лежа", "strength"));
            library.AddMovement(new Movement("row_001", "Тяга в наклоне", "strength"));

            Console.WriteLine($"  Библиотека движений создана, версия: {library.Rev}");
            var found = library.Find("жим");
            Console.WriteLine($"  Найдено движений по запросу 'жим': {found.Count}");
        }

        private static void DemonstrateThisOperator()
        {
            // Демонстрация использования this в конструкторах и методах
            var athlete = new AthleteAccount("acc007", "Тестовый спортсмен", GoalCode.Bulk);
            
            Console.WriteLine($"  Создан аккаунт через конструктор с this: {athlete.DisplayName}");
            Console.WriteLine($"  AccountId (установлен через this): {athlete.AccountId}");
            
            // this используется внутри методов класса для явного доступа к полям
            athlete.AddGear("barbell");
            athlete.AddGear("dumbbells");
            
            Console.WriteLine($"  Инвентарь добавлен через метод с использованием this: {string.Join(", ", athlete.AllowedGear)}");
            
            // Демонстрация this в BodyMetrics
            var metrics = new BodyMetrics("acc007", 75.0, 180);
            Console.WriteLine($"  Метрики созданы, BMI рассчитан с использованием this: {metrics.Bmi:F2}");
        }

        private static void DemonstrateStaticMembers()
        {
            // Демонстрация статического поля и метода
            Console.WriteLine($"  Количество созданных аккаунтов (до создания): {AthleteAccount.GetAccountCount()}");
            
            var athlete1 = new AthleteAccount("acc008", "Первый спортсмен", GoalCode.Bulk);
            Console.WriteLine($"  После создания первого: {AthleteAccount.GetAccountCount()}");
            
            var athlete2 = new AthleteAccount("acc009", "Второй спортсмен", GoalCode.Cut);
            Console.WriteLine($"  После создания второго: {AthleteAccount.GetAccountCount()}");
            
            // Статический метод можно вызвать без создания экземпляра
            Console.WriteLine($"  Текущее количество аккаунтов (статический метод): {AthleteAccount.GetAccountCount()}");
            
            // Освобождение объектов (счетчик уменьшится в финализаторах)
            athlete1 = null;
            athlete2 = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private static void DemonstrateProperties()
        {
            // Демонстрация свойств с get/set и валидацией
            var athlete = new AthleteAccount("acc010", "Тест свойств", GoalCode.Health);
            
            // Установка свойства с валидацией
            try
            {
                athlete.ExperienceBand = 1; // Валидное значение
                Console.WriteLine($"  ExperienceBand установлен: {athlete.ExperienceBand}");
                
                // Попытка установить невалидное значение
                athlete.ExperienceBand = 5; // Должно выбросить исключение
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"  Валидация свойства сработала: {ex.Message}");
            }
            
            // Демонстрация свойств с автоматической валидацией в BodyMetrics
            var metrics = new BodyMetrics("acc010", 70.0, 175);
            Console.WriteLine($"  Исходный вес: {metrics.WeightKg} кг");
            
            // Изменение свойства вызывает автоматический пересчет
            metrics.WeightKg = 72.0;
            Console.WriteLine($"  Новый вес: {metrics.WeightKg} кг, BMI пересчитан: {metrics.Bmi:F2}");
            
            // Попытка установить невалидное значение
            try
            {
                metrics.WeightKg = -10.0; // Должно выбросить исключение
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"  Валидация свойства WeightKg: {ex.Message}");
            }
        }

        private static void DemonstrateExceptionHandling()
        {
            // Демонстрация try-catch-throw
            Console.WriteLine("  Демонстрация обработки исключений:");
            
            // 1. Try-catch для перехвата исключений
            try
            {
                string? nullId = null;
                var athlete = new AthleteAccount(nullId!, "Тест", GoalCode.Bulk); // Должно выбросить ArgumentNullException
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"    Перехвачено ArgumentNullException: {ex.ParamName}");
            }
            
            // 2. Try-catch для валидации данных
            try
            {
                var metrics = new BodyMetrics("acc011", -10.0, 180); // Невалидный вес
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"    Перехвачено ArgumentOutOfRangeException: {ex.Message}");
            }
            
            // 3. Try-catch-finally
            AthleteAccount? athlete2 = null;
            try
            {
                athlete2 = new AthleteAccount("acc012", "Тест finally", GoalCode.Bulk);
                athlete2.ExperienceBand = 10; // Вызовет исключение
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"    В блоке catch: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("    Блок finally выполнен (очистка ресурсов)");
            }
            
            // 4. Демонстрация throw для создания собственных исключений
            try
            {
                var library = new MovementLibrary(1);
                Movement? nullMovement = null;
                library.AddMovement(nullMovement!); // Должно выбросить ArgumentNullException
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"    Исключение выброшено в AddMovement: {ex.ParamName}");
            }
            
            // 5. Вложенные try-catch
            try
            {
                try
                {
                    var metrics2 = new BodyMetrics("acc013", 0, 0); // Двойная ошибка
                }
                catch (ArgumentOutOfRangeException ex) when (ex.ParamName == "weightKg")
                {
                    Console.WriteLine($"    Внутренний catch (weightKg): {ex.Message}");
                    throw; // Повторное выбрасывание исключения
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"    Внешний catch: {ex.ParamName}");
            }
        }

        private static void DemonstrateUsingStatement()
        {
            // Демонстрация using statement для автоматического вызова Dispose
            Console.WriteLine("  Демонстрация using statement:");
            
            // 1. Базовое использование using
            var tempFile = Path.GetTempFileName();
            try
            {
                using (var logger = new MetricsLogger(tempFile))
                {
                    var metrics = new BodyMetrics("acc014", 75.0, 180);
                    logger.LogMetrics(metrics);
                    logger.LogMessage("Тестовое сообщение");
                    Console.WriteLine("    Данные записаны в лог (внутри using)");
                } // Dispose вызывается автоматически здесь
                
                Console.WriteLine("    Using блок завершен, ресурсы освобождены");
                
                // Проверка, что файл создан
                if (File.Exists(tempFile))
                {
                    var content = File.ReadAllText(tempFile);
                    Console.WriteLine($"    Содержимое лога ({content.Length} символов) прочитано");
                }
            }
            finally
            {
                // Очистка временного файла
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
            
            // 2. Using с несколькими ресурсами (C# 8.0+)
            var tempFile2 = Path.GetTempFileName();
            {
                using var logger1 = new MetricsLogger(tempFile2);
                var metrics1 = new BodyMetrics("acc015", 80.0, 185);
                logger1.LogMetrics(metrics1);
                Console.WriteLine("    Using declaration (автоматический Dispose в конце области видимости)");
            } // Dispose вызывается здесь
            
            // 3. Демонстрация, что Dispose действительно вызывается
            var tempFile3 = Path.GetTempFileName();
            try
            {
                using (var logger = new MetricsLogger(tempFile3))
                {
                    logger.LogMessage("Тест 1");
                    logger.LogMessage("Тест 2");
                }
                
                // Попытка использовать после Dispose должна выбросить исключение
                var logger2 = new MetricsLogger(tempFile3);
                logger2.Dispose();
                
                try
                {
                    logger2.LogMessage("Это должно вызвать исключение");
                }
                catch (ObjectDisposedException)
                {
                    Console.WriteLine("    ObjectDisposedException перехвачен - ресурс действительно освобожден");
                }
            }
            finally
            {
                if (File.Exists(tempFile2)) File.Delete(tempFile2);
                if (File.Exists(tempFile3)) File.Delete(tempFile3);
            }
        }
        
        // ========== Демонстрации для Lab 6 ==========
        
        private static void DemonstrateInheritance()
        {
            // Создание объектов производных классов
            var strength = new StrengthExercise("str001", "Приседания", 3, 10, 80.0);
            var cardio = new CardioExercise("card001", "Бег", 5.0, 10.0);
            
            Console.WriteLine($"  StrengthExercise: {strength.GetDescription()}");
            Console.WriteLine($"  CardioExercise: {cardio.GetDescription()}");
            
            // Демонстрация полиморфизма - работа с базовым классом
            BaseExercise[] exercises = { strength, cardio };
            Console.WriteLine("  Полиморфизм через массив базового класса:");
            foreach (var exercise in exercises)
            {
                Console.WriteLine($"    {exercise.GetDescription()}");
            }
        }
        
        private static void DemonstrateProtectedMembers()
        {
            var strength = new StrengthExercise("str002", "Жим лежа", 4, 8, 100.0);
            
            // Доступ к protected полям через публичные методы
            Console.WriteLine($"  Упражнение: {strength.Name}");
            Console.WriteLine($"  Категория (через protected): {strength.GetCategory()}");
            Console.WriteLine($"  Уровень сложности (через protected): {strength.GetDifficultyLevel()}");
            
            // Демонстрация доступа к protected через метод производного класса
            strength.UpdateCategory("powerlifting");
            Console.WriteLine($"  Категория обновлена через protected метод: {strength.GetCategory()}");
        }
        
        private static void DemonstrateMethodOverriding()
        {
            var strength = new StrengthExercise("str003", "Становая тяга", 5, 5, 120.0);
            var cardio = new CardioExercise("card002", "Велосипед", 20.0, 25.0);
            
            Console.WriteLine("  Переопределение С вызовом base:");
            Console.WriteLine($"    StrengthExercise.GetInstructions(): {strength.GetInstructions()}");
            
            Console.WriteLine("  Переопределение БЕЗ вызова base:");
            Console.WriteLine($"    CardioExercise.GetInstructions(): {cardio.GetInstructions()}");
            Console.WriteLine($"    CardioExercise.GetDescription(): {cardio.GetDescription()}");
            
            // Демонстрация нового метода без переопределения
            Console.WriteLine($"    StrengthExercise.GetWorkoutDetails(): {strength.GetWorkoutDetails()}");
        }
        
        private static void DemonstrateVirtualFunctions()
        {
            var athlete = new AthleteAccount("acc_virt", "Тестовый спортсмен", GoalCode.Bulk);
            athlete.AddGear("barbell");
            
            BaseExercise strength = new StrengthExercise("str004", "Жим стоя", 3, 12, 40.0);
            BaseExercise cardio = new CardioExercise("card003", "Плавание", 1.0, 2.0);
            
            Console.WriteLine("  Вызов виртуальной функции через невиртуальную функцию базового класса:");
            Console.WriteLine($"    Strength: {strength.PerformCheck(athlete)}");
            Console.WriteLine($"    Cardio: {cardio.PerformCheck(athlete)}");
            
            Console.WriteLine("  Вызов виртуальной функции напрямую:");
            Console.WriteLine($"    Strength.CanPerform(): {strength.CanPerform(athlete)}");
            Console.WriteLine($"    Cardio.CanPerform(): {cardio.CanPerform(athlete)}");
            
            Console.WriteLine("  Демонстрация полиморфизма через указатели базового класса:");
            BaseExercise[] exercises = { strength, cardio };
            foreach (var exercise in exercises)
            {
                // Виртуальная функция вызывается правильно благодаря полиморфизму
                Console.WriteLine($"    {exercise.GetDescription()}");
            }
            
            // Демонстрация, что произойдет, если метод не виртуальный
            Console.WriteLine("  Если метод не виртуальный - вызывается версия базового класса");
            Console.WriteLine($"    (в C# все методы по умолчанию не виртуальные, нужен virtual/override)");
        }
        
        private static void DemonstrateCloning()
        {
            var strength = new StrengthExercise("str005", "Подтягивания", 4, 10, 0.0);
            var wrapper = new ExerciseWrapper(strength);
            wrapper.Tags.Add("upper body");
            wrapper.Tags.Add("pull");
            wrapper.Metadata["difficulty"] = "intermediate";
            
            Console.WriteLine("  Оригинальный объект:");
            Console.WriteLine($"    {wrapper}");
            Console.WriteLine($"    Tags count: {wrapper.Tags.Count}");
            
            // Поверхностное клонирование
            var shallowClone = wrapper.ShallowClone();
            shallowClone.Tags.Add("modified");
            
            Console.WriteLine("  После поверхностного клонирования:");
            Console.WriteLine($"    Оригинал Tags count: {wrapper.Tags.Count} (изменился!)");
            Console.WriteLine($"    Клон Tags count: {shallowClone.Tags.Count}");
            Console.WriteLine("    Поверхностное клонирование копирует ссылки на коллекции");
            
            // Глубокое клонирование
            var deepClone = wrapper.DeepClone();
            deepClone.Tags.Add("deep modified");
            
            Console.WriteLine("  После глубокого клонирования:");
            Console.WriteLine($"    Оригинал Tags count: {wrapper.Tags.Count} (не изменился)");
            Console.WriteLine($"    Глубокий клон Tags count: {deepClone.Tags.Count}");
            Console.WriteLine("    Глубокое клонирование создает новые коллекции");
        }
        
        private static void DemonstrateBaseConstructor()
        {
            // Демонстрация вызова конструктора базового класса через base()
            var strength = new StrengthExercise("str006", "Отжимания", 3, 15, 0.0);
            var cardio = new CardioExercise("card004", "Спринт", 0.1, 30.0);
            
            Console.WriteLine("  StrengthExercise создан с вызовом base(id, name, 'strength'):");
            Console.WriteLine($"    {strength.GetDescription()}");
            
            Console.WriteLine("  CardioExercise создан с вызовом base(id, name, 'cardio'):");
            Console.WriteLine($"    {cardio.GetDescription()}");
            
            // Демонстрация через AdvancedTrainingSession
            var advancedSession = new AdvancedTrainingSession("adv001", "Advanced Session");
            Console.WriteLine($"  AdvancedTrainingSession создан с вызовом base(sessionId, title):");
            Console.WriteLine($"    SessionId: {advancedSession.SessionId}, Title: {advancedSession.Title}");
        }
        
        private static void DemonstrateAbstractClass()
        {
            // Нельзя создать экземпляр абстрактного класса
            // BaseExercise exercise = new BaseExercise("id", "name", "cat"); // Ошибка компиляции
            
            Console.WriteLine("  Абстрактный класс BaseExercise нельзя инстанцировать напрямую");
            Console.WriteLine("  Можно создать только производные классы:");
            
            BaseExercise strength = new StrengthExercise("str007", "Тяга", 3, 8, 60.0);
            BaseExercise cardio = new CardioExercise("card005", "Ходьба", 5.0, 6.0);
            
            Console.WriteLine($"    {strength.GetDescription()}");
            Console.WriteLine($"    {cardio.GetDescription()}");
            
            // Демонстрация абстрактного метода
            var athlete = new AthleteAccount("acc_abs", "Тест", GoalCode.Health);
            athlete.AddGear("barbell");
            
            Console.WriteLine("  Абстрактный метод CanPerform реализован в производных классах:");
            Console.WriteLine($"    Strength.CanPerform(): {strength.CanPerform(athlete)}");
            Console.WriteLine($"    Cardio.CanPerform(): {cardio.CanPerform(athlete)}");
        }
        
        private static void DemonstrateDerivedAssignment()
        {
            // В C# нет перегрузки оператора присваивания, но можно сделать метод
            var baseExercise = new StrengthExercise("str008", "Базовое упражнение", 3, 10, 50.0);
            baseExercise.SetDifficultyLevel(5);
            
            var derivedExercise = new StrengthExercise("str009", "Производное упражнение", 4, 12, 70.0);
            
            Console.WriteLine("  До присваивания:");
            Console.WriteLine($"    Base difficulty: {baseExercise.GetDifficultyLevel()}");
            Console.WriteLine($"    Derived difficulty: {derivedExercise.GetDifficultyLevel()}");
            
            // Присваивание через метод
            derivedExercise.AssignFrom(baseExercise);
            
            Console.WriteLine("  После AssignFrom (копирование difficulty от базового класса):");
            Console.WriteLine($"    Derived difficulty: {derivedExercise.GetDifficultyLevel()}");
        }
        
        private static void DemonstrateNonCopyable()
        {
            NonCopyableSession.DemonstrateNonCopyable();
            
            var session = new NonCopyableSession("nc002", "Test Session");
            Console.WriteLine($"    Создан новый экземпляр: {session}");
            Console.WriteLine("    Копирование запрещено через private конструктор копирования");
        }
        
        private static void DemonstrateVirtualDispose()
        {
            Console.WriteLine("  Демонстрация виртуального Dispose (IDisposable):");
            
            // Использование using для автоматического вызова Dispose
            using (var advancedSession = new AdvancedTrainingSession("adv002", "Disposable Session"))
            {
                advancedSession.AddNote("Первая заметка");
                advancedSession.AddNote("Вторая заметка");
                Console.WriteLine($"    Сессия создана: {advancedSession.SessionId}");
                Console.WriteLine($"    Заметок добавлено: {advancedSession.Notes.Count}");
            } // Dispose вызывается автоматически здесь
            
            Console.WriteLine("    Dispose вызван автоматически через using statement");
            
            // Демонстрация явного вызова Dispose
            var session2 = new AdvancedTrainingSession("adv003", "Manual Dispose");
            session2.AddNote("Заметка");
            session2.Dispose();
            
            // Попытка использовать после Dispose должна выбросить исключение
            try
            {
                session2.AddNote("Это должно вызвать исключение");
            }
            catch (ObjectDisposedException)
            {
                Console.WriteLine("    ObjectDisposedException перехвачен - Dispose работает корректно");
            }
        }
    }
}



