using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileUrlFieldValidator : SPMobileFieldValidator
{
	internal SPFieldUrl UrlField => Field as SPFieldUrl;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (!(Field is SPFieldUrl sPFieldUrl))
		{
			return;
		}
		try
		{
			sPFieldUrl.GetValidatedString(FieldControl.Value);
		}
		catch (SPFieldValidationException ex)
		{
			base.IsValid = false;
			base.ErrorMessage = ex.Message;
		}
	}
}
