using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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

	private SPMobileControlContainer m_UrlInputPanel;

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

	protected override Microsoft.SharePoint.Mobile.Controls.TextBox TextBoxControl
	{
		get
		{
			if (Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Rtl == SPMobileUtility.GetFieldDirection(List, Field) && base.TextBoxControl is SPMobileTextBox sPMobileTextBox)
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
			if (m_FieldValidator == null && !SPReadOnly && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileUrlFieldValidator
				{
					FieldControl = this,
					ControlToValidate = TextBoxControl.ID,
					CssClass = "mb-form-field-validate"
				};
				m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
				m_FieldValidator.Display = ValidatorDisplay.Dynamic;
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
				m_RequiredFieldInitialValueValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField");
				m_RequiredFieldInitialValueValidatorControl.InitialValue = "http://";
				m_RequiredFieldInitialValueValidatorControl.CssClass = "mb-form-field-validate";
				m_RequiredFieldInitialValueValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
				m_RequiredFieldInitialValueValidatorControl.Display = ValidatorDisplay.Dynamic;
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

	internal SPMobileControlContainer UrlInputPanel
	{
		get
		{
			if (m_UrlInputPanel == null)
			{
				m_UrlInputPanel = new SPMobileControlContainer();
				m_UrlInputPanel.Controls.Add(TextBoxControl);
				SPMobilePanel sPMobilePanel = new SPMobilePanel();
				sPMobilePanel.CssClass = "mb-form-urlAddress-panel";
				sPMobilePanel.Attributes.Add("style", "font-size:12px;");
				sPMobilePanel.Controls.Add(new SPMobileLabel
				{
					Text = "(" + SPResource.GetString(CultureInfo.CurrentUICulture, "EnterUrlAddress") + ")"
				});
				m_UrlInputPanel.Controls.Add(sPMobilePanel);
				m_UrlInputPanel.Controls.Add(DescriptionTextBox);
				SPMobilePanel sPMobilePanel2 = new SPMobilePanel();
				sPMobilePanel2.CssClass = "mb-form-urlDescription-panel";
				sPMobilePanel2.Attributes.Add("style", "font-size:12px;");
				sPMobilePanel2.Controls.Add(new SPMobileLabel
				{
					Text = "(" + SPResource.GetString(CultureInfo.CurrentUICulture, "EnterUrlDescription") + ")"
				});
				m_UrlInputPanel.Controls.Add(sPMobilePanel2);
			}
			return m_UrlInputPanel;
		}
	}

	protected override Control CreateControlForNew()
	{
		if (!Page.IsPostBack)
		{
			TextBoxControl.Text = "http://";
		}
		if (SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue") == "rtl")
		{
			TextBoxControl.Attributes.Add("dir", "ltr");
		}
		return UrlInputPanel;
	}

	protected override Control CreateControlForEdit()
	{
		if (!Page.IsPostBack)
		{
			TextBoxControl.Text = Url;
			DescriptionTextBox.Text = Description;
		}
		if (SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue") == "rtl")
		{
			TextBoxControl.Attributes.Add("dir", "ltr");
		}
		return UrlInputPanel;
	}

	protected override Control CreateControlAsLink()
	{
		string text = ((!string.IsNullOrEmpty(Description)) ? Description : Url);
		if (NeedEllipsisRendering)
		{
			text = SPMobileUtility.GetEllipsisString(text, TextLengthLimit);
		}
		if (!string.IsNullOrEmpty(LinkUrl))
		{
			LinkControl.Text = text;
			LinkControl.NavigateUrl = LinkUrl;
			return LinkControl;
		}
		LiteralText literalText = new LiteralText();
		literalText.Text = text;
		literalText.BreakAfter = BreakAfter;
		return literalText;
	}

	protected override Control CreateControlForSimpleView()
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
		LinkControl.NavigateUrl = LinkUrl;
		LinkControl.ID = "Field_Name_" + InternalName + UniqueID.ToString(CultureInfo.InvariantCulture);
		return LinkControl;
	}

	protected override bool NeedLinkRendering()
	{
		return true;
	}

	protected override BaseValidator[] CreateValidators()
	{
		if (Field == null || SPReadOnly)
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
