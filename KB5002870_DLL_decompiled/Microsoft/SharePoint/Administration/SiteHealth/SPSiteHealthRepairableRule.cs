using System;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSiteHealthRepairableRule : SPSiteHealthRule
{
	public abstract SPSiteHealthResult Test(bool repair);

	public override SPSiteHealthResult Test()
	{
		return Test(repair: false);
	}

	protected SPSiteHealthRepairableRule(SPSite spSite, IXPathNavigable metadata, Guid id, string name, string helpKey)
		: base(spSite, metadata, id, name, helpKey)
	{
	}
}
