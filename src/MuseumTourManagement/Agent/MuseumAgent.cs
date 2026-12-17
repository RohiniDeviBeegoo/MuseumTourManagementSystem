using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using MuseumTourManagement.Core.Agent;
using MuseumTourManagement.Core.DataStructures;
using OpenAI;
using System.ClientModel;
using System.Globalization;

namespace MuseumTourManagement.Agent
{
    // MuseumAgent connects the AI to our 3 arms in MuseumPlugin
    // Today's date is set when the agent is created, so the form creates a new agent each time it opens
    // AI agent built with Semantic Kernel (Eissa, 2025; Microsoft, no date d), connected to Gemini through its OpenAI-compatible endpoint (Google, no date)
    public class MuseumAgent
    {
        private const int MaxMessages = 10; // keep the system message + the last 10 messages
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chat;
        private readonly ChatHistory _history; // remembers the conversation

        public MuseumAgent(TourManager tourManager, Func<DateTime> getNow)
        {
            // 1. Connect to the AI provider
            IKernelBuilder builder = Kernel.CreateBuilder();
            string? key = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("Assistant not available");
            }
            OpenAIClient client = new OpenAIClient(
                new ApiKeyCredential(key),
                new OpenAIClientOptions { Endpoint = new Uri("https://generativelanguage.googleapis.com/v1beta/openai/") });
            string model = Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? "gemini-3.5-flash-lite";
            builder.AddOpenAIChatCompletion(model, client);
            _kernel = builder.Build();

            // 2. Give the AI its arms
            _kernel.Plugins.AddFromObject(new MuseumPlugin(tourManager, getNow), "Museum");
            _chat = _kernel.GetRequiredService<IChatCompletionService>();

            // 3. Tell the AI its job and today's date
            _history = new ChatHistory();
            _history.AddSystemMessage(
                "You are the Da Vinci Museum tour assistant. Today is "
                + getNow().ToString("dddd yyyy-MM-dd", CultureInfo.InvariantCulture) + ". "
                + "If a date has no year, use the next time that date comes after today. "
                + "Answer only using the museum functions. You cannot book or cancel; "
                + "tell visitors to use the booking form for that. "
                + "If a function returns nothing, say so. Never invent tours or prices. "
                + "Keep answers short.");
        }
        // 4. Sends the visitor's question and returns the AI's answer
        public async Task<string> AskAsync(string question)
        {
            TrimHistory(); // make room first
            int countBefore = _history.Count; // remember where this question starts
            _history.AddUserMessage(question);
            
            PromptExecutionSettings settings = new PromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() // the AI decides which arm to use
            };

            try
            {
                ChatMessageContent reply = await _chat.GetChatMessageContentAsync(_history, settings, _kernel);
                string answer = reply.Content ?? "";
                _history.AddAssistantMessage(answer);
                return answer;
            }
            catch (Exception)
            {
                // remove the question and any arm calls added before the failure
                while (_history.Count > countBefore)
                {
                    _history.RemoveAt(_history.Count - 1); // remove one message
                }
                return "Assistant not available right now.";
            }
        }

        // Removes the oldest messages, always keeping the system message at position 0
        private void TrimHistory()
        {
            while (_history.Count > MaxMessages + 1)
            {
                _history.RemoveAt(1);
            }
            // never start with an arm's result whose question was removed
            while (_history.Count > 1 && _history[1].Role != AuthorRole.User)
            {
                _history.RemoveAt(1);
            }
        }
    }
}