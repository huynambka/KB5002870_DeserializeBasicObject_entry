using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class ExportQuerySuggestionPhrasesHelper
{
	private const string DotTxtExtension = ".TXT";

	private RankingManager ranking;

	public ExportQuerySuggestionPhrasesHelper(RankingManager rankingManager)
	{
		ranking = rankingManager;
	}

	public void DoExport(HttpRequest request, HttpResponse response)
	{
		string text = request.QueryString["type"];
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentNullException("type");
		}
		LanguageResourceType languageResourceType;
		if (text == "alwayssuggest")
		{
			languageResourceType = LanguageResourceType.QuerySuggestionAlwaysSuggest;
		}
		else
		{
			if (!(text == "blocklist"))
			{
				throw new ArgumentException("type");
			}
			languageResourceType = LanguageResourceType.QuerySuggestionBlockList;
		}
		if (languageResourceType == LanguageResourceType.QuerySuggestionBlockList)
		{
			text = string.Empty;
		}
		string text2 = request.QueryString["lang"];
		if (string.IsNullOrEmpty(text2))
		{
			throw new ArgumentNullException("lang");
		}
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		try
		{
			currentCulture = new CultureInfo(text2);
		}
		catch (Exception)
		{
			throw new ArgumentException(text2);
		}
		LanguageResourcePhraseList languageResourcePhraseList = null;
		switch (languageResourceType)
		{
		case LanguageResourceType.QuerySuggestionBlockList:
			languageResourcePhraseList = ranking.LanguageResources[currentCulture.LCID].QuerySuggestionsBlockList;
			break;
		case LanguageResourceType.QuerySuggestionAlwaysSuggest:
			languageResourcePhraseList = ranking.LanguageResources[currentCulture.LCID].QuerySuggestionsAlwaysSuggestList;
			break;
		}
		response.ClearHeaders();
		response.ClearContent();
		string text3 = "QuerySuggestions_" + text + ".TXT";
		response.AddHeader("Content-Disposition", "attachment; filename=" + text3);
		response.ContentType = "text/xml";
		StreamWriter streamWriter = new StreamWriter(response.OutputStream, Encoding.UTF8);
		foreach (LanguageResourcePhrase item in languageResourcePhraseList)
		{
			streamWriter.WriteLine(item.Phrase);
		}
		streamWriter.Flush();
		response.End();
	}
}
