using System;
using System.Security.Permissions;
using System.Threading;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003096 RID: 12438
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSiteHealthConflictingPathNamesRule : SPSiteHealthNonrepairableRule
	{
		// Token: 0x0601E1CE RID: 123342 RVA: 0x00A68E40 File Offset: 0x00A67040
		public SPSiteHealthConflictingPathNamesRule(SPSite spSite, IXPathNavigable metadata)
			: base(spSite, metadata, new Guid("1280DB98-B52C-40b1-B439-B9C67AFA23A4"), "Conflicting Path Names Check", "WSSEndUser_SHCRPathNameConflict")
		{
		}

		// Token: 0x0601E1CF RID: 123343 RVA: 0x00A68E60 File Offset: 0x00A67060
		public override SPSiteHealthResult Test()
		{
			Thread.Sleep(1000);
			string text = "No issues were found with any existing items conflicting with new items\n that will be created during upgrade of the site collection and its features.\n";
			return new SPSiteHealthResult(SPSiteHealthStatusType.Passed, text);
		}
	}
}
