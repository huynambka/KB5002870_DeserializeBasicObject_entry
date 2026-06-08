using System;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
public class DefaultQueryProperties
{
	public int culture;

	public int uiLanguage;

	public int summaryLength;

	public int desiredSnippetLength;

	public bool enableStemming;

	public bool enablePhonetic;

	public bool enableNicknames;

	public bool trimDuplicates;

	public bool bypassResultTypes;

	public bool enableInterleaving;

	public bool enableQueryRules;

	public bool processBestBets;

	public bool enableOrderingHitHighlightedProperty;

	public int hitHighlightedMultivaluePropertyLimit;

	public bool processPersonalFavorites;
}
