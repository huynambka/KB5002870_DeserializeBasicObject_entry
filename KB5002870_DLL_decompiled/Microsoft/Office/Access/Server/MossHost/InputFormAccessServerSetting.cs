using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.MossHost;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
public class InputFormAccessServerSetting : UserControl
{
	private const string MsInputCssClass = "ms-input";

	private const string AuthoringControlCssClass = "ms-authoringcontrols";

	private const int WideTextboxColumnCount = 35;

	private const int WideMultiLineTextboxColumnCount = 40;

	private const int MaxTextBoxLengthInteger = 15;

	private const int MaxTextBoxLengthDefault = 4096;

	protected HtmlGenericControl m_label;

	protected PlaceHolder m_placeholderControl;

	protected PlaceHolder m_placeholderAdditionalControls;

	protected PlaceHolder m_placeholderValidator;

	protected InputFormCustomValidator m_customValidator;

	protected InputFormControl m_inputFormControl;

	private ITemplate m_templateControl;

	private ValueSetting m_setting;

	private List<Control> m_settingControls = new List<Control>();

	public virtual int Rows
	{
		get
		{
			object obj = ViewState["Rows"];
			if (obj != null)
			{
				return (int)obj;
			}
			return 0;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ViewState["Rows"] = value;
		}
	}

	public virtual TextBoxMode TextMode
	{
		get
		{
			object obj = ViewState["Mode"];
			if (obj != null)
			{
				return (TextBoxMode)obj;
			}
			return TextBoxMode.SingleLine;
		}
		set
		{
			if (value < TextBoxMode.SingleLine || value > TextBoxMode.Password)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ViewState["Mode"] = value;
		}
	}

	internal string ErrorMessage => StringManager.GetString(StringManager.StringId.ManagementUI_InvalidValue_ErrorMessage, false, StringManager.EncodingType.NoEncoding, ControlName);

	internal string ControlName => SPHttpUtility.NoEncode(UIAttribute.ControlName);

	internal ValueSetting Setting
	{
		get
		{
			return m_setting;
		}
		set
		{
			m_setting = value;
		}
	}

	internal List<Control> InnerControls => m_settingControls;

	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	protected ITemplate Template_Control
	{
		get
		{
			return m_templateControl;
		}
		set
		{
			m_templateControl = value;
		}
	}

	protected string ExampleText => SPHttpUtility.NoEncode(UIAttribute.ExampleText);

	protected string LabelText => SPHttpUtility.NoEncode(UIAttribute.LabelText);

	protected string Description => SPHttpUtility.NoEncode(UIAttribute.Description);

	private string Value
	{
		get
		{
			string result = string.Empty;
			switch (Setting.ControlType)
			{
			case ValueSetting.UIControlType.TextBox:
			{
				Control control = m_settingControls[0];
				InputFormTextBox val = (InputFormTextBox)(object)((control is InputFormTextBox) ? control : null);
				result = ((TextBox)(object)val).Text;
				break;
			}
			case ValueSetting.UIControlType.CheckBox:
			{
				CheckBox checkBox = m_settingControls[0] as CheckBox;
				result = (checkBox.Checked ? bool.TrueString : bool.FalseString);
				break;
			}
			case ValueSetting.UIControlType.RadioButton:
			{
				Type accessServerEnumType = SettingBase.GetAccessServerEnumType(Setting.GetType());
				string[] names = Enum.GetNames(accessServerEnumType);
				int num = 0;
				foreach (RadioButton settingControl in m_settingControls)
				{
					if (settingControl.Checked)
					{
						result = names.GetValue(num) as string;
						break;
					}
					num++;
				}
				if (num >= names.GetLength(0))
				{
					throw new InvalidOperationException("Expecting at least one radio button checked");
				}
				break;
			}
			default:
				throw new InvalidOperationException("Unsupported setting type");
			}
			return result;
		}
	}

