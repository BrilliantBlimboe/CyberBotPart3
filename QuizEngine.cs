using System;
using System.Collections.Generic;

namespace CyberBotPart3
{
    public class QuizQuestion
    {
        public string Text       { get; set; }
        public bool   IsTrueFalse { get; set; }
        public string[] Options  { get; set; }   // null for true/false
        public string CorrectAnswer { get; set; } // "A","B","C","D" or "True","False"
        public string Explanation   { get; set; }
    }

    public class QuizEngine
    {
        private List<QuizQuestion> _questions;
        private int   _index   = 0;
        private int   _score   = 0;
        private bool  _active  = false;
        private bool  _answered = false;

        public bool   IsActive   => _active;
        public bool   IsAnswered => _answered;
        public int    Score      => _score;
        public int    Total      => _questions?.Count ?? 0;
        public int    Index      => _index;

        private static readonly List<QuizQuestion> AllQuestions = new List<QuizQuestion>
        {
            new QuizQuestion {
                Text = "What should you do if you receive an email asking for your password?",
                Options = new[] { "A) Reply with your password", "B) Delete the email", "C) Report the email as phishing", "D) Ignore it" },
                CorrectAnswer = "C",
                Explanation = "Reporting phishing emails helps prevent scams and protects others. Deleting alone doesn't stop the attacker."
            },
            new QuizQuestion {
                Text = "What makes a password strong?",
                Options = new[] { "A) Using your name and birthday", "B) A single word like 'sunshine'", "C) A mix of uppercase, lowercase, numbers and symbols", "D) The same password for all accounts" },
                CorrectAnswer = "C",
                Explanation = "Strong passwords use mixed characters and should be at least 12 characters long. The longer and more complex, the better!"
            },
            new QuizQuestion {
                Text = "What does 'https' in a website URL mean?",
                Options = new[] { "A) The website is popular", "B) The connection is encrypted and secure", "C) The website is free to use", "D) The website is government approved" },
                CorrectAnswer = "B",
                Explanation = "HTTPS means the connection between you and the website is encrypted using SSL/TLS, protecting your data in transit."
            },
            new QuizQuestion {
                Text = "Which of these is an example of social engineering?",
                Options = new[] { "A) Installing antivirus software", "B) A hacker guessing your password", "C) Someone calling pretending to be from your bank", "D) Updating your operating system" },
                CorrectAnswer = "C",
                Explanation = "Social engineering tricks people into giving up information rather than hacking systems directly. Always verify identities!"
            },
            new QuizQuestion {
                Text = "What is two-factor authentication (2FA)?",
                Options = new[] { "A) Using two different passwords", "B) A second verification step after your password", "C) Having two email accounts", "D) Logging in twice" },
                CorrectAnswer = "B",
                Explanation = "2FA adds a second step like a phone code, making it much harder for hackers to access your account even with your password."
            },
            new QuizQuestion {
                Text = "What is ransomware?",
                Options = new[] { "A) Software that speeds up your PC", "B) A type of antivirus program", "C) Malware that locks your files and demands payment", "D) A firewall program" },
                CorrectAnswer = "C",
                Explanation = "Ransomware encrypts your files and demands payment to unlock them. Always back up your data regularly to protect yourself!"
            },
            new QuizQuestion {
                Text = "What should you do before clicking a link in an email?",
                Options = new[] { "A) Click it immediately", "B) Hover over it to check the actual URL", "C) Forward it to your friends", "D) Reply to the email" },
                CorrectAnswer = "B",
                Explanation = "Hovering over a link shows the real destination URL, helping you spot fake or malicious links before you click."
            },
            new QuizQuestion {
                Text = "You should use the same password for all accounts to make it easier to remember.",
                IsTrueFalse = true,
                CorrectAnswer = "False",
                Explanation = "FALSE! Reusing passwords is very dangerous. If one account is hacked, all your accounts are at risk. Use a password manager!"
            },
            new QuizQuestion {
                Text = "Public WiFi networks are safe to use for online banking.",
                IsTrueFalse = true,
                CorrectAnswer = "False",
                Explanation = "FALSE! Public WiFi is not secure. Hackers can intercept your data. Use a VPN or your mobile data hotspot for banking."
            },
            new QuizQuestion {
                Text = "Antivirus software can protect you from all cyber threats.",
                IsTrueFalse = true,
                CorrectAnswer = "False",
                Explanation = "FALSE! Antivirus helps but can't catch everything. You still need to be vigilant about phishing and social engineering attacks."
            },
            new QuizQuestion {
                Text = "It is safe to share your OTP with someone who calls claiming to be from your bank.",
                IsTrueFalse = true,
                CorrectAnswer = "False",
                Explanation = "FALSE! Banks will NEVER ask for your OTP over the phone. This is a very common scam in South Africa — always hang up!"
            },
            new QuizQuestion {
                Text = "Regularly updating your software helps protect you from cyber attacks.",
                IsTrueFalse = true,
                CorrectAnswer = "True",
                Explanation = "TRUE! Software updates often include critical security patches that fix vulnerabilities hackers would otherwise exploit."
            }
        };

        public void Start()
        {
            _questions = new List<QuizQuestion>(AllQuestions);
            // Shuffle
            var rng = new Random();
            for (int i = _questions.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var tmp = _questions[i]; _questions[i] = _questions[j]; _questions[j] = tmp;
            }
            _index   = 0;
            _score   = 0;
            _active  = true;
            _answered = false;
        }

        public QuizQuestion CurrentQuestion => (_active && _index < _questions.Count) ? _questions[_index] : null;

        public bool CheckAnswer(string answer, out bool correct)
        {
            if (!_active || _answered) { correct = false; return false; }
            correct = string.Equals(answer, CurrentQuestion.CorrectAnswer, StringComparison.OrdinalIgnoreCase);
            if (correct) _score++;
            _answered = true;
            return true;
        }

        public bool MoveNext()
        {
            _index++;
            _answered = false;
            if (_index >= _questions.Count) { _active = false; return false; }
            return true;
        }

        public bool IsFinished => !_active && _index >= (_questions?.Count ?? 0);

        public string GetResultMessage()
        {
            int pct = (int)Math.Round((double)_score / Total * 100);
            string grade = pct >= 80 ? "Excellent! You're a cybersecurity pro! 🏆"
                         : pct >= 60 ? "Good effort! Keep learning to stay safe! 👍"
                         : "Keep learning! Knowledge is your best defence online. 📚";
            return $"Quiz Complete!\n\nScore: {_score} / {Total}  ({pct}%)\n\n{grade}";
        }
    }
}
