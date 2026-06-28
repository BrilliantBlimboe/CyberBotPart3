using System;
using System.Text.RegularExpressions;

namespace CyberBotPart3
{
    public enum Intent
    {
        AddTask,
        ViewTasks,
        DeleteTask,
        CompleteTask,
        StartQuiz,
        ShowLog,
        MemoryRecall,
        TellMore,
        Greeting,
        Help,
        WhoAmI,
        Thanks,
        Goodbye,
        CyberTopic
    }

    public static class NLPEngine
    {
        public static Intent DetectIntent(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return Intent.CyberTopic;
            string l = input.ToLower().Trim();

            if (Regex.IsMatch(l, @"add task|create task|new task|remind me to|remind me about|set a reminder|i need to do|add reminder|please remind|add to my list"))
                return Intent.AddTask;
            if (Regex.IsMatch(l, @"view tasks|show tasks|my tasks|list tasks|what tasks|see my tasks|pending tasks|all tasks|what do i need to do"))
                return Intent.ViewTasks;
            if (Regex.IsMatch(l, @"delete task|remove task"))
                return Intent.DeleteTask;
            if (Regex.IsMatch(l, @"complete task|mark complete|done with task|mark as done|task done"))
                return Intent.CompleteTask;
            if (Regex.IsMatch(l, @"quiz|start quiz|play quiz|test me|test my knowledge|cyber quiz|trivia"))
                return Intent.StartQuiz;
            if (Regex.IsMatch(l, @"show log|activity log|what have you done|show activity|recent actions|history|show history"))
                return Intent.ShowLog;
            if (Regex.IsMatch(l, @"what do you remember|what have you remembered|do you remember me"))
                return Intent.MemoryRecall;
            if (Regex.IsMatch(l, @"tell me more|explain more|give me another|more info|another tip|more please"))
                return Intent.TellMore;
            if (Regex.IsMatch(l, @"^(hello|hi|hey|howzit|good morning|good afternoon|sup|howdy)|how are you|how r u"))
                return Intent.Greeting;
            if (Regex.IsMatch(l, @"what can you do|your purpose|what do you know|^help$"))
                return Intent.Help;
            if (Regex.IsMatch(l, @"who are you|your name|what are you"))
                return Intent.WhoAmI;
            if (Regex.IsMatch(l, @"thank|thanks|cheers|appreciate"))
                return Intent.Thanks;
            if (Regex.IsMatch(l, @"bye|goodbye|exit|quit"))
                return Intent.Goodbye;

            return Intent.CyberTopic;
        }

        public static string ExtractTaskTitle(string input)
        {
            string l = input.ToLower();
            string[] prefixes = {
                "add task ", "create task ", "new task ", "add a task ", "remind me to ",
                "remind me about ", "set a reminder for ", "i need to do ", "i need to ",
                "i want to ", "add reminder ", "set reminder ", "please remind me to "
            };
            foreach (string prefix in prefixes)
            {
                int idx = l.IndexOf(prefix);
                if (idx >= 0)
                {
                    string title = input.Substring(idx + prefix.Length).Trim();
                    if (title.StartsWith("- ") || title.StartsWith("– "))
                        title = title.Substring(2).Trim();
                    return title;
                }
            }
            return input.Trim();
        }

        public static string ExtractReminder(string input)
        {
            string l = input.ToLower();
            if (l.Contains("tomorrow"))    return "Tomorrow";
            if (l.Contains("next week"))   return "Next week";
            if (l.Contains("next month"))  return "Next month";
            if (l.Contains("in 3 days") || l.Contains("3 days")) return "In 3 days";
            if (l.Contains("in 7 days") || l.Contains("7 days") || l.Contains("in a week")) return "In 7 days";
            if (l.Contains("today"))       return "Today";
            return "";
        }
    }
}
