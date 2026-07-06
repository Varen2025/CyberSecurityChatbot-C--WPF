/*
    CODE ATTRIBUTION

    TITLE: Dictionary<TKey,TValue> Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2>

    TITLE: Work with delegate types in C#
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/delegates/>

    TITLE: Random Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.random>

    TITLE: C# string methods
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/csharp/how-to/compare-strings>
*/

using PROG6221_POE_P3_ST10481447.Models;
using System;
using System.Collections.Generic;

namespace PROG6221_POE_P3_ST10481447.Core
{
    // This delegate is used to format response templates before they are displayed in the GUI.
    // It helps keep the response formatting separate from the main chatbot decision logic.
    public delegate string ResponseFormatter(string responseTemplate);

    public class ResponseEngine
    {
        // This constant is returned when the user wants to leave the chatbot.
        // MainWindow.xaml.cs checks for this value and then displays the exit message.
        public const string ExitSentinel = "CHATBOT_EXIT";

        // This field stores the current user's profile, such as name and remembered topics.
        private readonly UserProfile _user;

        // This field is used to choose a random response from a list of possible answers.
        private readonly Random _random;

        // This dictionary stores all cybersecurity topics.
        // The key is a simple topic name, and the value stores keywords, normal responses and follow-up responses.
        private readonly Dictionary<string, TopicResponse> _topics;

        // This list controls the order in which topics are checked during keyword detection.
        private readonly List<string> _topicOrder;

        // This delegate points to the FormatResponse method.
        // It is used whenever the chatbot needs to replace placeholders like {name}.
        private readonly ResponseFormatter _responseFormatter;

        public ResponseEngine(UserProfile user)
        {
            // This section receives the user profile from MainWindow so that responses can be personalised.
            _user = user;

            // This section creates the Random object used for selecting varied responses.
            _random = new Random();

            // This section builds the main topic dictionary when the response engine starts.
            _topics = BuildTopics();

            // This section builds the topic order list so matching is controlled and predictable.
            _topicOrder = BuildTopicOrder();

            // This section connects the delegate to the FormatResponse method.
            _responseFormatter = new ResponseFormatter(FormatResponse);
        }

        public string GetResponse(string rawInput)
        {
            // This method is the main entry point for the response engine.
            // MainWindow.xaml.cs calls this method every time the user sends a chat message.

            // This validation stops the chatbot from processing empty input.
            if (!InputValidator.IsValidInput(rawInput))
            {
                return "Please type a cybersecurity question so I can help you.";
            }

            // This section cleans the user input by trimming spaces and converting it to lowercase.
            // This makes keyword matching more consistent.
            string input = InputValidator.Sanitise(rawInput);

            // This section checks whether the user wants to exit the chatbot.
            if (ContainsAny(input, new string[] { "exit", "quit", "bye", "goodbye", "close" }))
            {
                return ExitSentinel;
            }

            // This section checks whether the user is asking for help or available topics.
            if (ContainsAny(input, new string[] { "help", "topics", "what can i ask", "what do you know", "menu" }))
            {
                string helpResponse = GetHelpResponse();
                return helpResponse;
            }

            // This section checks whether the user is asking what the chatbot remembers.
            if (ContainsAny(input, new string[] { "what do you remember", "remember about me", "my favourite topic", "my favorite topic", "memory" }))
            {
                string memoryResponse = GetMemoryResponse();
                return memoryResponse;
            }

            // This section detects the cybersecurity topic from the user input.
            string? detectedTopicKey = DetectTopicKey(input);

            // This section detects the user's emotional tone, such as worried, curious or frustrated.
            SentimentType detectedSentiment = DetectSentiment(input);

            // This section checks whether the user wants the chatbot to remember a favourite topic.
            string storedMemoryResponse;
            bool memoryWasUpdated = TryRememberFavouriteTopic(input, detectedTopicKey, out storedMemoryResponse);

            if (memoryWasUpdated)
            {
                return storedMemoryResponse;
            }

            // This section handles follow-up questions such as "tell me more" or "give me another tip".
            if (IsFollowUpQuestion(input))
            {
                string? previousTopicKey = GetTopicKeyFromDisplayName(_user.LastTopic);

                if (!string.IsNullOrWhiteSpace(previousTopicKey))
                {
                    string followUpResponse = BuildTopicResponse(previousTopicKey, detectedSentiment, true);
                    return followUpResponse;
                }

                return "I can explain more once we have started a topic. Try asking about passwords, phishing, scams, privacy, safe browsing, malware or 2FA.";
            }

            // This section handles general chatbot questions before checking topic responses.
            string? generalResponse = GetGeneralResponse(input);

            if (!string.IsNullOrWhiteSpace(generalResponse))
            {
                return generalResponse;
            }

            // This section builds a topic response if a cybersecurity keyword was found.
            if (!string.IsNullOrWhiteSpace(detectedTopicKey))
            {
                string topicResponse = BuildTopicResponse(detectedTopicKey, detectedSentiment, false);
                return topicResponse;
            }

            // This section is used when the chatbot cannot recognise the input.
            string defaultResponse = GetDefaultResponse();
            return defaultResponse;
        }

