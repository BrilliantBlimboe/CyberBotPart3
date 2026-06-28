using System;
using System.Collections.Generic;

namespace CyberBotPart3
{
    public static class ResponseEngine
    {
        private static readonly Random _rng = new Random();

        private static readonly Dictionary<string, string[]> Responses = new Dictionary<string, string[]>
        {
            ["phishing"] = new[] {
                "Phishing tricks people into revealing sensitive information. Watch out for emails creating urgency — 'Your account will be closed!' Always verify the sender's address before clicking any links!",
                "Be cautious of emails asking for personal info. Scammers disguise themselves as trusted organisations like your bank or SARS. When in doubt, go directly to the website yourself — never through a link in an email!",
                "Always check the sender's address carefully. A phishing email might say 'support@nedbank-secure.co' instead of 'support@nedbank.co.za'. Small differences matter enormously!",
                "Phishing emails often look very convincing. Red flags: spelling mistakes in the domain, requests for your password or OTP, and messages that seem overly urgent or threatening."
            },
            ["password"] = new[] {
                "Strong, unique passwords are essential! Use at least 12 characters with uppercase, lowercase, numbers and symbols. A passphrase like 'PurpleElephant$Runs7' is long, strong, and easier to remember!",
                "Never reuse passwords across accounts. If one gets hacked, all your accounts are at risk. Use a free password manager like Bitwarden — it generates and remembers strong passwords for you!",
                "Avoid obvious passwords like 'password123' or your birthday. Hackers use automated tools that try millions of common passwords in seconds!",
                "Change passwords immediately if you suspect a breach. Also enable 2FA — a strong password plus 2FA is a very powerful security combination."
            },
            ["malware"] = new[] {
                "Malware is malicious software designed to steal data, lock files, or spy on you. Keep Windows Defender updated and avoid downloading software from unknown websites!",
                "Never download cracked or pirated software — it almost always contains malware. The risk is simply not worth it!",
                "Ransomware is a type of malware that encrypts your files and demands payment. Your best protection is regular backups stored offline!",
                "If your PC is suddenly slow, showing pop-ups, or redirecting your browser — you might have malware. Run a full antivirus scan immediately!"
            },
            ["ransomware"] = new[] {
                "Ransomware locks all your files and demands payment to restore access. Never pay the ransom — it does NOT guarantee your files back. Restore from a backup instead!",
                "Back up your data regularly to an external drive that is NOT always connected to your PC. This is your single best protection against ransomware.",
                "Ransomware often spreads through email attachments or malicious downloads. Never open .exe or .zip files from unknown senders!",
                "Businesses and hospitals are common ransomware targets. Keep all software updated and use reputable antivirus to significantly reduce your risk."
            },
            ["two-factor"] = new[] {
                "Two-Factor Authentication means even a stolen password isn't enough for an attacker. Enable it on email, banking, and social media immediately — use an authenticator app, not SMS if possible!",
                "SMS-based 2FA is better than nothing, but SIM swap fraud is a real threat in South Africa. Use Google Authenticator or Microsoft Authenticator instead.",
                "2FA is like a bank vault — you need both the key AND the combination. It stops the vast majority of account takeover attacks!",
                "Enable 2FA on your email account first — it's the master key to everything else. If your email is compromised, every account linked to it is at risk."
            },
            ["vpn"] = new[] {
                "A VPN encrypts your internet connection, protecting your data on public networks. Always use one when connecting at coffee shops, airports, or hotels!",
                "A VPN hides your IP address and encrypts your traffic, making it much harder for attackers or ISPs to monitor what you do online.",
                "Avoid free VPNs — they often sell your data to advertisers. Reputable paid options include NordVPN, ExpressVPN, and ProtonVPN.",
                "Use your mobile data hotspot instead of public WiFi for sensitive tasks like banking. It's much more secure than any shared network."
            },
            ["safe browsing"] = new[] {
                "Always check for 'https://' and the padlock icon before entering personal info on any website. The 'S' means your connection is encrypted.",
                "Keep your browser updated! Old browsers have security vulnerabilities that hackers actively exploit. Chrome, Firefox and Edge update automatically.",
                "Use a browser extension like uBlock Origin to block malicious ads and tracking scripts. Many malware infections come through advertisements.",
                "Avoid using public WiFi for banking or shopping. If you must, use a VPN first to encrypt your connection."
            },
            ["firewall"] = new[] {
                "A firewall monitors and controls all incoming and outgoing network traffic. It acts as a barrier between your trusted network and untrusted external networks.",
                "Always keep Windows Firewall enabled. It blocks unauthorised access to your computer while still allowing legitimate traffic through.",
                "Home routers have a built-in firewall. Change the default admin password on your router — leaving it as 'admin/admin' is a serious security risk!",
                "Business firewalls can block specific websites, restrict access times, and monitor all traffic — much more powerful than home firewalls."
            },
            ["social engineering"] = new[] {
                "Social engineering exploits human behaviour rather than technical vulnerabilities. Attackers manipulate people into giving up information or access.",
                "Be suspicious of anyone who contacts you unexpectedly asking for personal information. Always verify their identity through official channels first!",
                "Vishing (voice phishing) is when scammers call pretending to be from IT support or your bank. Hang up and call the company back using their official number.",
                "Attackers often research targets on social media first. Be careful how much personal information you share publicly — it can be weaponised against you."
            },
            ["identity theft"] = new[] {
                "Identity theft is a serious problem in South Africa. Never share your ID number on unsecured websites or with people you don't fully trust.",
                "Check your credit report regularly at TransUnion or Experian — both offer free annual reports. Unexpected accounts could mean someone stole your identity.",
                "Shred documents with personal info before throwing them away. Bank statements and utility bills in the rubbish can be used for identity theft!",
                "If you think your identity has been stolen, report it to the SA Fraud Prevention Service (SAFPS) at www.safps.org.za immediately. Act fast!"
            },
            ["scam"] = new[] {
                "Scams are very common in South Africa. If something sounds too good to be true — it usually is! Be especially careful of WhatsApp money requests from unknown numbers.",
                "Never send money to someone you haven't met in person. Scammers often build trust over weeks before asking for money — this is called a long con.",
                "If you receive a call from 'your bank' asking for your OTP — hang up immediately. Banks will NEVER ask for your OTP or PIN over the phone!",
                "Common SA scams include fake job offers, lottery wins, and romance scams. Always verify who you are talking to before sharing any personal information."
            },
            ["privacy"] = new[] {
                "Be careful what personal information you share online. Your full name, ID number, address and phone number can all be used for identity theft.",
                "Review your social media privacy settings regularly. Make sure strangers cannot see your personal details, photos, or posts by default.",
                "Read privacy policies before signing up for apps and websites. Many free apps sell your data to advertisers — you are the product!",
                "Use a privacy-focused browser like Firefox or Brave, and add extensions like uBlock Origin to block tracking scripts and malicious ads."
            },
            ["backup"] = new[] {
                "Regularly back up your data using the 3-2-1 rule: 3 copies, 2 different storage types, 1 off-site. Protects against ransomware, theft, and hardware failure!",
                "Back up to both an external drive AND cloud storage like Google Drive or OneDrive. If you get ransomware, you can restore everything without paying!",
                "Test your backups regularly! Many people discover their backup failed only when they desperately need it. Verify monthly that you can restore.",
                "Automate your backups — use Windows Backup or a service like Backblaze so you don't have to remember to do it manually."
            },
            ["encryption"] = new[] {
                "Encryption converts your data into an unreadable format that only the correct key can decode. It keeps your information safe even if intercepted.",
                "Look for 'https://' before entering personal info on any website. The 'S' means the connection is encrypted using SSL/TLS.",
                "Full-disk encryption (like BitLocker on Windows) protects your entire hard drive. If your laptop is stolen, the thief cannot read your files!",
                "End-to-end encryption in apps like WhatsApp and Signal means only you and the recipient can read messages — not even the app company."
            },
            ["update"] = new[] {
                "Keep all your software updated! Hackers actively exploit known vulnerabilities in outdated software. Most breaches use security holes that already have patches available.",
                "Enable automatic updates on Windows, your browser, and other apps. Outdated software is one of the most common entry points for attackers.",
                "Don't ignore update notifications! Security patches fix critical vulnerabilities. Schedule updates for off-hours if they interrupt your work.",
                "Even a one-month-old browser can have critical unpatched security flaws. Updates are your first line of defence against newly discovered vulnerabilities."
            },
            ["antivirus"] = new[] {
                "Antivirus software detects, prevents, and removes malicious software. Keep it updated so it recognises the latest threats — new malware is created daily!",
                "Windows Defender (built into Windows 10/11) is quite good and free. Keep it enabled and up to date for solid basic protection against most threats.",
                "Run full antivirus scans at least once a week. Real-time protection catches most threats, but a full scan finds anything that might have slipped through.",
                "Antivirus alone is not enough — combine it with a firewall, regular updates, and safe browsing habits for comprehensive protection."
            },
            ["public wifi"] = new[] {
                "Avoid using public WiFi for banking or shopping. Hackers can set up fake hotspots or monitor all traffic on the same network.",
                "If you must use public WiFi, always use a VPN to encrypt your connection first. This prevents others on the network from seeing what you're doing.",
                "Consider using your mobile data hotspot instead of public WiFi for any sensitive activity. It's far more secure than a shared network.",
                "Never access banking, email, or sensitive accounts on public WiFi without a VPN. Even 'secure' airport or hotel networks can be compromised."
            }
        };

