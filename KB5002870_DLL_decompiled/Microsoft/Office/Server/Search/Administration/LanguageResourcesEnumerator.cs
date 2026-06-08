using System.Collections;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class LanguageResourcesEnumerator : IEnumerator
{
	private LanguageResourcesCollection _languageResources;

	private CultureInfo[] _cultures;

	private LanguageResource _current;

	private int _cultureIndex;

	object IEnumerator.Current => _current;

	public LanguageResource Current => _current;

	public LanguageResourcesEnumerator(LanguageResourcesCollection languageResources)
	{
		_languageResources = languageResources;
		Reset();
	}

	public bool MoveNext()
	{
		_cultureIndex++;
		if (_cultureIndex >= _cultures.Length)
		{
			return false;
		}
		_current = _languageResources[_cultures[_cultureIndex].LCID];
		return true;
	}

	public void Reset()
	{
		_current = null;
		_cultures = _languageResources.GetCultures();
		_cultureIndex = -1;
	}
}
