using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026BF RID: 9919
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileBaseNumberFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x170073BF RID: 29631
		// (get) Token: 0x06017ECD RID: 97997 RVA: 0x0090CB0A File Offset: 0x0090AD0A
		protected virtual SPFieldNumber NumberField
		{
			get
			{
				return this.Field as SPFieldNumber;
			}
		}

		// Token: 0x06017ECE RID: 97998 RVA: 0x0090CB18 File Offset: 0x0090AD18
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

		// Token: 0x06017ECF RID: 97999 RVA: 0x0090CB60 File Offset: 0x0090AD60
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
				base.ErrorMessage = SPResource.GetString("NumberIncorrectFormat", new object[0]);
				return;
			}
			catch (OverflowException)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("NumberFieldValueOverflow", new object[0]);
				return;
			}
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			SPFieldNumber numberField = this.NumberField;
			if (minValue != -1.7976931348623157E+308 && maxValue != 1.7976931348623157E+308)
			{
				if (num < minValue || num > maxValue)
				{
					base.ErrorMessage = SPResource.GetString("NumberFieldRangeError", new object[]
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
					base.ErrorMessage = SPResource.GetString("NumberFieldGreaterRangeError", new object[] { SPFieldNumber.GetFieldValueAsText(minValue, currentCulture, false, numberField.DisplayFormat) });
					base.IsValid = false;
					return;
				}
			}
			else if (maxValue != 1.7976931348623157E+308 && num > maxValue)
			{
				base.ErrorMessage = SPResource.GetString("NumberFieldLessRangeError", new object[] { SPFieldNumber.GetFieldValueAsText(maxValue, currentCulture, false, numberField.DisplayFormat) });
				base.IsValid = false;
			}
		}
	}
}