        private Dictionary<string, TopicResponse> BuildTopics()
        {
            // This method creates the full cybersecurity knowledge base for the chatbot.
            // A Dictionary is used because each topic can be accessed by a clear topic key.
            Dictionary<string, TopicResponse> topics = new Dictionary<string, TopicResponse>();

            // This topic handles password safety questions.
            topics.Add(
                "password",
                new TopicResponse(
                    "Password Safety",
                    new string[] { "password", "passwords", "passphrase", "login", "credential", "credentials" },
                    new List<string>
                    {
                        "Password safety is one of the strongest parts of personal cybersecurity, {name}. Use long and unique passwords for every account. A strong passphrase should include different words, numbers and symbols, but it should not include obvious personal details like birthdays or names.",
                        "A good password should be difficult for other people to guess, {name}. Avoid using the same password on multiple websites because one leaked password can then place many accounts at risk.",
                        "The safest approach is to use a reputable password manager, {name}. This helps you create unique passwords without needing to memorise every single one."
                    },
                    new List<string>
                    {
                        "Here is another password tip, {name}: change your password immediately if an account may have been exposed in a breach. Also avoid writing passwords in visible places or saving them on shared computers.",
                        "To improve password security even more, {name}, combine strong passwords with two-factor authentication. This means an attacker still needs another verification step even if the password is stolen.",
                        "Another important point is that passwords should not be shared through email, SMS or chat messages. A legitimate company should not ask you to send your password in plain text."
                    }));

            // This topic handles phishing and fake email questions.
            topics.Add(
                "phishing",
                new TopicResponse(
                    "Phishing",
                    new string[] { "phishing", "phish", "fake email", "scam email", "suspicious email", "smishing", "email scam" },
                    new List<string>
                    {
                        "Phishing happens when attackers pretend to be trusted organisations to trick people into sharing personal information. Check the sender address carefully and do not click links that look unusual or rushed.",
                        "A common phishing warning sign is urgency, {name}. Messages that say your account will be closed immediately or that you must verify details quickly are often designed to make you panic.",
                        "A safe phishing habit is to avoid logging in through links inside unexpected emails. Rather open the official website yourself and sign in from there."
                    },
                    new List<string>
                    {
                        "Here is another phishing tip, {name}: never share OTPs, banking details or passwords through email, SMS or phone calls. Scammers often use pressure to make people act quickly.",
                        "Look closely at spelling, logos and website addresses. Phishing messages often look similar to real companies, but the link or email address usually has small differences.",
                        "If you are unsure about a message, contact the organisation through its official website or verified phone number. Do not use the contact details inside the suspicious message."
                    }));

            // This topic handles general online scam and fraud questions.
            topics.Add(
                "scam",
                new TopicResponse(
                    "Online Scams",
                    new string[] { "scam", "fraud", "online fraud", "banking scam", "fake prize", "otp scam", "con" },
                    new List<string>
                    {
                        "Online scams often use fake offers, urgent warnings or emotional pressure. Be careful with messages that ask for money, OTPs or personal details, especially when they come from unknown people.",
                        "A strong scam warning sign is when something sounds too good to be true. Fake prizes, fake investments and urgent payment requests should always be checked carefully before taking action.",
                        "Scammers often pretend to be banks, delivery companies or government services. Rather verify the message through an official channel before clicking a link or making a payment."
                    },
                    new List<string>
                    {
                        "Another scam prevention tip is to slow down before responding. Scammers rely on panic and speed. Taking a few minutes to verify the message can protect your money and identity.",
                        "Never give your OTP to another person, even if they claim to work for a bank. OTPs are meant to prove that you are the account holder.",
                        "Use secure payment methods and avoid sending money to people or sellers you cannot verify. Keep screenshots and records if something seems suspicious."
                    }));

            // This topic handles privacy, personal information and POPIA-related questions.
            topics.Add(
                "privacy",
                new TopicResponse(
                    "Privacy",
                    new string[] { "privacy", "popia", "personal information", "data protection", "social media settings", "private information" },
                    new List<string>
                    {
                        "Privacy is about controlling how your personal information is collected, shared and used, {name}. Review your account settings and avoid posting sensitive details like your address, ID number or daily routine.",
                        "A useful privacy habit is to check app permissions. Some apps request access to your camera, microphone, contacts or location when they do not really need it.",
                        "On social media, reduce how much personal information is public. Attackers can use public information to guess passwords, answer security questions or create believable scams."
                    },
                    new List<string>
                    {
                        "Here is another privacy tip, {name}: review old accounts and delete services you no longer use. Old accounts can still contain personal information and may become security risks.",
                        "Limit location sharing where possible. Sharing your live location or routine can create personal safety and privacy risks.",
                        "Use privacy settings to control who can see your posts, profile details and contact information. This reduces the amount of information available to strangers."
                    }));

            // This topic handles safe browsing and suspicious link questions.
            topics.Add(
                "browsing",
                new TopicResponse(
                    "Safe Browsing",
                    new string[] { "safe browsing", "browser", "website", "https", "link", "download", "internet", "web" },
                    new List<string>
                    {
                        "Safe browsing means checking websites before entering information. Look for HTTPS, avoid suspicious pop-ups and do not download files from websites you do not trust.",
                        "Be careful with shortened links and links sent by strangers. A link can look harmless but still lead to a fake login page or malware download.",
                        "Keep your browser updated, {name}. Updates often fix security weaknesses that attackers may try to exploit."
                    },
                    new List<string>
                    {
                        "Another safe browsing tip is to avoid entering passwords on public or shared computers. If you must use one, never save your login details and always sign out properly.",
                        "Use bookmarks for important websites like banking or email. This helps you avoid fake websites that appear in scam messages.",
                        "Avoid downloading cracked software, unknown attachments or random browser extensions. These can contain malware or spyware."
                    }));

            // This topic handles two-factor and multi-factor authentication questions.
            topics.Add(
                "2fa",
                new TopicResponse(
                    "Two-Factor Authentication",
                    new string[] { "2fa", "mfa", "two factor", "two-factor", "multi factor", "authentication", "authenticator" },
                    new List<string>
                    {
                        "Two-factor authentication adds another security step after your password. This makes your account safer because a stolen password alone is usually not enough to access it.",
                        "Use 2FA on important accounts like email, banking, cloud storage and social media. These accounts often connect to other services, so protecting them is very important.",
                        "An authenticator app is usually safer than SMS-based codes because SIM-swap scams can place SMS codes at risk."
                    },
                    new List<string>
                    {
                        "Another 2FA tip, {name}: save your backup codes in a secure place. These codes help you regain access if you lose your phone.",
                        "Do not approve a login request that you did not start. Unexpected approval prompts may mean someone already has your password.",
                        "For your most important accounts, combine a strong password, 2FA and regular security reviews."
                    }));

            // This topic handles malware, viruses, spyware and ransomware questions.
            topics.Add(
                "malware",
                new TopicResponse(
                    "Malware and Ransomware",
                    new string[] { "malware", "ransomware", "virus", "spyware", "trojan", "worm", "infected" },
                    new List<string>
                    {
                        "Malware is harmful software that can damage devices, steal information or spy on activity. Avoid opening unknown attachments and keep your operating system updated.",
                        "Ransomware locks or encrypts files and then demands payment. The best protection is to keep secure backups and avoid unsafe downloads.",
                        "Use antivirus protection and update your apps regularly. Many malware attacks take advantage of outdated software."
                    },
                    new List<string>
                    {
                        "Another malware tip is to back up important files to a safe location. Backups reduce the damage if a device is infected or lost.",
                        "Be careful with USB drives from unknown sources. External devices can spread malware when plugged into a computer.",
                        "If your device behaves strangely, disconnect it from the internet and ask for help before entering passwords or banking details."
                    }));

            // This topic handles social engineering and impersonation questions.
            topics.Add(
                "socialengineering",
                new TopicResponse(
                    "Social Engineering",
                    new string[] { "social engineering", "impersonation", "pretexting", "vishing", "manipulation", "pretend" },
                    new List<string>
                    {
                        "Social engineering is when attackers manipulate people instead of attacking technology directly. They may pretend to be IT support, a bank employee or a trusted person.",
                        "A common social engineering tactic is creating pressure. The attacker may say something is urgent so that you do not have time to think clearly.",
                        "Always verify someone's identity before sharing information, especially when the request involves money, passwords, OTPs or personal details."
                    },
                    new List<string>
                    {
                        "Another social engineering tip is to trust your instincts. If a request feels unusual, pause and verify it through a separate trusted channel.",
                        "Do not let politeness pressure you into sharing private information. It is acceptable to say no and check first.",
                        "Attackers may use information from social media to sound believable. Keeping personal details private makes these attacks harder."
                    }));

            return topics;
        }

