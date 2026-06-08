using System.Collections;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PhrasesEnumerator : IEnumerator
{
	private LanguageResourcePhraseList _phrases;

	private LanguageResourcePhrase _current;

	private int _currentIndex;

	private PhraseKey[] _phraseKeys;

	object IEnumerator.Current => _current;

	public LanguageResourcePhrase Current => _current;

	public PhrasesEnumerator(LanguageResourcePhraseList phrases)
	{
		_phrases = phrases;
		Reset();
	}

	public bool MoveNext()
	{
		do
		{
			_currentIndex++;
			if (_currentIndex >= _phraseKeys.Length)
			{
				return false;
			}
		}
		while (!_phrases.TryGetPhrase(_phraseKeys[_currentIndex], out _current));
		return true;
	}

	public void Reset()
	{
		_current = null;
		_currentIndex = -1;
		_phraseKeys = _phrases.GetPhraseKeys();
	}
}
