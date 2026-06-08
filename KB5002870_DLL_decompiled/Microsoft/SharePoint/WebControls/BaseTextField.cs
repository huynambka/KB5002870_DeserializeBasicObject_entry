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
public abstract class BaseTextField : BaseFieldControl
{
	protected TextBox textBox;

	private RequiredFieldValidator m_validator;

	private bool m_handleTextField = true;

	private string m_cssClass;

	public virtual string Text
	{
		get
		{
			EnsureChildControls();
			string result = null;
			if (textBox != null)
			{
				result = textBox.Text;
			}
			return result;
		}
		set
		{
			EnsureChildControls();
			if (textBox != null)
			{
				textBox.Text = value;
			}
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

	public bool HandleTextField
	{
		get
		{
			return m_handleTextField;
		}
		set
		{
			m_handleTextField = value;
		}
	}

	public override object Value
	{
		get
		{
			if (Field != null && Field.GetType() == typeof(SPFieldDecimal))
			{
				string text = Text;
				if (!string.IsNullOrEmpty(text))
				{
					return Convert.ToDecimal(text, CultureInfo.CurrentCulture).ToString(CultureInfo.InvariantCulture);
				}
			}
			return Text;
		}
		set
		{
			if (Field != null)
			{
				Text = Field.GetFieldValueForEdit(value);
			}
		}
	}

	internal RequiredFieldValidator RequiredFieldValidator => m_validator;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (textBox != null)
			{
				textBox.Focus();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display && Field != null && HandleTextField)
		{
			textBox = (TextBox)TemplateContainer.FindControl("TextField");
			if (textBox == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "TextField"));
			}
			textBox.TabIndex = TabIndex;
			textBox.CssClass = CssClass;
			if (!string.IsNullOrEmpty(Field.IMEMode))
			{
				textBox.Style.Add("ime-mode", Field.IMEMode);
			}
			if (string.IsNullOrEmpty(textBox.ToolTip))
			{
				textBox.ToolTip = base.FieldTitle;
			}
			if (DisplaySize > 0)
			{
				textBox.Attributes["Size"] = Convert.ToString(DisplaySize, CultureInfo.InvariantCulture);
			}
			if (Field.Required)
			{
				RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
				requiredFieldValidator.ControlToValidate = textBox.ID;
				requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
				string valueToEncode = SPResource.GetString("MissingRequiredField");
				requiredFieldValidator.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(valueToEncode) + "</span><br/>";
				requiredFieldValidator.ForeColor = Color.Empty;
				requiredFieldValidator.CssClass = "ms-formvalidation";
				requiredFieldValidator.SetFocusOnError = true;
				requiredFieldValidator.EnableClientScript = false;
				TemplateContainer.Controls.Add(requiredFieldValidator);
				m_validator = requiredFieldValidator;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Page.IsPostBack && SPControlMode.New == base.ControlMode && string.Compare(Field.InternalName, "Title", StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "Title");
			if (!string.IsNullOrEmpty(value))
			{
				Value = value;
			}
		}
	}
}
