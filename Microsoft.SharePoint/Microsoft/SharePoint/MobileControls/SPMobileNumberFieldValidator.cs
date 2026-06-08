using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026C1 RID: 9921
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileNumberFieldValidator : SPMobileBaseNumberFieldValidator
	{
		// Token: 0x06017ED4 RID: 98004 RVA: 0x0090CEE0 File Offset: 0x0090B0E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (this.FieldControl.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			SPFieldNumber numberField = this.NumberField;
			if (numberField == null)
			{
				return;
			}
			double num = numberField.MinimumValue;
			double num2 = numberField.MaximumValue;
			if (numberField.ShowAsPercentage)
			{
				if (num != -1.7976931348623157E+308)
				{
					num *= 100.0;
				}
				if (num2 != 1.7976931348623157E+308)
				{
					num2 *= 100.0;
				}
			}
			base.ValidateNumber(num, num2);
		}
	}
}
