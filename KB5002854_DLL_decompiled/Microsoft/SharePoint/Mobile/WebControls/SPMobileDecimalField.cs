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
internal class SPMobileDecimalField : SPMobileBaseTextField
{
	private SPMobileDecimalFieldValidator m_FieldValidator;

	public override object Value
	{
		get
		{
			if (!string.IsNullOrEmpty(Text))
			{
				try
				{
					return decimal.Parse(Text, NumberStyles.Any, Thread.CurrentThread.CurrentCulture);
				}
				catch (FormatException)
				{
					FieldValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberIncorrectFormat");
				}
				catch (OverflowException)
				{
					FieldValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldValueOverflow");
				}
			}
			return null;
		}
	}

	protected override string TextLengthLimitKey => "mobile_singlelinetextfieldtextlimit";

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !SPReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileDecimalFieldValidator();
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
			if (Field is SPFieldDecimal sPFieldDecimal)
			{
				base.TextBoxControl.MaxLength = sPFieldDecimal.MaxLength;
			}
			return base.TextBoxControl;
		}
	}
}
