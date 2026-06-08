using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025E1 RID: 9697
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileTextFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x17007179 RID: 29049
		// (get) Token: 0x060179E2 RID: 96738 RVA: 0x008FBB15 File Offset: 0x008F9D15
		internal SPMobileBaseTextField TextFieldControl
		{
			get
			{
				return this.FieldControl as SPMobileBaseTextField;
			}
		}

		// Token: 0x1700717A RID: 29050
		// (get) Token: 0x060179E3 RID: 96739 RVA: 0x008FBB22 File Offset: 0x008F9D22
		internal SPFieldText TextField
		{
			get
			{
				return this.Field as SPFieldText;
			}
		}

		// Token: 0x060179E4 RID: 96740 RVA: 0x008FBB30 File Offset: 0x008F9D30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			base.Validate();
			if (!string.IsNullOrEmpty(this.TextFieldControl.Text) && this.TextField.MaxLength > 0 && this.TextFieldControl.Text.Length > this.TextField.MaxLength)
			{
				base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "InputLengthGreaterThanMaxLength", new object[] { this.TextField.MaxLength });
				base.IsValid = false;
			}
		}
	}
}
