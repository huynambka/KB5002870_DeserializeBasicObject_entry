using System;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003093 RID: 12435
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPSiteHealthNonrepairableRule : SPSiteHealthRule
	{
		// Token: 0x0601E1C5 RID: 123333 RVA: 0x00A68BDD File Offset: 0x00A66DDD
		protected SPSiteHealthNonrepairableRule(SPSite spSite, IXPathNavigable metadata, Guid id, string name, string helpKey)
			: base(spSite, metadata, id, name, helpKey)
		{
		}
	}
}
