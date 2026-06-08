using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchResultItemType", SupportsShouldProcess = true, DefaultParameterSetName = "New")]
internal sealed class NewResultItemType : SPNewCmdletBase<ResultItemType>
{
	private ISearchSiteAdministrationServiceApplication searchApp;

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchServiceApplicationProxyPipeBind SearchApplicationProxy { get; set; }

	[Alias(new string[] { "n" })]
	[Parameter(Mandatory = false, Position = 1, ParameterSetName = "Copy")]
	[Parameter(Mandatory = true, Position = 1, ParameterSetName = "New")]
	public string Name { get; set; }

	[Alias(new string[] { "rule" })]
	[Parameter(Mandatory = false, Position = 2, ParameterSetName = "Copy")]
	[Parameter(Mandatory = true, Position = 2, ParameterSetName = "New")]
	public PropertyRuleCollection Rules { get; set; }

	[Alias(new string[] { "priority" })]
	[Parameter(Mandatory = false, Position = 3)]
	public int RulePriority { get; set; }

	[Alias(new string[] { "dp" })]
	[Parameter(Mandatory = false, Position = 4)]
	public string DisplayProperties { get; set; }

	[Alias(new string[] { "sid" })]
	[Parameter(Mandatory = false, Position = 5)]
	public Guid? SourceID { get; set; }

	[Alias(new string[] { "url" })]
	[Parameter(Mandatory = false, Position = 6, ParameterSetName = "Copy")]
	[Parameter(Mandatory = true, Position = 6, ParameterSetName = "New")]
	public string DisplayTemplateUrl { get; set; }

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	[Alias(new string[] { "copy" })]
	[Parameter(Mandatory = true, ParameterSetName = "Copy")]
	public ResultItemTypePipeBind ExistingResultItemType { get; set; }

	[Alias(new string[] { "eo" })]
	[Parameter(Mandatory = true, ParameterSetName = "Copy")]
	public SearchObjectOwner ExistingResultItemTypeOwner { get; set; }

	[Alias(new string[] { "opt" })]
	[Parameter(Mandatory = false)]
	public bool? OptimizeForFrequentUse { get; set; }

	protected override void InternalValidate()
	{
		if (SearchApplicationProxy != null)
		{
			searchApp = (ISearchSiteAdministrationServiceApplication)(object)((SPCmdletPipeBind<SearchServiceApplicationProxy>)SearchApplicationProxy).Read();
		}
		else if (SearchApplication != null)
		{
			searchApp = (ISearchSiteAdministrationServiceApplication)(object)((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		}
	}

	protected override ResultItemType CreateDataObject()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		if (searchApp == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		ResultItemTypeManager val = new ResultItemTypeManager(searchApp);
		string parameterSetName;
		ResultItemType val3;
		if ((parameterSetName = ((PSCmdlet)this).ParameterSetName) != null && parameterSetName == "Copy")
		{
			ResultItemType val2 = ExistingResultItemType.Read(searchApp, ExistingResultItemTypeOwner);
			val3 = new ResultItemType(val2, Owner);
			if (!string.IsNullOrEmpty(Name))
			{
				val3.Name = Name;
			}
			if (Rules != null)
			{
				val3.Rules = Rules;
			}
			if (RulePriority != 0)
			{
				val3.RulePriority = RulePriority;
			}
			if (!string.IsNullOrEmpty(DisplayProperties))
			{
				val3.DisplayProperties = DisplayProperties;
			}
			if (SourceID.HasValue)
			{
				val3.SourceID = SourceID.Value;
			}
			if (!string.IsNullOrEmpty(DisplayTemplateUrl))
			{
				val3.DisplayTemplateUrl = DisplayTemplateUrl;
			}
			if (OptimizeForFrequentUse.HasValue)
			{
				val3.OptimizeForFrequentUse = OptimizeForFrequentUse ?? false;
			}
		}
		else
		{
			val3 = new ResultItemType(Owner);
			val3.Name = Name;
			val3.Rules = Rules;
			if (RulePriority != 0)
			{
				val3.RulePriority = RulePriority;
			}
			val3.DisplayProperties = DisplayProperties;
			val3.DisplayTemplateUrl = DisplayTemplateUrl;
			val3.SourceID = ((!SourceID.HasValue) ? Guid.Empty : SourceID.Value);
			val3.OptimizeForFrequentUse = OptimizeForFrequentUse ?? false;
		}
		return val.AddResultItemType(val3);
	}
}