	private ManagementUIAttribute UIAttribute
	{
		get
		{
			Setting.TryGetAttribute<ManagementUIAttribute>(out var attribute);
			return attribute;
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected InputFormAccessServerSetting()
	{
	}

	internal void ForceInvalid()
	{
		((BaseValidator)(object)m_customValidator).IsValid = false;
	}

	internal void Update()
	{
		Setting.SetValue(Value);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		base.OnLoad(e);
		if (Setting == null)
		{
			return;
		}
		switch (Setting.ControlType)
		{
		case ValueSetting.UIControlType.TextBox:
		{
			InputFormTextBox val = new InputFormTextBox();
			((WebControl)(object)val).CssClass = "ms-input";
			((TextBox)(object)val).TextMode = TextMode;
			((TextBox)(object)val).Rows = Rows;
			if (TextMode == TextBoxMode.MultiLine)
			{
				((TextBox)(object)val).Columns = 40;
			}
			else
			{
				((TextBox)(object)val).Columns = 35;
			}
			if (Setting is IntSetting)
			{
				((TextBox)(object)val).MaxLength = 15;
			}
			else
			{
				((TextBox)(object)val).MaxLength = 4096;
			}
			if (!Page.IsPostBack)
			{
				Setting.InitializeValue();
				((TextBox)(object)val).Text = SPEncode.NoEncode(Setting.ToString());
			}
			AddControl((Control)(object)val);
			m_label.Attributes.Add("for", ((Control)(object)val).ClientID);
			if (UIAttribute.Required)
			{
				InputFormRequiredFieldValidator val2 = new InputFormRequiredFieldValidator();
				val2.BreakAfter = true;
				val2.BreakBefore = false;
				val2.FriendlyNameOfControlToValidate = ControlName;
				AddValidator((BaseValidator)(object)val2, (Control)(object)val);
			}
			break;
		}
		case ValueSetting.UIControlType.CheckBox:
		{
			CheckBox checkBox = new CheckBox();
			checkBox.CssClass = "ms-authoringcontrols";
			Setting.TryGetAttribute<ManagementUIControlAttribute>(out var attribute2);
			checkBox.Text = SPHttpUtility.NoEncode(attribute2.ControlText);
			checkBox.ToolTip = SPHttpUtility.NoEncode(attribute2.ToolTip);
			if (!Page.IsPostBack)
			{
				Setting.InitializeValue();
				BooleanSetting booleanSetting = Setting as BooleanSetting;
				checkBox.Checked = booleanSetting.Value;
			}
			AddControl(checkBox);
			break;
		}
		case ValueSetting.UIControlType.RadioButton:
		{
			Type accessServerEnumType = SettingBase.GetAccessServerEnumType(Setting.GetType());
			Array values = Enum.GetValues(accessServerEnumType);
			{
				foreach (object item in values)
				{
					RadioButton radioButton = new RadioButton();
					radioButton.CssClass = "ms-authoringcontrols";
					radioButton.GroupName = accessServerEnumType.GUID.ToString();
					if (!Page.IsPostBack)
					{
						radioButton.Checked = Setting.ValueAsObject.Equals(item);
					}
					ManagementUIControlAttribute attribute = ManagementUIControlAttribute.GetAttribute(item as Enum);
					radioButton.Text = SPHttpUtility.NoEncode(attribute.ControlText);
					radioButton.ToolTip = SPHttpUtility.NoEncode(attribute.ToolTip);
					AddControl(radioButton);
				}
				break;
			}
		}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Control != null)
		{
			Template_Control.InstantiateIn(m_placeholderAdditionalControls);
		}
		ServerValidateEventHandler value = delegate(object source, ServerValidateEventArgs args)
		{
			args.IsValid = Setting.IsValid(Value);
		};
		((BaseValidator)(object)m_customValidator).Display = ValidatorDisplay.Dynamic;
		m_customValidator.BreakAfter = true;
		m_customValidator.BreakBefore = false;
		((CustomValidator)(object)m_customValidator).ServerValidate += value;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		((BaseValidator)(object)m_customValidator).ErrorMessage = ErrorMessage;
	}

	private void AddControl(Control control)
	{
		m_settingControls.Add(control);
		m_placeholderControl.Controls.Add(control);
		m_placeholderControl.Controls.Add(new LiteralControl("<br>"));
	}

	private void AddValidator(BaseValidator validator, Control controlToValidate)
	{
		_ = controlToValidate.ClientID;
		validator.ControlToValidate = controlToValidate.ID;
		m_placeholderValidator.Controls.Add(validator);
	}
}
