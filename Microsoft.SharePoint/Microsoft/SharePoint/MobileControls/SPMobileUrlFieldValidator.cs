using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026C5 RID: 9925
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileUrlFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x170073C4 RID: 29636
		// (get) Token: 0x06017EDF RID: 98015 RVA: 0x0090D112 File Offset: 0x0090B312
		internal SPFieldUrl UrlField
		{
			get
			{
				return this.Field as SPFieldUrl;
			}
		}

		// Token: 0x06017EE0 RID: 98016 RVA: 0x0090D120 File Offset: 0x0090B320
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			SPFieldUrl spfieldUrl = this.Field as SPFieldUrl;
			if (spfieldUrl == null)
			{
				return;
			}
			try
			{
				spfieldUrl.GetValidatedString(this.FieldControl.Value);
			}
			catch (SPFieldValidationException ex)
			{
				base.IsValid = false;
				base.ErrorMessage = ex.Message;
			}
		}
	}
}
