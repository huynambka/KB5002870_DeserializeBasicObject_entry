using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchLanguageResourcePhrase", SupportsShouldProcess = true)]
internal sealed class NewSearchLanguageResourcePhrase : SPNewCmdletBase<LanguageResourcePhrase>
{
	private SearchServiceApplication searchApp;

	private string mapping = string.Empty;

	private Guid _sourceId = Guid.Empty;

	[Parameter(Mandatory = true, Position = 0)]
	public string Name { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Parameter(Mandatory = true)]
	public LanguageResourceType? Type { get; set; }

	[Parameter(Mandatory = true)]
	public string Language { get; set; }

	[Parameter(Mandatory = false)]
	public string Mapping
	{
		get
		{
			return mapping;
		}
		set
		{
			mapping = value.Trim();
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
			return _sourceId;
		}
		set
		{
			_sourceId = value;
		}
	}

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override LanguageResourcePhrase CreateDataObject()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected I4, but got Unknown
		Ranking val = new Ranking(searchApp, (RankingFilter)0, Owner);
		CultureInfo cultureInfo = new CultureInfo(Language);
		LanguageResourceType value = Type.Value;
		LanguageResourcePhraseList val2 = null;
		LanguageResourceType val3 = value;
		switch (val3 - 1)
		{
		case 0:
			val2 = ((RankingManager)val).LanguageResources[cultureInfo.LCID].QuerySuggestionsBlockList;
			break;
		case 1:
			val2 = ((RankingManager)val).LanguageResources[cultureInfo.LCID].QuerySuggestionsAlwaysSuggestList;
			break;
		case 2:
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2052));
		case 7:
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2053));
		case 4:
			val2 = ((RankingManager)val).LanguageResources[cultureInfo.LCID].NicknameList;
			break;
		case 5:
			val2 = ((RankingManager)val).LanguageResources[cultureInfo.LCID].LastNameMapList;
			break;
		case 6:
			val2 = ((RankingManager)val).LanguageResources[cultureInfo.LCID].FirstNameMapList;
			break;
		case 8:
			val2 = ((RankingManager)val).LanguageResources[cultureInfo.LCID].CharacterMapList;
			break;
		case 9:
			val2 = ((RankingManager)val).LanguageResources[cultureInfo.LCID].QuerySuggestionsSubstitutions;
			break;
		}
		LanguageResourcePhrase val4 = val2.AddPhrase(_sourceId, Name, Mapping);
		if (val4 == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)6453));
		}
		return val4;
	}
}
