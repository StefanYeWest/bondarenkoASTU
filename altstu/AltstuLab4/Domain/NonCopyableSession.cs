using System;

namespace AltstuLab4.Domain
{
    /// <summary>
    /// Класс с запретом копирования
    /// В C# нет конструкторов копирования по умолчанию, но можно запретить клонирование
    /// </summary>
    public sealed class NonCopyableSession
    {
        private static int _instanceCount = 0;
        private readonly int _instanceId;
        
        public string SessionId { get; }
        public string Title { get; }
        
        // Публичный конструктор
        public NonCopyableSession(string sessionId, string title)
        {
            this.SessionId = sessionId ?? throw new ArgumentNullException(nameof(sessionId));
            this.Title = title ?? throw new ArgumentNullException(nameof(title));
            this._instanceId = ++_instanceCount;
        }
        
        // Приватный конструктор копирования - запрещает копирование
        private NonCopyableSession(NonCopyableSession other)
        {
            throw new NotSupportedException("Copying of NonCopyableSession is not allowed");
        }
        
        // Метод для демонстрации, что копирование запрещено
        public static void DemonstrateNonCopyable()
        {
            var session = new NonCopyableSession("nc001", "Non-copyable session");
            Console.WriteLine($"    Создан экземпляр: {session.SessionId} (ID: {session._instanceId})");
            
            // Попытка клонирования через рефлексию будет заблокирована
            // В C# нет прямого способа вызвать private конструктор извне
            Console.WriteLine("    Копирование запрещено через private конструктор");
        }
        
        public override string ToString()
        {
            return $"NonCopyableSession: {this.SessionId} - {this.Title}";
        }
    }
}

