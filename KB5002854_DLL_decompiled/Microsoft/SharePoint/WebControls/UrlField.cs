using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UrlField : BaseFieldControl
{
	private const string defaultProtocol = "http://";

	protected TextBox textBox;

	protected TextBox urlBox;

	protected HyperLink testHyperLinkControl;

	private string m_cssClass;

	public virtual string Text
	{
		get
		{
			EnsureChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				object itemFieldValue = ItemFieldValue;
				if (itemFieldValue == null)
				{
					return string.Empty;
				}
				if (itemFieldValue is SPFieldUrlValue)
				{
					return ((SPFieldUrlValue)ItemFieldValue).Description;
				}
				return itemFieldValue.ToString();
			}
			return textBox.Text;
		}
		set
		{
			EnsureChildControls();
			textBox.Text = value;
		}
	}

	public virtual string Url
	{
		get
		{
			EnsureChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				object itemFieldValue = ItemFieldValue;
				if (itemFieldValue == null)
				{
					return string.Empty;
				}
				if (itemFieldValue is SPFieldUrlValue)
				{
					return ((SPFieldUrlValue)ItemFieldValue).Url;
				}
				return itemFieldValue.ToString();
			}
			return urlBox.Text;
		}
		set
		{
			EnsureChildControls();
			urlBox.Text = value;
		}
	}

	public override string CssClass
	{
		get
		{
			if (m_cssClass == null)
			{
				if (DisplaySize > 0 || base.IsInInlineEditMode)
				{
					m_cssClass = "ms-input";
				}
				else
				{
					m_cssClass = "ms-long";
				}
			}
			return m_cssClass;
		}
		set
		{
			m_cssClass = value;
		}
	}

	protected override string DefaultTemplateName => "UrlField";

	public override object Value
	{
		get
		{
			string text = Url.Trim();
			if (string.IsNullOrEmpty(text) || text == "http://")
			{
				return null;
			}
			SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue();
			sPFieldUrlValue.Url = Url.Trim();
			sPFieldUrlValue.Description = Text.Trim();
			return sPFieldUrlValue;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			SPFieldUrlValue sPFieldUrlValue;
			if (value is SPFieldUrlValue)
			{
				sPFieldUrlValue = (SPFieldUrlValue)value;
			}
			else
			{
				if (!(value is string))
				{
					throw new ArgumentException();
				}
				sPFieldUrlValue = new SPFieldUrlValue((string)value);
			}
			Url = sPFieldUrlValue.Url;
			Text = sPFieldUrlValue.Description;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Field != null && !Page.IsPostBack && base.ControlMode != SPControlMode.Display && (ItemFieldValue == null || (ItemFieldValue is string && ((string)ItemFieldValue).Length == 0)))
		{
			Url = "http://";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (urlBox != null)
			{
				urlBox.Focus();
			}
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (urlBox != null && testHyperLinkControl != null)
		{
			testHyperLinkControl.NavigateUrl = "javascript:TestURL('" + SPHttpUtility.EcmaScriptStringLiteralEncode(urlBox.ClientID) + "')";
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		SPFieldUrl sPFieldUrl = (SPFieldUrl)Field;
		if (sPFieldUrl == null)
		{
			return;
		}
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display)
		{
			urlBox = (TextBox)TemplateContainer.FindControl("UrlFieldUrl");
			textBox = (TextBox)TemplateContainer.FindControl("UrlFieldDescription");
			testHyperLinkControl = (HyperLink)TemplateContainer.FindControl("UrlControlId");
			if (urlBox == null || textBox == null || testHyperLinkControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "UrlField"));
			}
			urlBox.TabIndex = TabIndex;
			textBox.TabIndex = TabIndex;
			urlBox.CssClass = CssClass;
			textBox.CssClass = CssClass;
			if (string.IsNullOrEmpty(urlBox.ToolTip))
			{
				urlBox.ToolTip = base.FieldTitle;
			}
			if (string.IsNullOrEmpty(textBox.ToolTip))
			{
				textBox.ToolTip = SPResource.GetString("URLFieldDescriptionToolTip");
			}
			if (DisplaySize > 0)
			{
				string value = Convert.ToString(DisplaySize, CultureInfo.InvariantCulture);
				urlBox.Attributes["Size"] = value;
				textBox.Attributes["Size"] = value;
			}
			if (!string.IsNullOrEmpty(Field.IMEMode))
			{
				urlBox.Style.Add("ime-mode", Field.IMEMode);
				textBox.Style.Add("ime-mode", Field.IMEMode);
			}
			urlBox.Attributes["onfocus"] = "this.select();";
			testHyperLinkControl.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("HyperLinkClickHereToTestText"));
			CustomValidator customValidator = new CustomValidator();
			customValidator.ForeColor = Color.Empty;
			customValidator.CssClass = "ms-formvalidation";
			customValidator.ControlToValidate = urlBox.ID;
			customValidator.Display = ValidatorDisplay.Dynamic;
			customValidator.Enabled = true;
			customValidator.SetFocusOnError = true;
			customValidator.EnableClientScript = false;
			customValidator.ServerValidate += MaxLengthUrlField_ServerValidate;
			TemplateContainer.Controls.Add(customValidator);
			if (Field.Required)
			{
				RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
				requiredFieldValidator.ControlToValidate = urlBox.ID;
				requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
				requiredFieldValidator.ForeColor = Color.Empty;
				requiredFieldValidator.CssClass = "ms-formvalidation";
				string valueToEncode = SPResource.GetString("MissingRequiredField");
				requiredFieldValidator.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(valueToEncode) + "</span><br/>";
				requiredFieldValidator.SetFocusOnError = true;
				requiredFieldValidator.EnableClientScript = false;
				TemplateContainer.Controls.Add(requiredFieldValidator);
				RequiredFieldValidator requiredFieldValidator2 = new RequiredFieldValidator();
				requiredFieldValidator2.ControlToValidate = urlBox.ID;
				requiredFieldValidator2.Display = ValidatorDisplay.Dynamic;
				requiredFieldValidator2.InitialValue = "http://";
				requiredFieldValidator2.ForeColor = Color.Empty;
				requiredFieldValidator2.CssClass = "ms-formvalidation";
				valueToEncode = SPResource.GetString("MissingRequiredField");
				requiredFieldValidator2.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(valueToEncode) + "</span><br/>";
				requiredFieldValidator2.SetFocusOnError = true;
				requiredFieldValidator2.EnableClientScript = false;
				TemplateContainer.Controls.Add(requiredFieldValidator2);
			}
		}
	}

	protected void MaxLengthUrlField_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (args.Value != null && (long)args.Value.Trim().Length > 255L)
		{
			base.IsValid = false;
			base.ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentCulture, "MaxLengthFieldError"), new object[1] { 255L.ToString(CultureInfo.CurrentCulture) }));
		}
	}
}
