using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025DC RID: 9692
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileBaseNumberFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x17007176 RID: 29046
		// (get) Token: 0x060179D4 RID: 96724 RVA: 0x008FB58C File Offset: 0x008F978C
		protected virtual SPFieldNumber NumberField
		{
			get
			{
				return this.Field as SPFieldNumber;
			}
		}

		// Token: 0x060179D5 RID: 96725 RVA: 0x008FB59C File Offset: 0x008F979C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (this.FieldControl.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			SPFieldNumber numberField = this.NumberField;
			double minimumValue = numberField.MinimumValue;
			double maximumValue = numberField.MaximumValue;
			this.ValidateNumber(minimumValue, maximumValue);
		}

		// Token: 0x060179D6 RID: 96726 RVA: 0x008FB5E4 File Offset: 0x008F97E4
		protected void ValidateNumber(double minValue, double maxValue)
		{
			base.IsValid = true;
			SPMobileBaseNumberField spmobileBaseNumberField = this.FieldControl as SPMobileBaseNumberField;
			if (spmobileBaseNumberField == null || string.IsNullOrEmpty(spmobileBaseNumberField.Text))
			{
				return;
			}
			double num;
			try
			{
				num = spmobileBaseNumberField.ParseValue(spmobileBaseNumberField.Text);
			}
			catch (FormatException)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberIncorrectFormat", new object[0]);
				return;
			}
			catch (OverflowException)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldValueOverflow", new object[0]);
				return;
			}
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			SPFieldNumber numberField = this.NumberField;
			if (minValue != -1.7976931348623157E+308 && maxValue != 1.7976931348623157E+308)
			{
				if (num < minValue || num > maxValue)
				{
					base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldRangeError", new object[]
					{
						SPFieldNumber.GetFieldValueAsText(minValue, currentCulture, false, numberField.DisplayFormat),
						SPFieldNumber.GetFieldValueAsText(maxValue, currentCulture, false, numberField.DisplayFormat)
					});
					base.IsValid = false;
					return;
				}
			}
			else if (minValue != -1.7976931348623157E+308)
			{
				if (num < minValue)
				{
					base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldGreaterRangeError", new object[] { SPFieldNumber.GetFieldValueAsText(minValue, currentCulture, false, numberField.DisplayFormat) });
					base.IsValid = false;
					return;
				}
			}
			else if (maxValue != 1.7976931348623157E+308 && num > maxValue)
			{
				base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldLessRangeError", new object[] { SPFieldNumber.GetFieldValueAsText(maxValue, currentCulture, false, numberField.DisplayFormat) });
				base.IsValid = false;
			}
		}
	}
}
