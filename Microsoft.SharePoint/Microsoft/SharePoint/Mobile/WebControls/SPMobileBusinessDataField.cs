using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200255E RID: 9566
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileBusinessDataField : SPMobileBaseFieldControl
	{
		// Token: 0x1700708E RID: 28814
		// (get) Token: 0x0601776E RID: 96110 RVA: 0x008F18CB File Offset: 0x008EFACB
		public SPBusinessDataField BusinessDataField
		{
			get
			{
				return this.Field as SPBusinessDataField;
			}
		}

		// Token: 0x1700708F RID: 28815
		// (get) Token: 0x0601776F RID: 96111 RVA: 0x008F18D8 File Offset: 0x008EFAD8
		public override bool SPReadOnly
		{
			get
			{
				return true;
			}
		}
	}
}
