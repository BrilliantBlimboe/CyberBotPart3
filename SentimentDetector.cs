using System;
using System.Collections.Generic;

namespace CyberBotPart3
{
    public static class SentimentDetector
    {
        private static readonly Dictionary<string, string[]> Keywords = new Dictionary<string, string[]>
        {
            ["worried"]    = new[] { "worried","scared","afraid","nervous","anxious","concerned","panic","terrified","fear","frightened","unsafe","stressed","at risk","vulnerable","freaking out" },
            ["frustrated"] = new[] { "frustrated","annoyed","angry","useless","hate","stupid","ridiculous","fed up","irritated","sick of","not working","broken","worst","terrible","awful" },
            ["curious"]    = new[] { "curious","wondering","interested","want to know","how does","tell me","explain","teach me","show me","how do i","i want to learn","i'd like to know" },
            ["confused"]   = new[] { "confused","don't understand","not sure","lost","what do you mean","unclear","complicated","difficult","hard to understand","don't get it","huh","makes no sense" }
        };

        public static string Detect(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            string lower = input.ToLower();
            foreach (var pair in Keywords)
                foreach (string kw in pair.Value)
                    if (lower.Contains(kw)) return pair.Key;
            return null;
        }

        public static string GetEmpathyMessage(string sentiment)
        {
            switch (sentiment)
            {
                case "worried":
                    return "It's completely understandable to feel that way. Cyber threats can be scary, but knowing about them is the first step to staying safe. Let me help!";
                case "frustrated":
                    return "I hear you — cybersecurity can feel overwhelming at times. Let's take it one step at a time. I'm here to help!";
                case "curious":
                    return "Great that you're curious about this! Learning about cybersecurity is one of the best things you can do to protect yourself online.";
                case "confused":
                    return "No worries at all! Cybersecurity can be confusing at first. Let me break it down in a simple, easy-to-understand way for you.";
                default:
                    return null;
            }
        }
    }
}
