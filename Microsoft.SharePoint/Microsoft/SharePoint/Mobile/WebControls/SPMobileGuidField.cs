using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200255D RID: 9565
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileGuidField : SPMobileBaseFieldControl
	{
		// Token: 0x1700708C RID: 28812
		// (get) Token: 0x0601776B RID: 96107 RVA: 0x008F18B3 File Offset: 0x008EFAB3
		public SPFieldGuid GuidField
		{
			get
			{
				return this.Field as SPFieldGuid;
			}
		}

		// Token: 0x1700708D RID: 28813
		// (get) Token: 0x0601776C RID: 96108 RVA: 0x008F18C0 File Offset: 0x008EFAC0
		public override bool SPReadOnly
		{
			get
			{
				return true;
			}
		}
	}
}
