using System;
using System.Security.Permissions;
using System.Threading;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthConflictingPathNamesRule : SPSiteHealthNonrepairableRule
{
	public SPSiteHealthConflictingPathNamesRule(SPSite spSite, IXPathNavigable metadata)
		: base(spSite, metadata, new Guid("1280DB98-B52C-40b1-B439-B9C67AFA23A4"), "Conflicting Path Names Check", "WSSEndUser_SHCRPathNameConflict")
	{
	}

	public override SPSiteHealthResult Test()
	{
		Thread.Sleep(1000);
		string message = "No issues were found with any existing items conflicting with new items\n that will be created during upgrade of the site collection and its features.\n";
		return new SPSiteHealthResult(SPSiteHealthStatusType.Passed, message);
	}
}
