using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
			if (m_FieldValidator == null && !ReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileTextFieldValidator();
				m_FieldValidator.FieldControl = this;
				m_FieldValidator.ControlToValidate = TextBoxControl.ID;
			}
			return m_FieldValidator;
		}
	}

	protected override TextBox TextBoxControl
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

	protected override MobileControl CreateControlForView()
	{
		MobileControl mobileControl = TryCreateMailToOrPhoneCallLink(FieldValueAsText);
		return mobileControl ?? base.CreateControlForView();
	}
}
