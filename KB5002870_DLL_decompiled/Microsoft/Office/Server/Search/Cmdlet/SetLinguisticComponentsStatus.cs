using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchLinguisticComponentsStatus")]
internal sealed class SetLinguisticComponentsStatus : SPSetCmdletBase<LinguisticComponentsStatusProperties>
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
	public LinguisticComponentsStatusPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public bool? ThesaurusEnabled { get; set; }

	[Parameter(Mandatory = false)]
	public bool? StemmingEnabled { get; set; }

	[Parameter(Mandatory = false)]
	public bool? QuerySpellingEnabled { get; set; }

	[Parameter(Mandatory = false)]
	public bool? EntityExtractionEnabled { get; set; }

	[Parameter(Mandatory = false)]
	public bool? AllEnabled { get; set; }

	protected override void InternalValidate()
	{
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
			base.DataObject = ((SPCmdletPipeBind<LinguisticComponentsStatusProperties>)Identity).Read();
		}
		((Cmdlet)this).WriteVerbose(string.Format(CultureInfo.InvariantCulture, "Got data object: {0}", new object[1] { base.DataObject }));
		if (base.DataObject == null)
		{
			base.DataObject = new LinguisticComponentsStatusProperties(_searchApp);
			if (base.DataObject.FailedToRetrieve)
			{
				((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo((LocStringId)2002, CultureInfo.CurrentCulture)), (ErrorCategory)21, (object)this);
			}
			((Cmdlet)this).WriteVerbose(string.Format(CultureInfo.InvariantCulture, "Data object is null, acquired instance: {0}", new object[1] { base.DataObject }));
		}
	}

	protected override void UpdateDataObject()
	{
		if (ThesaurusEnabled.HasValue)
		{
			base.DataObject.ThesaurusEnabled = ThesaurusEnabled.Value;
		}
		if (StemmingEnabled.HasValue)
		{
			base.DataObject.StemmingEnabled = StemmingEnabled.Value;
		}
		if (QuerySpellingEnabled.HasValue)
		{
			base.DataObject.QuerySpellingEnabled = QuerySpellingEnabled.Value;
		}
		if (EntityExtractionEnabled.HasValue)
		{
			base.DataObject.EntityExtractionEnabled = EntityExtractionEnabled.Value;
		}
		if (AllEnabled.HasValue)
		{
			base.DataObject.ThesaurusEnabled = AllEnabled.Value;
			base.DataObject.StemmingEnabled = AllEnabled.Value;
			base.DataObject.QuerySpellingEnabled = AllEnabled.Value;
			base.DataObject.EntityExtractionEnabled = AllEnabled.Value;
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
