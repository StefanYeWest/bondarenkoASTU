using System;
using System.Collections.Generic;

namespace AltstuLab4.Domain
{
    /// <summary>
    /// Производный класс от TrainingSession
    /// Демонстрирует наследование и виртуальный Dispose (IDisposable)
    /// </summary>
    public class AdvancedTrainingSession : TrainingSession, IDisposable
    {
        private bool _disposed = false;
        private readonly List<string> _notes = new();
        
        // Вызов конструктора базового класса через base()
        public AdvancedTrainingSession(string sessionId, string title)
            : base(sessionId, title) // Вызов конструктора базового класса
        {
            this.CreatedAt = DateTime.UtcNow;
        }
        
        public DateTime CreatedAt { get; }
        public IReadOnlyCollection<string> Notes => _notes.AsReadOnly();
        
        public void AddNote(string note)
        {
            if (string.IsNullOrWhiteSpace(note))
                throw new ArgumentException("Note cannot be null or empty", nameof(note));
            
            if (this._disposed)
                throw new ObjectDisposedException(nameof(AdvancedTrainingSession));
            
            this._notes.Add(note);
        }
        
        // Виртуальный метод Dispose (IDisposable)
        public virtual void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }
        
        // Защищенный виртуальный метод Dispose для переопределения в производных классах
        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    // Освобождение управляемых ресурсов
                    this._notes.Clear();
                    Console.WriteLine($"    [AdvancedTrainingSession] Disposed: {this.SessionId}");
                }
                
                // Освобождение неуправляемых ресурсов (если есть)
                
                this._disposed = true;
            }
        }
        
        // Финализатор (аналог деструктора в C++)
        ~AdvancedTrainingSession()
        {
            this.Dispose(false);
        }
        
        public override string ToString()
        {
            return $"AdvancedTrainingSession: {this.SessionId} - {this.Title} [Notes: {this._notes.Count}]";
        }
    }
}

