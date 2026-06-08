using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileBaseNumberField : SPMobileBaseTextField
{
	private SPMobileBaseNumberFieldValidator m_FieldValidator;

	protected virtual SPFieldNumber NumberField => Field as SPFieldNumber;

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
				num = ParseValue(Text);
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

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !SPReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileBaseNumberFieldValidator();
				m_FieldValidator.FieldControl = this;
				m_FieldValidator.ControlToValidate = TextBoxControl.ID;
				m_FieldValidator.CssClass = "mb-form-field-validate";
				m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
				m_FieldValidator.Display = ValidatorDisplay.Dynamic;
			}
			return m_FieldValidator;
		}
	}

	protected override Microsoft.SharePoint.Mobile.Controls.TextBox TextBoxControl
	{
		get
		{
			if (base.TextBoxControl != null && NumberField != null)
			{
				base.TextBoxControl.MaxLength = 19;
			}
			return base.TextBoxControl;
		}
	}

	internal virtual double ParseValue(string numberString)
	{
		if (string.IsNullOrEmpty(numberString))
		{
			throw new ArgumentNullException("numberString");
		}
		return double.Parse(numberString, NumberStyles.Any, Thread.CurrentThread.CurrentCulture);
	}
}
