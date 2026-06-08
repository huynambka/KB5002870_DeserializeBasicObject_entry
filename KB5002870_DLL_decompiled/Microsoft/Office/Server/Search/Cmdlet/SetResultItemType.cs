using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchResultItemType", SupportsShouldProcess = true)]
internal sealed class SetResultItemType : SPSetCmdletBase<ResultItemType>
{
	private ISearchSiteAdministrationServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ResultItemTypePipeBind Identity
	{
		get
		{
			return (ResultItemTypePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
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

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchServiceApplicationProxyPipeBind SearchApplicationProxy { get; set; }

	[Alias(new string[] { "n" })]
	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Name"];
		}
		set
		{
			((SPCmdlet)this).Fields["Name"] = value;
		}
	}

	[Alias(new string[] { "rule" })]
	[Parameter(Mandatory = false)]
	public PropertyRuleCollection Rules
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (PropertyRuleCollection)((SPCmdlet)this).Fields["PropertyRules"];
		}
		set
		{
			((SPCmdlet)this).Fields["PropertyRules"] = value;
		}
	}

	[Alias(new string[] { "priority" })]
	[Parameter(Mandatory = false)]
	public int? RulePriority
	{
		get
		{
			return (int?)((SPCmdlet)this).Fields["RulePriority"];
		}
		set
		{
			((SPCmdlet)this).Fields["RulePriority"] = value;
		}
	}

	[Alias(new string[] { "dp" })]
	[Parameter(Mandatory = false)]
	public string DisplayProperties
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DisplayProperties"];
		}
		set
		{
			((SPCmdlet)this).Fields["DisplayProperties"] = value;
		}
	}

	[Alias(new string[] { "sid" })]
	[Parameter(Mandatory = false)]
	public Guid? SourceID
	{
		get
		{
			return (Guid?)((SPCmdlet)this).Fields["SourceID"];
		}
		set
		{
			((SPCmdlet)this).Fields["SourceID"] = value;
		}
	}

	[Alias(new string[] { "url" })]
	[Parameter(Mandatory = false)]
	public string DisplayTemplateUrl
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DisplayTemplateUrl"];
		}
		set
		{
			((SPCmdlet)this).Fields["DisplayTemplateUrl"] = value;
		}
	}

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SearchObjectOwner)((SPCmdlet)this).Fields["Owner"];
		}
		set
		{
			((SPCmdlet)this).Fields["Owner"] = value;
		}
	}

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
		base.DataObject = Identity.Read(searchApp, Owner);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		if (searchApp == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(Name))
		{
			base.DataObject.Name = Name;
			flag = true;
		}
		if (Rules != null)
		{
			base.DataObject.Rules = Rules;
			flag = true;
		}
		if (RulePriority.HasValue)
		{
			base.DataObject.RulePriority = RulePriority.Value;
			flag = true;
		}
		if (!string.IsNullOrEmpty(DisplayProperties))
		{
			base.DataObject.DisplayProperties = DisplayProperties;
			flag = true;
		}
		if (!string.IsNullOrEmpty(DisplayTemplateUrl))
		{
			base.DataObject.DisplayTemplateUrl = DisplayTemplateUrl;
			flag = true;
		}
		if (SourceID.HasValue)
		{
			base.DataObject.SourceID = SourceID.Value;
			flag = true;
		}
		if (OptimizeForFrequentUse.HasValue)
		{
			base.DataObject.OptimizeForFrequentUse = OptimizeForFrequentUse ?? false;
			flag = true;
		}
		if (flag)
		{
			ResultItemTypeManager val = new ResultItemTypeManager(searchApp);
			val.UpdateResultItemType(base.DataObject);
		}
	}
}
