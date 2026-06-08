namespace Microsoft.SharePoint.Publishing;

public struct SpellCheckResults
{
	public SpellCheckErrorCode errorCode;

	public int detectedLanguage;

	public SpellingErrors[] spellingErrors;

	public SpellingSuggestions[] spellingSuggestions;
}
