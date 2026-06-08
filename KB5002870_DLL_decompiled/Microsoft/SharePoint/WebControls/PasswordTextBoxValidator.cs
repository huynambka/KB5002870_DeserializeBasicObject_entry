using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PasswordTextBoxValidator : InputFormRequiredFieldValidator
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool EvaluateIsValid()
	{
		bool flag = base.EvaluateIsValid();
		if (!flag)
		{
			PasswordTextBox passwordTextBox = FindControl(base.ControlToValidate) as PasswordTextBox;
			if (passwordTextBox.EditingPreviouslySavedPassword && !passwordTextBox.PasswordWasChanged)
			{
				flag = true;
			}
		}
		return flag;
	}
}