        private List<string> BuildTopicOrder()
        {
            // This list keeps the keyword matching order consistent.
            // This is useful because some user inputs may contain more than one possible keyword.
            List<string> topicOrder = new List<string>
            {
                "password",
                "phishing",
                "scam",
                "privacy",
                "browsing",
                "2fa",
                "malware",
                "socialengineering"
            };

            return topicOrder;
        }

        private string BuildTopicResponse(string topicKey, SentimentType sentiment, bool isFollowUp)
        {
            // This method builds the final chatbot response for a detected cybersecurity topic.
            // It combines topic matching, random response selection, follow-up logic, sentiment and memory.

            // This section finds the topic object from the dictionary using the topic key.
            TopicResponse topic = _topics[topicKey];

            // This section stores the topic as the last discussed topic for follow-up questions.
            _user.LastTopic = topic.DisplayName;

            List<string> responsesToUse;

            // This section decides whether to use normal responses or follow-up responses.
            if (isFollowUp)
            {
                responsesToUse = topic.FollowUpResponses;
            }
            else
            {
                responsesToUse = topic.Responses;
            }

            // This section randomly chooses one response so the chatbot does not sound repetitive.
            string selectedResponse = ChooseRandomResponse(responsesToUse);

            // This section adds a supportive opening if sentiment was detected.
            string sentimentOpening = BuildSentimentOpening(sentiment);

            string followUpOpening = string.Empty;

            // This section adds a follow-up introduction if the user asked for more detail.
            if (isFollowUp)
            {
                followUpOpening = "Here is more detail about " + topic.DisplayName.ToLower() + ", {name}.\n\n";
            }

            string memoryLine = string.Empty;

            // This section adds an extra line when the detected topic matches the user's favourite topic.
            if (!string.IsNullOrWhiteSpace(_user.FavouriteTopic) &&
                _user.FavouriteTopic == topic.DisplayName)
            {
                memoryLine = "\n\nSince this is your remembered favourite topic, " +
                             _user.Name +
                             ", it would be a good idea to practise this habit regularly.";
            }

            // This section combines all parts of the response into one final message.
            string fullResponse = sentimentOpening + followUpOpening + selectedResponse + memoryLine;

            // This section sends the response through the delegate so placeholders can be replaced.
            string formattedResponse = _responseFormatter(fullResponse);

            return formattedResponse;
        }

