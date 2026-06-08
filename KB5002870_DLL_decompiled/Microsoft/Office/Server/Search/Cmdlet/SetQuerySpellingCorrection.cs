using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchQuerySpellingCorrection")]
internal sealed class SetQuerySpellingCorrection : SPSetCmdletBase<QuerySpellingCorrectionProperties>
{
	private SearchServiceApplication _searchApp;

	[Parameter(Mandatory = true)]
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

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public QuerySpellingCorrectionPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public bool? ContentAlignmentEnabled { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaxDictionarySize { get; set; }

	[Parameter(Mandatory = false)]
	public bool? DiacriticsInSuggestionsEnabled { get; set; }

	[Parameter(Mandatory = false)]
	public int? TermFrequencyThreshold { get; set; }

	[Parameter(Mandatory = false)]
	public bool? SecurityTrimmingEnabled { get; set; }

	[Parameter(Mandatory = false)]
	public SpellingDictionaryType? SpellingDictionary { get; set; }

	[Parameter(Mandatory = false)]
	public TimeSpan? MaxProcessingTime { get; set; }

	protected override void InternalValidate()
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		if (SearchApplication == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo((LocStringId)2056, CultureInfo.InvariantCulture));
		}
		_searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<QuerySpellingCorrectionProperties>)Identity).Read();
		}
		((Cmdlet)this).WriteVerbose(string.Format(CultureInfo.InvariantCulture, "Got data object: {0}", new object[1] { base.DataObject }));
		if (base.DataObject == null)
		{
			base.DataObject = new QuerySpellingCorrectionProperties(_searchApp);
			if (base.DataObject.FailedToRetrieve)
			{
				((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo((LocStringId)2003, CultureInfo.CurrentCulture)), (ErrorCategory)21, (object)this);
			}
			((Cmdlet)this).WriteVerbose(string.Format(CultureInfo.InvariantCulture, "Data object is null, acquired instance: {0}", new object[1] { base.DataObject }));
		}
		LinguisticComponentsStatusProperties val = new LinguisticComponentsStatusProperties(_searchApp);
		if (val.FailedToRetrieve)
		{
			((Cmdlet)this).WriteWarning(StringResourceManager.GetStringWithCultureInfo((LocStringId)2002, CultureInfo.CurrentCulture));
		}
		else if (!val.QuerySpellingEnabled)
		{
			((Cmdlet)this).WriteWarning(StringResourceManager.GetStringWithCultureInfo((LocStringId)2058, CultureInfo.InvariantCulture));
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		if (ContentAlignmentEnabled.HasValue)
		{
			base.DataObject.ContentAlignmentEnabled = ContentAlignmentEnabled.Value;
		}
		if (MaxDictionarySize.HasValue)
		{
			base.DataObject.MaxDictionarySize = MaxDictionarySize.Value;
		}
		if (DiacriticsInSuggestionsEnabled.HasValue)
		{
			base.DataObject.DiacriticsInSuggestionsEnabled = DiacriticsInSuggestionsEnabled.Value;
		}
		if (TermFrequencyThreshold.HasValue)
		{
			base.DataObject.TermFrequencyThreshold = TermFrequencyThreshold.Value;
		}
		if (SecurityTrimmingEnabled.HasValue)
		{
			base.DataObject.SecurityTrimmingEnabled = SecurityTrimmingEnabled.Value;
		}
		if (SpellingDictionary.HasValue)
		{
			base.DataObject.SpellingDictionary = SpellingDictionary.Value;
		}
		if (MaxProcessingTime.HasValue)
		{
			base.DataObject.MaxProcessingTime = MaxProcessingTime.Value;
		}
		((Cmdlet)this).WriteVerbose(string.Format(CultureInfo.InvariantCulture, "UpdateDataObject called on: {0}", new object[1] { base.DataObject }));
		try
		{
			base.DataObject.UpdateProperties(true, true);
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo((LocStringId)2057, CultureInfo.InvariantCulture), new object[1] { ex }));
		}
	}
}
