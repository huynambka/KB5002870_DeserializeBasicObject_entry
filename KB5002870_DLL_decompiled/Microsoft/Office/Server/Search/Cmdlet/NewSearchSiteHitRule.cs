using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchSiteHitRule", SupportsShouldProcess = true)]
internal sealed class NewSearchSiteHitRule : SPNewCmdletBase<SiteHitRule>
{
	private SearchService searchService;

	[Parameter(Mandatory = true, Position = 0)]
	public string Name { get; set; }

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchServicePipeBind SearchService { get; set; }

	[Parameter(Mandatory = true)]
	public string HitRate { get; set; }

	[Parameter(Mandatory = true)]
	public string Behavior { get; set; }

	protected override void InternalValidate()
	{
		if (SearchService != null)
		{
			searchService = ((SPCmdletPipeBind<SearchService>)SearchService).Read();
			return;
		}
		SPFarm val = DataUtility.ResolveFarm();
		searchService = SearchService.GetService(val);
	}

	protected override SiteHitRule CreateDataObject()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		SiteHitRuleBehavior val = (SiteHitRuleBehavior)Enum.Parse(typeof(SiteHitRuleBehavior), Behavior);
		return searchService.SiteHitRules.Create(Name, Convert.ToInt32(HitRate), val);
	}
}
