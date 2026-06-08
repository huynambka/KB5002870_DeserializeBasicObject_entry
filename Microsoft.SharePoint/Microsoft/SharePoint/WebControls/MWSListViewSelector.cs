using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002374 RID: 9076
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MWSListViewSelector : ListViewSelector
	{
		// Token: 0x170069EF RID: 27119
		// (get) Token: 0x06016328 RID: 90920 RVA: 0x00882186 File Offset: 0x00880386
		protected override string DefaultTemplateName
		{
			get
			{
				return "MWSViewSelector";
			}
		}
	}
}
