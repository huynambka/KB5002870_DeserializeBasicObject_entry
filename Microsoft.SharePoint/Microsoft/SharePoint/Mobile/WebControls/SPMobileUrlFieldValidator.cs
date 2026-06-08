using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025E2 RID: 9698
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileUrlFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x1700717B RID: 29051
		// (get) Token: 0x060179E6 RID: 96742 RVA: 0x008FBBBF File Offset: 0x008F9DBF
		internal SPFieldUrl UrlField
		{
			get
			{
				return this.Field as SPFieldUrl;
			}
		}

		// Token: 0x060179E7 RID: 96743 RVA: 0x008FBBCC File Offset: 0x008F9DCC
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
