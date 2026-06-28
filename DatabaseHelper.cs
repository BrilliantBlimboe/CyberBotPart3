using System;
using System.Collections.Generic;

namespace CyberBotPart3
{
    public class CyberTask
    {
        public int    Id       { get; set; }
        public string Title    { get; set; }
        public string Notes    { get; set; }
        public string Reminder { get; set; }
        public bool   IsDone   { get; set; }
        public string Created  { get; set; }
    }

    /// <summary>
    /// In-memory task store. No external database required — works out of the box.
    /// </summary>
    public class DatabaseHelper
    {
        private static readonly List<CyberTask> _tasks = new List<CyberTask>();
        private static int _nextId = 1;

        public static void AddTask(string title, string notes, string reminder)
        {
            _tasks.Add(new CyberTask
            {
                Id       = _nextId++,
                Title    = title,
                Notes    = notes ?? "",
                Reminder = reminder ?? "",
                IsDone   = false,
                Created  = DateTime.Now.ToString("dd/MM/yy HH:mm")
            });
        }

        public static List<CyberTask> GetAllTasks() => new List<CyberTask>(_tasks);

        public static bool CompleteTask(int id)
        {
            var t = _tasks.Find(x => x.Id == id);
            if (t == null) return false;
            t.IsDone = true;
            return true;
        }

        public static bool DeleteTask(int id) => _tasks.RemoveAll(x => x.Id == id) > 0;

        public static int PendingCount() => _tasks.FindAll(x => !x.IsDone).Count;

        public static int TotalCount() => _tasks.Count;
    }
}
