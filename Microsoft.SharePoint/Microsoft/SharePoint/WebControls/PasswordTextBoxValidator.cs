using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023A3 RID: 9123
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PasswordTextBoxValidator : InputFormRequiredFieldValidator
	{
		// Token: 0x06016608 RID: 91656 RVA: 0x00892D94 File Offset: 0x00890F94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool EvaluateIsValid()
		{
			bool flag = base.EvaluateIsValid();
			if (!flag)
			{
				PasswordTextBox passwordTextBox = this.FindControl(base.ControlToValidate) as PasswordTextBox;
				if (passwordTextBox.EditingPreviouslySavedPassword && !passwordTextBox.PasswordWasChanged)
				{
					flag = true;
				}
			}
			return flag;
		}
	}
}
