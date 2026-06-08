using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002382 RID: 9090
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPGridViewRowAttributeValue : Control
	{
		// Token: 0x17006A31 RID: 27185
		// (get) Token: 0x060163DD RID: 91101 RVA: 0x0088583D File Offset: 0x00883A3D
		// (set) Token: 0x060163DE RID: 91102 RVA: 0x00885854 File Offset: 0x00883A54
		public string Name
		{
			get
			{
				return this.ViewState["Name"] as string;
			}
			set
			{
				this.ViewState["Name"] = value;
			}
		}

		// Token: 0x17006A32 RID: 27186
		// (get) Token: 0x060163DF RID: 91103 RVA: 0x00885867 File Offset: 0x00883A67
		// (set) Token: 0x060163E0 RID: 91104 RVA: 0x0088587E File Offset: 0x00883A7E
		public string Value
		{
			get
			{
				return this.ViewState["Value"] as string;
			}
			set
			{
				this.ViewState["Value"] = value;
			}
		}
	}
}
