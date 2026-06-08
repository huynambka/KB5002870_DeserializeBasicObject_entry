using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileTextFieldValidator : SPMobileFieldValidator
{
	internal SPMobileBaseTextField TextFieldControl => FieldControl as SPMobileBaseTextField;

	internal SPFieldText TextField => Field as SPFieldText;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		base.Validate();
		if (!string.IsNullOrEmpty(TextFieldControl.Text) && TextField.MaxLength > 0 && TextFieldControl.Text.Length > TextField.MaxLength)
		{
			base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", TextField.MaxLength);
			base.IsValid = false;
		}
	}
}