        private string? DetectTopicKey(string input)
        {
            // This method checks the user's input against every stored keyword.
            // If a keyword is found, the method returns the matching topic key.

            foreach (string topicKey in _topicOrder)
            {
                TopicResponse topic = _topics[topicKey];

                foreach (string keyword in topic.Keywords)
                {
                    bool keywordWasFound = input.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                    if (keywordWasFound)
                    {
                        return topicKey;
                    }
                }
            }

            // Returning null means no cybersecurity topic was detected.
            return null;
        }

        private bool TryRememberFavouriteTopic(string input, string? detectedTopicKey, out string response)
        {
            // This method checks whether the user wants the chatbot to remember a favourite topic.
            // The response is returned through an out parameter because the method also returns true or false.

            response = string.Empty;

            bool memoryPhraseFound = ContainsAny(
                input,
                new string[]
                {
                    "interested in",
                    "i am interested",
                    "i'm interested",
                    "my favourite topic is",
                    "my favorite topic is",
                    "i like",
                    "remember that i like",
                    "remember my topic"
                });

            // This section stops memory saving if there is no memory phrase or no detected topic.
            if (!memoryPhraseFound || string.IsNullOrWhiteSpace(detectedTopicKey))
            {
                return false;
            }

            TopicResponse topic = _topics[detectedTopicKey];

            // This section stores the user's favourite topic and last topic in the user profile.
            _user.FavouriteTopic = topic.DisplayName;
            _user.LastTopic = topic.DisplayName;

            // This section gives the user a useful tip immediately after remembering the topic.
            string selectedTip = ChooseRandomResponse(topic.Responses);

            response = "Great, {name}. I will remember that you are interested in " +
                       topic.DisplayName.ToLower() +
                       ".\n\n" +
                       selectedTip +
                       "\n\nLater in the conversation, you can ask what I remember about you.";

            response = _responseFormatter(response);
            return true;
        }