        private static string Pick(string[] arr) => arr[_rng.Next(arr.Length)];

        public static string GetResponse(string input, MemoryManager memory)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            string lower = input.ToLower();

            // Match keywords
            foreach (var pair in Responses)
            {
                if (lower.Contains(pair.Key))
                {
                    memory.TrackTopic(pair.Key);
                    return Pick(pair.Value) + memory.GetMemoryNote(pair.Key);
                }
            }

            // Also match common synonym groups
            if (lower.Contains("2fa") || lower.Contains("two factor") || lower.Contains("two-factor") || lower.Contains("authentication"))
            {
                memory.TrackTopic("two-factor");
                return Pick(Responses["two-factor"]) + memory.GetMemoryNote("two-factor");
            }
            if (lower.Contains("hack") || lower.Contains("cyber attack") || lower.Contains("cyberattack"))
                return "Cyber attacks come in many forms — phishing, malware, ransomware, and social engineering. Stay safe by using strong passwords, 2FA, and keeping your software updated!";
            if (lower.Contains("ddos"))
                return "A DDoS (Distributed Denial of Service) attack overwhelms a server with traffic, making it unavailable. Home users can't do much directly, but keeping your router secure prevents it being used in attacks!";

            return null;
        }

        public static bool HasTopic(string input)
        {
            string lower = input.ToLower();
            foreach (var key in Responses.Keys)
                if (lower.Contains(key)) return true;
            return lower.Contains("2fa") || lower.Contains("two factor") || lower.Contains("authentication") || lower.Contains("hack") || lower.Contains("ddos");
        }
    }
}
