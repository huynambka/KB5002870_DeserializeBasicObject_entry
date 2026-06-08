using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002615 RID: 9749
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileBusinessDataField : SPMobileBaseFieldControl
	{
		// Token: 0x17007268 RID: 29288
		// (get) Token: 0x06017BB2 RID: 97202 RVA: 0x00901FD9 File Offset: 0x009001D9
		public SPBusinessDataField BusinessDataField
		{
			get
			{
				return this.Field as SPBusinessDataField;
			}
		}

		// Token: 0x17007269 RID: 29289
		// (get) Token: 0x06017BB3 RID: 97203 RVA: 0x00901FE6 File Offset: 0x009001E6
		public override bool ReadOnly
		{
			get
			{
				return true;
			}
		}
	}
}