        private SentimentType DetectSentiment(string input)
        {
            // This method simulates basic sentiment detection using keyword matching.
            // It is not full artificial intelligence, but it helps the bot respond in a more human-friendly way.

            if (ContainsAny(input, new string[] { "worried", "scared", "nervous", "anxious", "afraid", "concerned" }))
            {
                return SentimentType.Worried;
            }

            if (ContainsAny(input, new string[] { "frustrated", "annoyed", "angry", "confused", "irritated", "dont understand", "don't understand" }))
            {
                return SentimentType.Frustrated;
            }

            if (ContainsAny(input, new string[] { "curious", "interested", "wondering", "want to learn", "explain" }))
            {
                return SentimentType.Curious;
            }

            return SentimentType.Neutral;
        }

        private string BuildSentimentOpening(SentimentType sentiment)
        {
            // This method turns the detected sentiment into a short supportive opening message.

            if (sentiment == SentimentType.Worried)
            {
                return "It is completely understandable to feel worried, {name}. Cybersecurity can feel stressful, but small steps can make you much safer.\n\n";
            }

            if (sentiment == SentimentType.Frustrated)
            {
                return "I understand that this can feel frustrating, {name}. Let me explain it in a simple and practical way.\n\n";
            }

            if (sentiment == SentimentType.Curious)
            {
                return "That is a good question, {name}. Being curious about cybersecurity helps you recognise risks before they become serious.\n\n";
            }

            return string.Empty;
        }

        private bool IsFollowUpQuestion(string input)
        {
            // This method checks whether the user wants more information about the previous topic.

            bool isFollowUp = ContainsAny(
                input,
                new string[]
                {
                    "another tip",
                    "give me another",
                    "tell me more",
                    "explain more",
                    "more detail",
                    "continue",
                    "go on",
                    "what else"
                });

            return isFollowUp;
        }

        private string? GetGeneralResponse(string input)
        {
            // This method handles general chatbot questions that are not specific cybersecurity topics.

            if (ContainsAny(input, new string[] { "how are you", "how do you do", "are you ok", "how r u" }))
            {
                string response = _responseFormatter(
                    "I am running smoothly, {name}. My security checks are active and I am ready to help you learn how to stay safe online.");

                return response;
            }

            if (ContainsAny(input, new string[] { "purpose", "what do you do", "who are you", "what are you" }))
            {
                string response = _responseFormatter(
                    "My purpose is to act as your Cybersecurity Awareness Assistant, {name}. " +
                    "I help explain topics like passwords, phishing, scams, privacy, safe browsing, malware, social engineering and 2FA in a clear way.");

                return response;
            }

            return null;
        }

        private string GetHelpResponse()
        {
            // This method returns a menu-style help response showing what the user can ask.

            string response = _responseFormatter(
                "Here is what you can ask me about, {name}:\n\n" +
                "1. Password safety\n" +
                "2. Phishing tips\n" +
                "3. Online scams\n" +
                "4. Privacy and POPIA\n" +
                "5. Safe browsing\n" +
                "6. Two-factor authentication\n" +
                "7. Malware and ransomware\n" +
                "8. Social engineering\n\n" +
                "You can also say things like:\n" +
                "- I am worried about online scams\n" +
                "- I am interested in privacy\n" +
                "- Tell me more\n" +
                "- What do you remember about me?");

            return response;
        }

