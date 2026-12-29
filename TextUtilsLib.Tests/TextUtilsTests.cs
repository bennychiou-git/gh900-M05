namespace TextUtilsLib.Tests;

public class TextUtilsTests
{
    [Theory]
    [InlineData("hello", "olleh")]
    [InlineData("", "")]
    [InlineData("繁體中文123註解驅Abc動程式碼生成", "成生碼式程動cbA驅解註321文中體繁")]
    [InlineData("Option + ] / Option + [", "[ + noitpO / ] + noitpO")]
    public void ReverseString_ReversesTextElements(string input, string expected)
    {
        Assert.Equal(expected, TextUtils.ReverseString(input));
    }

    [Fact]
    public void ReverseString_PreservesCombiningCharacters()
    {
        Assert.Equal("BA\u030A", TextUtils.ReverseString("A\u030AB"));
    }

    [Fact]
    public void ReverseString_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => TextUtils.ReverseString(null!));
    }

    [Theory]
    [InlineData("No 'x' in Nixon", true)]
    [InlineData("hello", false)]
    [InlineData("", true)]
    public void IsPalindrome_IgnoresCaseAndNonAlphanumericCharacters(string text, bool expected)
    {
        Assert.Equal(expected, TextUtils.IsPalindrome(text));
    }

    [Fact]
    public void IsPalindrome_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => TextUtils.IsPalindrome(null!));
    }

    [Fact]
    public void WordFrequency_CountsWordsIgnoringCaseAndPunctuation()
    {
        Dictionary<string, int> result = TextUtils.WordFrequency("Hello, world! hello.");

        Assert.Equal(2, result["hello"]);
        Assert.Equal(1, result["world"]);
        Assert.Equal(new[] { "hello", "world" }, result.Keys);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void WordFrequency_EmptyOrNullInput_ReturnsEmptyDictionary(string? sentence)
    {
        Assert.Empty(TextUtils.WordFrequency(sentence!));
    }
}
