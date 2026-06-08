using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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
