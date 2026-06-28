# CyberBot v3.0 — Cybersecurity Awareness Chatbot (POE Part 3)

## Overview
CyberBot is a Windows Forms desktop application built in C# (.NET Framework 4.8) using Visual Studio 2022.
It is a cybersecurity awareness chatbot designed to help South Africans stay safe online.

This is Part 3 of the POE (Portfolio of Evidence), combining all features from Part 1 and Part 2,
and adding a Task Manager, Quiz Engine, NLP Intent Detection, and Activity Logger.

---

## How to Open and Run

1. Extract the zip folder
2. Open `CyberBotPart3.sln` in **Visual Studio 2022**
3. Press **F5** (or click **Start**) to build and run
4. No NuGet packages or external dependencies required — builds immediately

**Requirements:**
- Visual Studio 2022 (any edition — Community is free)
- .NET Framework 4.8 (pre-installed on Windows 10/11)

---

## Features

### Part 1 Features (carried over)
- Personalised greeting — asks for your name on startup
- Cybersecurity topic responses (phishing, passwords, malware, safe browsing)
- Goodbye and thank-you responses
- ASCII art logo in the header

### Part 2 Features (carried over)
- **Sentiment Detection** — detects if you're worried, curious, confused, or frustrated and responds with empathy
- **Memory Manager** — remembers your name, tracks your most discussed topic, recalls it on request
- **Randomised Responses** — 4 different responses per topic so the bot never feels repetitive
- **"Tell me more"** — continues with another tip on the last topic you asked about
- **Dark themed GUI** — cyan, green, amber, purple colour-coded message bubbles

### Part 3 Features (new)
- **Task Manager Tab (✅ Tasks)**
  - Add cybersecurity tasks with a title, notes, and reminder
  - Mark tasks as complete or delete them
  - Tasks can also be added directly from chat: *"add task Enable 2FA on Gmail"*
  - Tasks listed in a full-column ListView

- **Quiz Tab (🎯 Quiz)**
  - 12 cybersecurity questions (7 multiple choice + 5 true/false)
  - Questions shuffled randomly every time
  - Correct/wrong answer highlighting with colour feedback
  - Per-question explanation shown after each answer
  - Final score with percentage and grade message
  - "Play Again" button to restart

- **Activity Log Tab (📋 Activity Log)**
  - Every action recorded with a timestamp (HH:mm:ss)
  - Includes: topics discussed, tasks added/completed/deleted, quiz results, chat cleared
  - Up to 20 most recent entries stored in memory
  - Refresh and Clear buttons

- **NLP Engine**
  - Understands natural language phrasing for commands:
    - *"remind me to update my passwords"* → adds a task
    - *"test my knowledge"* → starts quiz
    - *"what have you done"* → shows activity log
    - *"give me another tip"* → continues last topic
  - Extracts task titles and reminder timing automatically

---

## Project Structure

```
CyberBotPart3/
├── CyberBotPart3.sln          ← Open this in Visual Studio 2022
├── CyberBotPart3.csproj       ← Project file (.NET Framework 4.8)
├── Program.cs                 ← Application entry point
├── Form1.cs                   ← Main form logic (chat, tasks, quiz, log)
├── Form1.Designer.cs          ← Auto-generated UI layout (4 tabs)
├── ResponseEngine.cs          ← Cybersecurity topic responses (15+ topics)
├── SentimentDetector.cs       ← Detects emotional tone from user input
├── MemoryManager.cs           ← Tracks name, topic history, favourite topic
├── NLPEngine.cs               ← Intent detection and entity extraction
├── QuizEngine.cs              ← 12-question quiz with scoring logic
├── DatabaseHelper.cs          ← In-memory task store
├── ActivityLogger.cs          ← Timestamped activity log
├── App.config                 ← Runtime configuration
├── greeting.wav               ← Audio file reference
└── Properties/
    └── AssemblyInfo.cs        ← Assembly metadata
```

---

## Cybersecurity Topics Covered

| Topic               | Example Question                          |
|---------------------|-------------------------------------------|
| Phishing            | "Tell me about phishing"                  |
| Passwords           | "How do I create a strong password?"      |
| Malware             | "What is malware?"                        |
| Ransomware          | "Tell me about ransomware"                |
| Two-Factor Auth     | "What is two-factor authentication?"      |
| VPN                 | "What is a VPN?"                          |
| Safe Browsing       | "How do I browse safely online?"          |
| Firewall            | "What is a firewall?"                     |
| Social Engineering  | "Tell me about social engineering"        |
| Identity Theft      | "How do I protect against identity theft?"|
| SA Scams            | "Tell me about scams in South Africa"     |
| Privacy             | "Tell me about privacy online"            |
| Encryption          | "What is encryption?"                     |
| Backup              | "How do I back up my data?"               |
| Antivirus           | "Tell me about antivirus software"        |
| Public WiFi         | "Is public WiFi safe?"                    |

---

## Chat Commands

| Command                        | What it does                        |
|--------------------------------|-------------------------------------|
| `tell me about [topic]`        | Gets a response on that topic       |
| `tell me more`                 | Another tip on the last topic       |
| `add task [title]`             | Adds a task to the Task Manager     |
| `remind me to [action]`        | Adds a task with NLP extraction     |
| `view tasks`                   | Switches to the Tasks tab           |
| `start quiz`                   | Launches the cybersecurity quiz     |
| `show log`                     | Opens the Activity Log tab          |
| `what do you remember`         | Memory recall — shows tracked info  |
| `help`                         | Lists all available commands        |

---

## Colour Coding (Chat)

| Colour | Meaning                        |
|--------|--------------------------------|
| Cyan   | Bot response                   |
| Green  | Your message                   |
| Amber  | Empathy / sentiment response   |
| Purple | Memory recall response         |
| Blue   | Quiz-related response          |

---

## Author Notes

- No external database or NuGet packages required
- All data is stored in memory for the duration of the session
- The project targets .NET Framework 4.8 and opens directly in Visual Studio 2022
- Built as part of a Cybersecurity Awareness POE for South African students
