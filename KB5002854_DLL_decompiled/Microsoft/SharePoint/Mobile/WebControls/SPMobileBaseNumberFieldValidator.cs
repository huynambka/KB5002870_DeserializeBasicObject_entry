using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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
			base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberIncorrectFormat");
			return;
		}
		catch (OverflowException)
		{
			base.IsValid = false;
			base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldValueOverflow");
			return;
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		SPFieldNumber numberField = NumberField;
		if (minValue != double.MinValue && maxValue != double.MaxValue)
		{
			if (num < minValue || num > maxValue)
			{
				base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldRangeError", SPFieldNumber.GetFieldValueAsText(minValue, currentCulture, showAsPercentage: false, numberField.DisplayFormat), SPFieldNumber.GetFieldValueAsText(maxValue, currentCulture, showAsPercentage: false, numberField.DisplayFormat));
				base.IsValid = false;
			}
		}
		else if (minValue != double.MinValue)
		{
			if (num < minValue)
			{
				base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldGreaterRangeError", SPFieldNumber.GetFieldValueAsText(minValue, currentCulture, showAsPercentage: false, numberField.DisplayFormat));
				base.IsValid = false;
			}
		}
		else if (maxValue != double.MaxValue && num > maxValue)
		{
			base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldLessRangeError", SPFieldNumber.GetFieldValueAsText(maxValue, currentCulture, showAsPercentage: false, numberField.DisplayFormat));
			base.IsValid = false;
		}
	}
}
