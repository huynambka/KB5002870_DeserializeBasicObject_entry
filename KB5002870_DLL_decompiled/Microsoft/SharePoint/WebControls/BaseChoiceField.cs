using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseChoiceField : BaseFieldControl
{
	private TextBox m_fillInTextBoxControl;

	private int m_numberOfChoices = -1;

	private string m_fillInOptionText;

	protected TextBox FillInTextBoxControl
	{
		get
		{
			if (m_fillInTextBoxControl == null && Field != null)
			{
				m_fillInTextBoxControl = new TextBox();
				m_fillInTextBoxControl.MaxLength = 255;
				m_fillInTextBoxControl.TabIndex = -1;
				m_fillInTextBoxControl.ToolTip = SPResource.GetString("FillInOptionTextTooltip", base.FieldTitle, FillInOptionText);
				if (!string.IsNullOrEmpty(Field.IMEMode))
				{
					m_fillInTextBoxControl.Style.Add("ime-mode", Field.IMEMode);
				}
			}
			return m_fillInTextBoxControl;
		}
	}

	protected int NumberOfChoices
	{
		get
		{
			if (m_numberOfChoices < 0)
			{
				SPFieldMultiChoice sPFieldMultiChoice = (SPFieldMultiChoice)Field;
				if (sPFieldMultiChoice != null)
				{
					m_numberOfChoices = sPFieldMultiChoice.Choices.Count;
				}
			}
			return m_numberOfChoices;
		}
	}

	protected virtual string FillInOptionText
	{
		get
		{
			if (m_fillInOptionText == null || m_fillInOptionText.Length == 0)
			{
				m_fillInOptionText = SPResource.GetString("ChoiceFieldFillInChoiceText");
			}
			return m_fillInOptionText;
		}
		set
		{
			m_fillInOptionText = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode != SPControlMode.Display && base.IsValid)
		{
			base.Validate();
			if (Field.Required && (Value == null || Value.ToString().Length == 0))
			{
				base.ErrorMessage = SPResource.GetString("MissingRequiredField");
				base.IsValid = false;
			}
			else if (base.List != null && base.List.BaseType == SPBaseType.DocumentLibrary && Value != null && (long)Value.ToString().Length > 255L)
			{
				base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", 255L);
				base.IsValid = false;
			}
		}
	}
}
