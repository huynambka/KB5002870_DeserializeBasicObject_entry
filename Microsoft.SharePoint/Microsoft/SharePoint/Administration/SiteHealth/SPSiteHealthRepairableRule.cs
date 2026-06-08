using System;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003094 RID: 12436
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPSiteHealthRepairableRule : SPSiteHealthRule
	{
		// Token: 0x0601E1C6 RID: 123334
		public abstract SPSiteHealthResult Test(bool repair);

		// Token: 0x0601E1C7 RID: 123335 RVA: 0x00A68BEC File Offset: 0x00A66DEC
		public override SPSiteHealthResult Test()
		{
			return this.Test(false);
		}

		// Token: 0x0601E1C8 RID: 123336 RVA: 0x00A68BF5 File Offset: 0x00A66DF5
		protected SPSiteHealthRepairableRule(SPSite spSite, IXPathNavigable metadata, Guid id, string name, string helpKey)
			: base(spSite, metadata, id, name, helpKey)
		{
		}
	}
}
