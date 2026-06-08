using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002C9F RID: 11423
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class HtcMenuItemCollection : CollectionBase
	{
		// Token: 0x0601BBBB RID: 113595 RVA: 0x0096E555 File Offset: 0x0096C755
		public void Add(HtcMenuItem NewMenuItem)
		{
			if (NewMenuItem == null)
			{
				throw new ArgumentNullException();
			}
			base.List.Add(NewMenuItem);
		}

		// Token: 0x0601BBBC RID: 113596 RVA: 0x0096E56D File Offset: 0x0096C76D
		public HtcMenuItem Item(int Index)
		{
			return base.List[Index] as HtcMenuItem;
		}
	}
}
