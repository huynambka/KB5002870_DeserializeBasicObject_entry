using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BooleanField : BaseFieldControl
{
	private CheckBox m_checkboxControl;

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				SPFieldBoolean sPFieldBoolean = (SPFieldBoolean)Field;
				return sPFieldBoolean.DefaultValue == "1";
			}
			if (m_checkboxControl.Checked)
			{
				return true;
			}
			return false;
		}
		set
		{
			if (value != null)
			{
				EnsureChildControls();
				if (value is bool)
				{
					m_checkboxControl.Checked = (bool)value;
				}
				else
				{
					m_checkboxControl.Checked = (bool)Field.GetFieldValue(value as string);
				}
			}
		}
	}

	protected override string DefaultTemplateName => "BooleanField";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (m_checkboxControl != null)
			{
				m_checkboxControl.Focus();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		SPField field = Field;
		if (field == null)
		{
			return;
		}
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display)
		{
			m_checkboxControl = (CheckBox)TemplateContainer.FindControl("BooleanField");
			if (m_checkboxControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "BooleanField"));
			}
			m_checkboxControl.TabIndex = TabIndex;
		}
	}

	internal void SetFirstFieldForNextPage()
	{
		EnsureChildControls();
		SPFieldBoolean sPFieldBoolean = (SPFieldBoolean)Field;
		if (sPFieldBoolean == null)
		{
			return;
		}
		if (m_checkboxControl.Checked)
		{
			if (sPFieldBoolean.JumpToYesField != null)
			{
				base.ItemContext.FormContext.NextFieldName = sPFieldBoolean.JumpToYesField;
			}
		}
		else if (sPFieldBoolean.JumpToNoField != null)
		{
			base.ItemContext.FormContext.NextFieldName = sPFieldBoolean.JumpToNoField;
		}
	}
}
