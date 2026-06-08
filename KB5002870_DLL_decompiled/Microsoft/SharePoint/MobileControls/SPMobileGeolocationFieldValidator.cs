using System;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
