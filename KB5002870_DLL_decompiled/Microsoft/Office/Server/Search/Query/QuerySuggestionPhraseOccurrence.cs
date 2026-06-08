namespace Microsoft.Office.Server.Search.Query;

internal class QuerySuggestionPhraseOccurrence
{
	private QuerySuggestionLangResPhrase _phrase;

	private int _iOccurrence;

	private int _iLength;

	public QuerySuggestionLangResPhrase Phrase => _phrase;

	public int Occurrence => _iOccurrence;

	public int Length => _iLength;

	public QuerySuggestionPhraseOccurrence(QuerySuggestionLangResPhrase phrase, int iOccurrence, int iLength)
	{
		_phrase = phrase;
		_iOccurrence = iOccurrence;
		_iLength = iLength;
	}
}
