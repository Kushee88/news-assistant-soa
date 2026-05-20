using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Services;

namespace NewsAssistantElectiveService
{
    ///Service that performs text analysis for the NewsAssistant system

    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class TextAnalysisService : WebService
    {
        ///Returns the top keywords and their frequencies from an input text.
        ///Common stop words and punctuation are removed before ranking

        ///<param name="text">text entered by the user.</param>
        ///<returns>A formatted string with top keyword counts</returns>
        [WebMethod]
        public string KeywordFrequencyRank(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "Error: input text cannot be empty.";
            }

            ///common words that should not count as keywords
            HashSet<string> stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "a","an","and","are","as","at","be","but","by","for","from","had","has","have",
                "he","her","his","i","in","is","it","its","of","on","or","she","that","the",
                "their","them","they","this","to","was","were","will","with","you","your"
            };

            ///keep everything lowercase and remove punctuations and tags first
            string cleanedText = text.ToLower();
            cleanedText = Regex.Replace(cleanedText, "<.*?>", " ");
            cleanedText = Regex.Replace(cleanedText, @"[^a-z\s]", " ");

            ///split text into words
            string[] words = cleanedText
                .Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            Dictionary<string, int> wordCounts = new Dictionary<string, int>();

            foreach (string word in words)
            {
                //ignore very short words
                if (word.Length <= 2)
                {
                    continue;
                }

                ///ignre stop words like the, and etc.
                if (stopWords.Contains(word))
                {
                    continue;
                }

                ///count each remaining word
                if (wordCounts.ContainsKey(word))
                {
                    wordCounts[word]++;
                }
                else
                {
                    wordCounts[word] = 1;
                }
            }

            ///sort by highest frequency then alphabetically
            var topWords = wordCounts
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key)
                .Take(10)
                .ToList();

            if (topWords.Count == 0)
            {
                return "No meaningful keywords found.";
            }

            ///final readable output string
            string result = "Top 10 Keywords:\n";
            foreach (var pair in topWords)
            {
                result += $"{pair.Key} : {pair.Value}\n";
            }

            return result;
        }

        ///Calculates a reading difficulty score based on sentence count, word count and estimated syllable count then returns a score and difficulty level.

        ///<param name="text">The text entered by the user</param>
        ///<returns>A formatted string with readable score details.</returns>
       

        [WebMethod]
        public string ReadingDifficultyScore(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "Error: input text cannot be empty.";
            }

            ///clean text before processing 
            string cleanedText = Regex.Replace(text, "<.*?>", " ");
            cleanedText = Regex.Replace(cleanedText, @"\s+", " ").Trim();

            ///split into sentences
            string[] sentences = Regex.Split(cleanedText, @"[.!?]+")
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToArray();

            ///pull only word like tokens 
            string[] words = Regex.Matches(cleanedText.ToLower(), @"[a-zA-Z]+")
                .Cast<Match>()
                .Select(m => m.Value)
                .ToArray();

            if (sentences.Length == 0 || words.Length == 0)
            {
                return "Error: could not detect enough text structure.";
            }

            int totalWords = words.Length;
            int totalSentences = sentences.Length;
            int totalSyllables = 0;

            ///estimate total syllables word by wprd.
            foreach (string word in words)
            {
                totalSyllables += CountSyllables(word);
            }

            double wordsPerSentence = (double)totalWords / totalSentences;
            double syllablesPerWord = (double)totalSyllables / totalWords;

            ///flesch reading ease formula
            double score = 206.835 - (1.015 * wordsPerSentence) - (84.6 * syllablesPerWord);

            string level;
            if (score >= 80)
            {
                level = "Easy";
            }
            else if (score >= 60)
            {
                level = "Moderate";
            }
            else
            {
                level = "Hard";
            }

            return $"Reading Score: {score:F2}\nDifficulty Level: {level}\nWords: {totalWords}\nSentences: {totalSentences}\nEstimated Syllables: {totalSyllables}";
        }

        ///summary>
        ///stimates the number of syllables in a single word.

        ///param name="word">The word to estimate.</param>
        ///returns>The estimated syllable count.</returns>
        private int CountSyllables(string word)
        {
            word = word.ToLower().Trim();

            if (word.Length == 0)
            {
                return 0;
            }

            int count = 0;
            bool previousWasVowel = false;
            string vowels = "aeiouy";

            foreach (char c in word)
            {
                bool isVowel = vowels.Contains(c);

                ///Count a new vowel group as one syllable
                if (isVowel && !previousWasVowel)
                {
                    count++;
                }

                previousWasVowel = isVowel;
            }
            //simple rule for silent e 
            if (word.EndsWith("e") && count > 1)
            {
                count--;
            }
            //makes sure each word gets atleast one syllable.
            if (count == 0)
            {
                count = 1;
            }

            return count;
        }
    }
}


















