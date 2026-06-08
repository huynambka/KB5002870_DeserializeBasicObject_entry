using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileUrlField : SPMobileBaseTextField
{
	private string m_UrlFieldUrl;

	private string m_UrlFieldDescription;

	private SPFieldUrlValue m_UrlFieldValue;

	private SPMobileUrlFieldValidator m_FieldValidator;

	private RequiredFieldValidator m_RequiredFieldInitialValueValidatorControl;

	private SPMobileTextBox m_descriptionTextBox;

	private Panel m_UrlInputPanel;

	public SPFieldUrl UrlField => Field as SPFieldUrl;

	protected override string TextLengthLimitKey => "mobile_urlfieldtextlimit";

	protected override bool NeedEllipsisRendering
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM)
			{
				return false;
			}
			return base.NeedEllipsisRendering;
		}
	}

	public override object Value
	{
		get
		{
			SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue();
			sPFieldUrlValue.Url = Text;
			sPFieldUrlValue.Description = DescriptionTextBox.Text;
			return sPFieldUrlValue;
		}
	}

	public string Url
	{
		get
		{
			if (string.IsNullOrEmpty(m_UrlFieldUrl) && UrlFieldValue != null)
			{
				m_UrlFieldUrl = UrlFieldValue.Url;
			}
			return m_UrlFieldUrl;
		}
	}

	private string LinkUrl
	{
		get
		{
			if (string.IsNullOrEmpty(Url))
			{
				return string.Empty;
			}
			return SPMobileUtility.TryAppendMobileQueryString(Url, redirectToMobilePage: true);
		}
	}

	protected override TextBox TextBoxControl
	{
		get
		{
			if (SPMobileTextDirection.Rtl == SPMobileUtility.GetFieldDirection(List, Field) && base.TextBoxControl is SPMobileTextBox sPMobileTextBox)
			{
				sPMobileTextBox.Direction = SPMobileTextDirection.Ltr;
			}
			return base.TextBoxControl;
		}
	}

	public string Description
	{
		get
		{
			if (string.IsNullOrEmpty(m_UrlFieldDescription) && UrlFieldValue != null)
			{
				m_UrlFieldDescription = UrlFieldValue.Description;
			}
			return m_UrlFieldDescription;
		}
	}

	internal SPFieldUrlValue UrlFieldValue
	{
		get
		{
			if (m_UrlFieldValue == null)
			{
				string fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
				object fieldValue = Field.GetFieldValue(fieldValueAsText);
				m_UrlFieldValue = fieldValue as SPFieldUrlValue;
			}
			return m_UrlFieldValue;
		}
	}

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && !ReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileUrlFieldValidator
				{
					FieldControl = this,
					ControlToValidate = TextBoxControl.ID
				};
			}
			return m_FieldValidator;
		}
	}

	private RequiredFieldValidator RequiredFieldInitialValueValidatorControl
	{
		get
		{
			if (base.Required && m_RequiredFieldInitialValueValidatorControl == null)
			{
				m_RequiredFieldInitialValueValidatorControl = new RequiredFieldValidator();
				m_RequiredFieldInitialValueValidatorControl.ControlToValidate = ValidationControlId;
				m_RequiredFieldInitialValueValidatorControl.ErrorMessage = SPResource.GetString("MissingRequiredField");
				m_RequiredFieldInitialValueValidatorControl.InitialValue = "http://";
			}
			return m_RequiredFieldInitialValueValidatorControl;
		}
	}

	private SPMobileTextBox DescriptionTextBox
	{
		get
		{
			if (m_descriptionTextBox == null)
			{
				m_descriptionTextBox = new SPMobileTextBox();
			}
			return m_descriptionTextBox;
		}
	}

	internal Panel UrlInputPanel
	{
		get
		{
			if (m_UrlInputPanel == null)
			{
				m_UrlInputPanel = new Panel
				{
					BreakAfter = BreakAfter
				};
				m_UrlInputPanel.Controls.Add(TextBoxControl);
				m_UrlInputPanel.Controls.Add(new SPMobileLabel
				{
					Text = SPResource.GetString("EnterUrlAddress")
				});
				m_UrlInputPanel.Controls.Add(DescriptionTextBox);
				m_UrlInputPanel.Controls.Add(new SPMobileLabel
				{
					Text = SPResource.GetString("EnterUrlDescription")
				});
			}
			return m_UrlInputPanel;
		}
	}

	protected override MobileControl CreateControlForNew()
	{
		if (!Page.IsPostBack)
		{
			TextBoxControl.Text = "http://";
		}
		return UrlInputPanel;
	}

	protected override MobileControl CreateControlForEdit()
	{
		if (!Page.IsPostBack)
		{
			TextBoxControl.Text = Url;
			DescriptionTextBox.Text = Description;
		}
		return UrlInputPanel;
	}

	protected override MobileControl CreateControlAsLink()
	{
		string text = ((!string.IsNullOrEmpty(Description)) ? Description : Url);
		if (NeedEllipsisRendering)
		{
			text = SPMobileUtility.GetEllipsisString(text, TextLengthLimit);
		}
		if (!string.IsNullOrEmpty(LinkUrl))
		{
			LinkControl.Text = text;
			LinkControl.NavigateUrl = SPHttpUtility.HtmlEncode(LinkUrl);
			LinkControl.BreakAfter = BreakAfter;
			return LinkControl;
		}
		LiteralText literalText = new LiteralText();
		literalText.Text = text;
		literalText.BreakAfter = BreakAfter;
		return literalText;
	}

	protected override MobileControl CreateControlForSimpleView()
	{
		if (string.IsNullOrEmpty(LinkUrl))
		{
			return base.CreateControlForSimpleView();
		}
		string text = ((!string.IsNullOrEmpty(Description)) ? Description : Url);
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		LinkControl.Text = text;
		LinkControl.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(SPHttpUtility.HtmlEncode(LinkUrl));
		return LinkControl;
	}

	protected override bool NeedLinkRendering()
	{
		return true;
	}

	protected override BaseValidator[] CreateValidators()
	{
		if (Field == null || ReadOnly)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		BaseValidator[] array = base.CreateValidators();
		if (array != null)
		{
			arrayList.AddRange(array);
		}
		if (RequiredFieldInitialValueValidatorControl != null)
		{
			arrayList.Add(RequiredFieldInitialValueValidatorControl);
		}
		BaseValidator[] array2 = null;
		if (arrayList.Count > 0)
		{
			array2 = new BaseValidator[arrayList.Count];
		}
		int num = 0;
		foreach (BaseValidator item in arrayList)
		{
			array2[num++] = item;
		}
		return array2;
	}
}
