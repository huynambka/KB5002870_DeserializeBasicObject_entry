using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileBaseTextField : SPMobileBaseFieldControl
{
	private RequiredFieldValidator m_RequiredFieldValidatorControl;

	private SPMobileTextBox m_TextBoxControl;

	public virtual string Text
	{
		get
		{
			return TextBoxControl.Text;
		}
		set
		{
			TextBoxControl.Text = value;
		}
	}

	public override object Value
	{
		get
		{
			return Text;
		}
		set
		{
			Text = Convert.ToString(value, CultureInfo.InvariantCulture);
		}
	}

	protected virtual string ValidationControlId => TextBoxControl.ID;

	protected virtual RequiredFieldValidator RequiredFieldValidatorControl
	{
		get
		{
			if (base.Required && m_RequiredFieldValidatorControl == null)
			{
				m_RequiredFieldValidatorControl = new RequiredFieldValidator();
				m_RequiredFieldValidatorControl.ControlToValidate = ValidationControlId;
				m_RequiredFieldValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField");
				m_RequiredFieldValidatorControl.CssClass = "mb-form-required-validate";
				m_RequiredFieldValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
				m_RequiredFieldValidatorControl.Display = ValidatorDisplay.Dynamic;
			}
			return m_RequiredFieldValidatorControl;
		}
	}

	protected virtual SPMobileFieldValidator FieldValidatorControl => null;

	protected virtual Microsoft.SharePoint.Mobile.Controls.TextBox TextBoxControl
	{
		get
		{
			if (m_TextBoxControl == null)
			{
				m_TextBoxControl = new SPMobileTextBox();
				m_TextBoxControl.ID = Field.InternalName + "_TextBox";
			}
			return m_TextBoxControl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Page.IsPostBack && PageType == PAGETYPE.PAGE_NEWFORM && string.Compare(InternalName, "Title", StringComparison.OrdinalIgnoreCase) == 0)
		{
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "Title");
			if (!string.IsNullOrEmpty(value))
			{
				Value = value;
			}
		}
	}

	protected override Control CreateControlForNew()
	{
		if (Field == null)
		{
			return null;
		}
		if (!Page.IsPostBack)
		{
			TextBoxControl.Text = Field.GetFieldValueForEdit(ItemFieldValue);
		}
		return TextBoxControl;
	}

	protected override Control CreateControlForEdit()
	{
		Control result = null;
		if (Item != null && Field != null)
		{
			if (NeedEllipsisRendering)
			{
				result = CreateControlForDisplay();
			}
			else
			{
				if (!Page.IsPostBack)
				{
					TextBoxControl.Text = Field.GetFieldValueForEdit(ItemFieldValue);
				}
				result = TextBoxControl;
			}
		}
		return result;
	}

	protected override BaseValidator[] CreateValidators()
	{
		if (Field == null || SPReadOnly)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		if (FieldValidatorControl != null)
		{
			arrayList.Add(FieldValidatorControl);
		}
		if (RequiredFieldValidatorControl != null)
		{
			arrayList.Add(RequiredFieldValidatorControl);
		}
		if (base.ListDataValidatorControl != null)
		{
			base.ListDataValidatorControl.ControlToValidate = ValidationControlId;
			arrayList.Add(base.ListDataValidatorControl);
		}
		if (base.UniqueFieldValidatorControl != null)
		{
			base.UniqueFieldValidatorControl.ControlToValidate = ValidationControlId;
			arrayList.Add(base.UniqueFieldValidatorControl);
		}
		BaseValidator[] array = null;
		if (arrayList.Count > 0)
		{
			array = new BaseValidator[arrayList.Count];
		}
		int num = 0;
		foreach (BaseValidator item in arrayList)
		{
			array[num++] = item;
		}
		return array;
	}
}
