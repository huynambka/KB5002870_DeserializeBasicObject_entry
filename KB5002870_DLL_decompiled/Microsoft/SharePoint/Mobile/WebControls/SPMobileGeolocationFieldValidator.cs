using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileGeolocationFieldValidator : SPMobileFieldValidator
{
	internal SPFieldGeolocation GeolocationField => Field as SPFieldGeolocation;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (!(Field is SPFieldGeolocation sPFieldGeolocation))
		{
			return;
		}
		try
		{
			if (!SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent"));
			}
			sPFieldGeolocation.GetValidatedString(FieldControl.Value);
		}
		catch (SPFieldValidationException ex)
		{
			base.IsValid = false;
			base.ErrorMessage = ex.Message;
		}
	}
}
