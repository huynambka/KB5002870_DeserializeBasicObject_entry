using System;
using System.Collections;
using System.Globalization;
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
				m_RequiredFieldValidatorControl.ErrorMessage = SPResource.GetString("MissingRequiredField");
			}
			return m_RequiredFieldValidatorControl;
		}
	}

	protected virtual SPMobileFieldValidator FieldValidatorControl => null;

	protected virtual TextBox TextBoxControl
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

	protected override MobileControl CreateControlForNew()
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

	protected override MobileControl CreateControlForEdit()
	{
		MobileControl result = null;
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
		if (Field == null || ReadOnly)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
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
		if (FieldValidatorControl != null)
		{
			arrayList.Add(FieldValidatorControl);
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
