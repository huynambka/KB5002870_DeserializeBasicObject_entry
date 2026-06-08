using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026C4 RID: 9924
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileTextFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x170073C2 RID: 29634
		// (get) Token: 0x06017EDB RID: 98011 RVA: 0x0090D06C File Offset: 0x0090B26C
		internal SPMobileBaseTextField TextFieldControl
		{
			get
			{
				return this.FieldControl as SPMobileBaseTextField;
			}
		}

		// Token: 0x170073C3 RID: 29635
		// (get) Token: 0x06017EDC RID: 98012 RVA: 0x0090D079 File Offset: 0x0090B279
		internal SPFieldText TextField
		{
			get
			{
				return this.Field as SPFieldText;
			}
		}

		// Token: 0x06017EDD RID: 98013 RVA: 0x0090D088 File Offset: 0x0090B288
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			base.Validate();
			if (!string.IsNullOrEmpty(this.TextFieldControl.Text) && this.TextField.MaxLength > 0 && this.TextFieldControl.Text.Length > this.TextField.MaxLength)
			{
				base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", new object[] { this.TextField.MaxLength });
				base.IsValid = false;
			}
		}
	}
}
