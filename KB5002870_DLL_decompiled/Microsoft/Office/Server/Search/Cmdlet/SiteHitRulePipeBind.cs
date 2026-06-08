using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SiteHitRulePipeBind : SPCmdletPipeBind<SiteHitRule>
{
	private string name;

	private SiteHitRule pipedObject;

	public SiteHitRulePipeBind(string stringValue)
	{
		name = stringValue;
	}

	public SiteHitRulePipeBind(SiteHitRule inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SiteHitRule siteHitRule)
	{
		name = siteHitRule.Site;
		pipedObject = siteHitRule;
	}

	public override SiteHitRule Read()
	{
		return pipedObject;
	}

	public SiteHitRule Read(SearchServicePipeBind searchServicePipeBind)
	{
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchService val;
		if (searchServicePipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchService>)searchServicePipeBind).Read();
		}
		else
		{
			SPFarm val2 = DataUtility.ResolveFarm();
			val = SearchService.GetService(val2);
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1348));
		}
		return val.SiteHitRules[name];
	}
}
