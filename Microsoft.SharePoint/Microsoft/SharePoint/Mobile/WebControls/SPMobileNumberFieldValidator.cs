using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025DE RID: 9694
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileNumberFieldValidator : SPMobileBaseNumberFieldValidator
	{
		// Token: 0x060179DB RID: 96731 RVA: 0x008FB984 File Offset: 0x008F9B84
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
