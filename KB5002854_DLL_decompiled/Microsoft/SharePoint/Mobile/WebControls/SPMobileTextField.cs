using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileTextField : SPMobileBaseTextField
{
	private SPMobileTextFieldValidator m_FieldValidator;

	private string m_fieldValueAsText = string.Empty;

	public SPFieldText TextField => Field as SPFieldText;

	protected override string TextLengthLimitKey => "mobile_singlelinetextfieldtextlimit";

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !SPReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileTextFieldValidator();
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
			if (base.TextBoxControl != null && TextField != null)
			{
				base.TextBoxControl.MaxLength = TextField.MaxLength;
			}
			return base.TextBoxControl;
		}
	}

	internal override bool EnablePhoneCallLink => true;

	private string FieldValueAsText
	{
		get
		{
			if (string.IsNullOrEmpty(m_fieldValueAsText))
			{
				m_fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
			}
			return m_fieldValueAsText;
		}
	}

	protected override Control CreateControlForView()
	{
		Control control = TryCreateMailToOrPhoneCallLink(FieldValueAsText);
		return control ?? base.CreateControlForView();
	}
}
