using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026C2 RID: 9922
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPMobileDecimalFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x06017ED6 RID: 98006 RVA: 0x0090CF6B File Offset: 0x0090B16B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (this.FieldControl.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			if (this.FieldControl.Value == null && !string.IsNullOrEmpty(base.ErrorMessage))
			{
				base.IsValid = false;
			}
		}
	}
}
