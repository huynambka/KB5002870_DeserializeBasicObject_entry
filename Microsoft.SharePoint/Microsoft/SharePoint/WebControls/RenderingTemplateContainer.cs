using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002333 RID: 9011
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class RenderingTemplateContainer : Control, IDataItemContainer, INamingContainer
	{
		// Token: 0x1700696D RID: 26989
		// (get) Token: 0x060161B9 RID: 90553 RVA: 0x00875621 File Offset: 0x00873821
		public object DataItem
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return null;
			}
		}

		// Token: 0x1700696E RID: 26990
		// (get) Token: 0x060161BA RID: 90554 RVA: 0x00875624 File Offset: 0x00873824
		public int DataItemIndex
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700696F RID: 26991
		// (get) Token: 0x060161BB RID: 90555 RVA: 0x00875627 File Offset: 0x00873827
		public int DisplayIndex
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return 0;
			}
		}
	}
}
