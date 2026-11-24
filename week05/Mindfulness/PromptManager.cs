using System;
using System.Collections.Generic;

namespace MindfulnessProgram
{
    /// <summary>
    /// Ensures random prompts/questions are not repeated until all have been used
    /// at least once in the current session (exceeds core requirements).
    /// </summary>
    public class PromptManager
    {
        private List<string> _prompts;
        private List<string> _usedPrompts;
        private Random _random;

        public PromptManager(List<string> prompts)
        {
            _prompts = new List<string>(prompts);
            _usedPrompts = new List<string>();
            _random = new Random();
        }

        public string GetPrompt()
        {
            if (_usedPrompts.Count >= _prompts.Count)
                _usedPrompts.Clear();

            string prompt;
            do
            {
                prompt = _prompts[_random.Next(_prompts.Count)];
            } while (_usedPrompts.Contains(prompt));

            _usedPrompts.Add(prompt);
            return prompt;
        }
    }
}