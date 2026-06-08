using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseNumberField : BaseTextField
{
	private string m_cssClass;

	public override object Value
	{
		get
		{
			if (string.IsNullOrEmpty(Text))
			{
				return null;
			}
			double num;
			try
			{
				num = ParseValue();
			}
			catch (FormatException)
			{
				return null;
			}
			catch (OverflowException)
			{
				return null;
			}
			return num;
		}
		set
		{
			if (value != null)
			{
				SPFieldNumber sPFieldNumber = (SPFieldNumber)Field;
				if (sPFieldNumber != null)
				{
					Text = sPFieldNumber.GetFieldValueForEdit(value);
				}
			}
		}
	}

	public override string CssClass
	{
		get
		{
			if (m_cssClass == null)
			{
				m_cssClass = "ms-input";
			}
			return m_cssClass;
		}
		set
		{
			m_cssClass = value;
		}
	}

	protected override string DefaultTemplateName => "NumberField";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode != SPControlMode.Display && base.IsValid)
		{
			base.Validate();
			SPFieldNumber sPFieldNumber = (SPFieldNumber)Field;
			double minimumValue = sPFieldNumber.MinimumValue;
			double maximumValue = sPFieldNumber.MaximumValue;
			ValidateNumber(minimumValue, maximumValue);
		}
	}

	protected void ValidateNumber(double minValue, double maxValue)
	{
		base.IsValid = true;
		if (string.IsNullOrEmpty(Text))
		{
			return;
		}
		double num;
		try
		{
			num = ParseValue();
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
		SPFieldNumber sPFieldNumber = (SPFieldNumber)Field;
		if (minValue != double.MinValue && maxValue != double.MaxValue)
		{
			if (num < minValue || num > maxValue)
			{
				base.ErrorMessage = SPResource.GetString("NumberFieldRangeError", SPFieldNumber.GetFieldValueAsHtml(minValue, currentCulture, showAsPercentage: false, sPFieldNumber.DisplayFormat), SPFieldNumber.GetFieldValueAsHtml(maxValue, currentCulture, showAsPercentage: false, sPFieldNumber.DisplayFormat));
				base.IsValid = false;
			}
		}
		else if (minValue != double.MinValue)
		{
			if (num < minValue)
			{
				base.ErrorMessage = SPResource.GetString("NumberFieldGreaterRangeError", SPFieldNumber.GetFieldValueAsHtml(minValue, currentCulture, showAsPercentage: false, sPFieldNumber.DisplayFormat));
				base.IsValid = false;
			}
		}
		else if (maxValue != double.MaxValue && num > maxValue)
		{
			base.ErrorMessage = SPResource.GetString("NumberFieldLessRangeError", SPFieldNumber.GetFieldValueAsHtml(maxValue, currentCulture, showAsPercentage: false, sPFieldNumber.DisplayFormat));
			base.IsValid = false;
		}
	}

	protected virtual double ParseValue()
	{
		return double.Parse(Text, NumberStyles.Any, Thread.CurrentThread.CurrentCulture);
	}
}
