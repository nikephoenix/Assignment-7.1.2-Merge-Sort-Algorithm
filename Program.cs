// See https://aka.ms/new-console-template for more information


/*You are given two strings word1 and word2. Merge the strings by adding letters in alternating order, starting with word1. If a string is longer than the other, append the additional letters onto the end of the merged string.
Return the merged string.

Example 1:
Input: word1 = "abc", word2 = "pqr"
Output: "apbqcr"
Explanation: The merged string will be merged as so:
word1: a b c
word2: p q r
merged: a p b q c r

Example 2:
Input: word1 = "ab", word2 = "pqrs"
Output: "apbqrs"
Explanation: Notice that as word2 is longer, "rs" is appended to the end.
word1: a b
word2: p q r s
merged: a p b q r s*/


using System;

public class MergeStrings
{
    public static string MergeAlternate(string word1, string word2)
    {
        char[] w1 = word1.ToCharArray();
        char[] w2 = word2.ToCharArray();

        int i = 0;
        int j = 0;
        string result = "";

        while (true)
        {
            bool w1Done = false;
            bool w2Done = false;

            // Try to add from word1
            try
            {
                result += w1[i];
                i++;
            }
            catch
            {
                w1Done = true;
            }

            // Try to add from word2
            try
            {
                result += w2[j];
                j++;
            }
            catch
            {
                w2Done = true;
            }

            // If both are done, break
            if (w1Done && w2Done)
                break;
        }

        return result;
    }

    public static void Main()
    {
        string word1a = "abc";
        string word2a = "pqr";
        string result1 = MergeAlternate(word1a, word2a);
        Console.WriteLine("Example 1:");
        Console.WriteLine($"Input: word1 = \"{word1a}\", word2 = \"{word2a}\"");
        Console.WriteLine($"Output: \"{result1}\"");

        string word1b = "ab";
        string word2b = "pqrs";
        string result2 = MergeAlternate(word1b, word2b);
        Console.WriteLine("\nExample 2:");
        Console.WriteLine($"Input: word1 = \"{word1b}\", word2 = \"{word2b}\"");
        Console.WriteLine($"Output: \"{result2}\"");
    }
}