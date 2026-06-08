using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM;

internal interface IQueryLanguageResources : IDisposable
{
	List<LanguageResourcePhrase> GetLanguagePhrases(RankingManager ranking, LanguageResourceType type, CultureInfo culture, RankingFilter rankingFilter);

	List<int> GetLanguageResources(RankingManager ranking);

	void AddLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase);

	void RemoveLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase);
}
