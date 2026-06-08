using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class LanguageResourcePhrasePipeBind : SPCmdletPipeBind<LanguageResourcePhrase>
{
	private string name;

	private LanguageResourcePhrase pipedObject;

	public LanguageResourcePhrasePipeBind(string stringValue)
	{
		name = stringValue;
	}

	public LanguageResourcePhrasePipeBind(LanguageResourcePhrase inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(LanguageResourcePhrase phrase)
	{
		name = phrase.Phrase;
		pipedObject = phrase;
	}

	public override LanguageResourcePhrase Read()
	{
		return pipedObject;
	}

	public LanguageResourcePhrase Read(SearchServiceApplicationPipeBind searchAppPipeBind, LanguageResourceType? type, string mapping, string language, SearchObjectOwner owner, Guid sourceId)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected I4, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		if (string.IsNullOrEmpty(language))
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2103));
		}
		if (!type.HasValue)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2105));
		}
		if (mapping == null)
		{
			mapping = string.Empty;
		}
		PhraseKey val2 = new PhraseKey(owner.SPSiteSubscriptionId, owner.SPSiteId, owner.SPWebId, sourceId, name, mapping);
		CultureInfo cultureInfo = new CultureInfo(language);
		Ranking val3 = new Ranking(val, (RankingFilter)0, owner);
		LanguageResourceType value = type.Value;
		return (LanguageResourcePhrase)((value - 1) switch
		{
			0 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].QuerySuggestionsBlockList[val2], 
			1 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].QuerySuggestionsAlwaysSuggestList[val2], 
			2 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].SpellingSuggestionsBlockList[val2], 
			7 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].SpellingSuggestionsAlwaysSuggestList[val2], 
			4 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].NicknameList[val2], 
			5 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].LastNameMapList[val2], 
			6 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].FirstNameMapList[val2], 
			8 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].CharacterMapList[val2], 
			9 => ((RankingManager)val3).LanguageResources[cultureInfo.LCID].QuerySuggestionsSubstitutions[val2], 
			_ => throw new KeyNotFoundException(), 
		});
	}
}