        private string GetMemoryResponse()
        {
            // This method returns the information currently remembered about the user.

            if (string.IsNullOrWhiteSpace(_user.FavouriteTopic) &&
                string.IsNullOrWhiteSpace(_user.LastTopic))
            {
                string emptyMemoryResponse = _responseFormatter(
                    "I remember your name as {name}, but you have not told me your favourite cybersecurity topic yet. " +
                    "You can say something like: I am interested in privacy.");

                return emptyMemoryResponse;
            }

            string favouriteTopic;

            if (string.IsNullOrWhiteSpace(_user.FavouriteTopic))
            {
                favouriteTopic = "not saved yet";
            }
            else
            {
                favouriteTopic = _user.FavouriteTopic;
            }

            string lastTopic;

            if (string.IsNullOrWhiteSpace(_user.LastTopic))
            {
                lastTopic = "not discussed yet";
            }
            else
            {
                lastTopic = _user.LastTopic;
            }

            string response = _responseFormatter(
                "Here is what I remember about you:\n\n" +
                "Name: {name}\n" +
                "Favourite cybersecurity topic: " + favouriteTopic + "\n" +
                "Last topic discussed: " + lastTopic + "\n\n" +
                "I will use this information to make your cybersecurity tips more personal.");

            return response;
        }

        private string GetDefaultResponse()
        {
            // This method is used when the chatbot cannot understand the user's message.

            string extraHelp = string.Empty;

            if (!string.IsNullOrWhiteSpace(_user.FavouriteTopic))
            {
                extraHelp = "\n\nSince you are interested in " +
                            _user.FavouriteTopic.ToLower() +
                            ", you can also ask me to explain more about that topic.";
            }

            string response = _responseFormatter(
                "I am not sure I understand that, {name}. Could you try rephrasing it?\n\n" +
                "You can ask about passwords, phishing, scams, privacy, safe browsing, malware, social engineering or 2FA." +
                extraHelp);

            return response;
        }

        private string? GetTopicKeyFromDisplayName(string displayName)
        {
            // This method converts a stored display name back into a dictionary topic key.
            // It is mainly used when handling follow-up questions.

            if (string.IsNullOrWhiteSpace(displayName))
            {
                return null;
            }

            foreach (string topicKey in _topicOrder)
            {
                TopicResponse topic = _topics[topicKey];

                bool topicMatches = topic.DisplayName.Equals(displayName, StringComparison.OrdinalIgnoreCase);

                if (topicMatches)
                {
                    return topicKey;
                }
            }

            return null;
        }

        private bool ContainsAny(string input, string[] keywords)
        {
            // This helper method checks whether the input contains any keyword from a keyword array.
            // It reduces repeated code in the rest of the response engine.

            foreach (string keyword in keywords)
            {
                bool keywordWasFound = input.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                if (keywordWasFound)
                {
                    return true;
                }
            }

            return false;
        }

        private string ChooseRandomResponse(List<string> responses)
        {
            // This method chooses one response from a list.
            // Random responses make the chatbot feel less repetitive.

            int selectedIndex = _random.Next(responses.Count);
            string selectedResponse = responses[selectedIndex];

            return selectedResponse;
        }

        private string FormatResponse(string responseTemplate)
        {
            // This method is called through the ResponseFormatter delegate.
            // It replaces placeholders with real user data before the response is shown.

            string formattedResponse = responseTemplate.Replace("{name}", _user.Name);
            formattedResponse = formattedResponse.Replace("{favouriteTopic}", _user.FavouriteTopic);

            return formattedResponse;
        }

        private enum SentimentType
        {
            // These values represent the simple emotional states the chatbot can detect.
            Neutral,
            Worried,
            Curious,
            Frustrated
        }

        private class TopicResponse
        {
            // This class groups all data that belongs to one cybersecurity topic.

            public string DisplayName { get; private set; }

            public string[] Keywords { get; private set; }

            public List<string> Responses { get; private set; }

            public List<string> FollowUpResponses { get; private set; }

            public TopicResponse(
                string displayName,
                string[] keywords,
                List<string> responses,
                List<string> followUpResponses)
            {
                // This constructor receives the topic data and stores it in the object.
                DisplayName = displayName;
                Keywords = keywords;
                Responses = responses;
                FollowUpResponses = followUpResponses;
            }
        }
    }
}