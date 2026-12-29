using System.Globalization;
using System.Text;

namespace TextUtilsLib;

public static class TextUtils
{
    // 反轉文字元素順序，保留 Unicode 字元與組合字元。
    public static string ReverseString(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        int[] textElementStarts = StringInfo.ParseCombiningCharacters(input);
        StringBuilder reversed = new(input.Length);

        for (int i = textElementStarts.Length - 1; i >= 0; i--)
        {
            int start = textElementStarts[i];
            int end = i == textElementStarts.Length - 1 ? input.Length : textElementStarts[i + 1];
            reversed.Append(input, start, end - start);
        }

        return reversed.ToString();
    }

    // 檢查字串是否為迴文（Palindrome）的靜態方法 IsPalindrome，忽略英文字母大小寫與非英數字元
    /// <summary>
    /// 判斷指定字串是否為迴文，忽略英文字母大小寫與非英數字元。
    /// </summary>
    /// <param name="text">要檢查的字串；空字串視為迴文。</param>
    /// <returns>若忽略大小寫及非英數字元後的字串正反相同，則為 <see langword="true"/>；否則為 <see langword="false"/>。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> 為 <see langword="null"/>。</exception>
    public static bool IsPalindrome(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        // 移除非英數字元並轉換為小寫
        string cleanedInput = new string(text.Where(char.IsLetterOrDigit).ToArray()).ToLower();

        int left = 0;
        int right = cleanedInput.Length - 1;

        while (left < right)
        {
            if (cleanedInput[left] != cleanedInput[right])
            {
                return false;
            }
            left++;
            right--;
        }

        return true;
    }

    // 計算句子中各單字出現次數的靜態方法 WordFrequency，忽略大小寫與標點符號，並回傳依出現次數由高到低排序的 Dictionary<string, int>
    public static Dictionary<string, int> WordFrequency(string sentence)
    {
        if (string.IsNullOrEmpty(sentence))
        {
            return new Dictionary<string, int>();
        }

        // 移除標點符號並轉換為小寫
        string cleanedSentence = new string(sentence.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray()).ToLower();

        // 分割單字
        string[] words = cleanedSentence.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        // 計算單字出現次數
        Dictionary<string, int> frequencyDict = new Dictionary<string, int>();
        foreach (string word in words)
        {
            if (frequencyDict.ContainsKey(word))
            {
                frequencyDict[word]++;
            }
            else
            {
                frequencyDict[word] = 1;
            }
        }

        // 依出現次數由高到低排序
        var sortedFrequencyDict = frequencyDict.OrderByDescending(kv => kv.Value)
                                               .ToDictionary(kv => kv.Key, kv => kv.Value);

        return sortedFrequencyDict;
    }
}
