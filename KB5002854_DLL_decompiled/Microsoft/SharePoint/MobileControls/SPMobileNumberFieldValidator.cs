using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileNumberFieldValidator : SPMobileBaseNumberFieldValidator
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (FieldControl.ControlMode == SPControlMode.Display || !base.IsValid)
		{
			return;
		}
		base.Validate();
		SPFieldNumber numberField = NumberField;
		if (numberField == null)
		{
			return;
		}
		double num = numberField.MinimumValue;
		double num2 = numberField.MaximumValue;
		if (numberField.ShowAsPercentage)
		{
			if (num != double.MinValue)
			{
				num *= 100.0;
			}
			if (num2 != double.MaxValue)
			{
				num2 *= 100.0;
			}
		}
		ValidateNumber(num, num2);
	}
}
