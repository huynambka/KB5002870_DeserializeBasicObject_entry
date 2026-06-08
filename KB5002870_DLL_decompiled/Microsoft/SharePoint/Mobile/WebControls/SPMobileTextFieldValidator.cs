using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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
			base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "InputLengthGreaterThanMaxLength", TextField.MaxLength);
			base.IsValid = false;
		}
	}
}
