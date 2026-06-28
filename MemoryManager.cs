using System;
using System.Collections.Generic;

namespace CyberBotPart3
{
    public class MemoryManager
    {
        public string UserName { get; set; } = "";
        private Dictionary<string, int> _topicCounts = new Dictionary<string, int>();
        private string _lastTopic = "";
        private string _favouriteTopic = "";
        private int _favouriteCount = 0;

        public string LastTopic
        {
            get => _lastTopic;
            set => _lastTopic = value;
        }

        public void TrackTopic(string topic)
        {
            if (string.IsNullOrWhiteSpace(topic)) return;
            if (!_topicCounts.ContainsKey(topic)) _topicCounts[topic] = 0;
            _topicCounts[topic]++;
            if (_topicCounts[topic] > _favouriteCount)
            {
                _favouriteTopic = topic;
                _favouriteCount = _topicCounts[topic];
            }
            _lastTopic = topic;
        }

        public string GetMemoryNote(string topic)
        {
            if (topic == _favouriteTopic && _favouriteCount >= 2)
                return $"\n\n[I remember you're very interested in {topic} — keep learning about it!]";
            return "";
        }

        public string GetMemorySummary()
        {
            string summary = $"Here's what I remember about you:\n• Name: {UserName}";
            if (!string.IsNullOrEmpty(_favouriteTopic))
            {
                summary += $"\n• Most discussed topic: {_favouriteTopic} (mentioned {_favouriteCount} time(s))";
                summary += $"\n• It looks like {_favouriteTopic} is very important to you — great!";
            }
            else
            {
                summary += "\n• No topics discussed yet — feel free to ask me anything!";
            }
            return summary;
        }

        public bool HasLastTopic() => !string.IsNullOrEmpty(_lastTopic);
    }
}
