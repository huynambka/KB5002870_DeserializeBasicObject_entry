using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchLanguageResourcePhrase")]
internal sealed class GetSearchLanguageResourcePhrase : SPGetCmdletBase<LanguageResourcePhrase>
{
	private SearchServiceApplication searchApp;

	private CultureInfo culture;

	[Parameter(Mandatory = false, Position = 0)]
	public LanguageResourcePhrasePipeBind Identity
	{
		get
		{
			return (LanguageResourcePhrasePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public LanguageResourceType? Type
	{
		get
		{
			return (LanguageResourceType?)((SPCmdlet)this).Fields["Type"];
		}
		set
		{
			((SPCmdlet)this).Fields["Type"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Language
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Language"];
		}
		set
		{
			((SPCmdlet)this).Fields["Language"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Mapping
	{
		get
		{
			if (((SPCmdlet)this).Fields["Mapping"] == null)
			{
				return string.Empty;
			}
			return (string)((SPCmdlet)this).Fields["Mapping"];
		}
		set
		{
			((SPCmdlet)this).Fields["Mapping"] = value;
		}
	}

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	[Parameter(Mandatory = false)]
	public Guid SourceId
	{
		get
		{
			if (((SPCmdlet)this).Fields["SourceId"] == null)
			{
				return Guid.Empty;
			}
			return (Guid)((SPCmdlet)this).Fields["SourceId"];
		}
		set
		{
			((SPCmdlet)this).Fields["SourceId"] = value;
		}
	}

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (!string.IsNullOrEmpty(Language))
		{
			culture = new CultureInfo(Language);
		}
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication, Type, Mapping, Language, Owner, SourceId);
		}
	}

	protected override IEnumerable<LanguageResourcePhrase> RetrieveDataObjects()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (base.DataObject != null)
		{
			return (IEnumerable<LanguageResourcePhrase>)(object)new LanguageResourcePhrase[1] { base.DataObject };
		}
		Ranking val = new Ranking(searchApp, (RankingFilter)0, Owner);
		List<LanguageResourcePhrase> list = new List<LanguageResourcePhrase>();
		if (culture == null)
		{
			foreach (LanguageResource languageResource in ((RankingManager)val).LanguageResources)
			{
				LanguageResource language = languageResource;
				GetPhrasesForLanguage(language, SourceId, list);
			}
		}
		else
		{
			GetPhrasesForLanguage(((RankingManager)val).LanguageResources[culture.LCID], SourceId, list);
		}
		return list;
	}

	private static void GetPhrasesFromList(LanguageResourcePhraseList phraseList, Guid sourceId, List<LanguageResourcePhrase> phrases)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (LanguageResourcePhrase phrase in phraseList)
		{
			LanguageResourcePhrase val = phrase;
			if (val.Key.SourceId == sourceId)
			{
				phrases.Add(val);
			}
		}
	}

	private void GetPhrasesForLanguage(LanguageResource language, Guid sourceId, List<LanguageResourcePhrase> phrases)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected I4, but got Unknown
		if (Type.HasValue)
		{
			LanguageResourceType value = Type.Value;
			switch (value - 1)
			{
			case 0:
				GetPhrasesFromList(language.QuerySuggestionsBlockList, sourceId, phrases);
				break;
			case 1:
				GetPhrasesFromList(language.QuerySuggestionsAlwaysSuggestList, sourceId, phrases);
				break;
			case 2:
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)2052));
			case 7:
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)2053));
			case 4:
				GetPhrasesFromList(language.NicknameList, sourceId, phrases);
				break;
			case 5:
				GetPhrasesFromList(language.LastNameMapList, sourceId, phrases);
				break;
			case 6:
				GetPhrasesFromList(language.FirstNameMapList, sourceId, phrases);
				break;
			case 8:
				GetPhrasesFromList(language.CharacterMapList, sourceId, phrases);
				break;
			case 9:
				GetPhrasesFromList(language.QuerySuggestionsSubstitutions, sourceId, phrases);
				break;
			case 3:
				break;
			}
		}
		else
		{
			GetPhrasesFromList(language.QuerySuggestionsBlockList, sourceId, phrases);
			GetPhrasesFromList(language.QuerySuggestionsAlwaysSuggestList, sourceId, phrases);
			GetPhrasesFromList(language.NicknameList, sourceId, phrases);
			GetPhrasesFromList(language.QuerySuggestionsSubstitutions, sourceId, phrases);
		}
	}
}
