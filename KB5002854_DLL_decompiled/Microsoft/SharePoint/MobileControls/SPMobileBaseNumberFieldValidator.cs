using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileBaseNumberFieldValidator : SPMobileFieldValidator
{
	protected virtual SPFieldNumber NumberField => Field as SPFieldNumber;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (FieldControl.ControlMode != SPControlMode.Display && base.IsValid)
		{
			base.Validate();
			SPFieldNumber numberField = NumberField;
			double minimumValue = numberField.MinimumValue;
			double maximumValue = numberField.MaximumValue;
			ValidateNumber(minimumValue, maximumValue);
		}
	}

	protected void ValidateNumber(double minValue, double maxValue)
	{
		base.IsValid = true;
		if (!(FieldControl is SPMobileBaseNumberField sPMobileBaseNumberField) || string.IsNullOrEmpty(sPMobileBaseNumberField.Text))
		{
			return;
		}
		double num;
		try
		{
			num = sPMobileBaseNumberField.ParseValue(sPMobileBaseNumberField.Text);
		}
		catch (FormatException)
		{
			base.IsValid = false;
			base.ErrorMessage = SPResource.GetString("NumberIncorrectFormat");
			return;
		}
		catch (OverflowException)
		{
			base.IsValid = false;
			base.ErrorMessage = SPResource.GetString("NumberFieldValueOverflow");
			return;
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		SPFieldNumber numberField = NumberField;
		if (minValue != double.MinValue && maxValue != double.MaxValue)
		{
			if (num < minValue || num > maxValue)
			{
				base.ErrorMessage = SPResource.GetString("NumberFieldRangeError", SPFieldNumber.GetFieldValueAsText(minValue, currentCulture, showAsPercentage: false, numberField.DisplayFormat), SPFieldNumber.GetFieldValueAsText(maxValue, currentCulture, showAsPercentage: false, numberField.DisplayFormat));
				base.IsValid = false;
			}
		}
		else if (minValue != double.MinValue)
		{
			if (num < minValue)
			{
				base.ErrorMessage = SPResource.GetString("NumberFieldGreaterRangeError", SPFieldNumber.GetFieldValueAsText(minValue, currentCulture, showAsPercentage: false, numberField.DisplayFormat));
				base.IsValid = false;
			}
		}
		else if (maxValue != double.MaxValue && num > maxValue)
		{
			base.ErrorMessage = SPResource.GetString("NumberFieldLessRangeError", SPFieldNumber.GetFieldValueAsText(maxValue, currentCulture, showAsPercentage: false, numberField.DisplayFormat));
			base.IsValid = false;
		}
	}
}
