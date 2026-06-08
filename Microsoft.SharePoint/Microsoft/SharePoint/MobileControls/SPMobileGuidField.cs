using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002614 RID: 9748
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileGuidField : SPMobileBaseFieldControl
	{
		// Token: 0x17007266 RID: 29286
		// (get) Token: 0x06017BAF RID: 97199 RVA: 0x00901FC1 File Offset: 0x009001C1
		public SPFieldGuid GuidField
		{
			get
			{
				return this.Field as SPFieldGuid;
			}
		}

		// Token: 0x17007267 RID: 29287
		// (get) Token: 0x06017BB0 RID: 97200 RVA: 0x00901FCE File Offset: 0x009001CE
		public override bool ReadOnly
		{
			get
			{
				return true;
			}
		}
	}
}
