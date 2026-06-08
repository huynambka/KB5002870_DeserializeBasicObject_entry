using System;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSiteHealthNonrepairableRule : SPSiteHealthRule
{
	protected SPSiteHealthNonrepairableRule(SPSite spSite, IXPathNavigable metadata, Guid id, string name, string helpKey)
		: base(spSite, metadata, id, name, helpKey)
	{
	}
}
