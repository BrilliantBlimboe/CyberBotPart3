using System;
using System.Collections.Generic;

namespace CyberBotPart3
{
    public class ActivityLogger
    {
        private readonly List<string> _log = new List<string>();
        private const int MaxEntries = 20;

        public void Log(string action)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}]  {action}";
            _log.Insert(0, entry);
            if (_log.Count > MaxEntries)
                _log.RemoveAt(_log.Count - 1);
        }

        public List<string> GetLog() => new List<string>(_log);

        public void Clear() => _log.Clear();

        public int Count => _log.Count;
    }
}
