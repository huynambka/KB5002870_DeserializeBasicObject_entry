using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileBaseChoiceField : SPMobileBaseFieldControl
{
	protected enum ListSelectType
	{
		NotSet = -1,
		CheckBox,
		DropDown,
		ListBox
	}

	private RequiredFieldValidator m_RequiredFieldValidatorControl;

	private ListSelectType m_ListType = ListSelectType.NotSet;

	private ListControl m_selectionListControl;

	protected virtual string OptionNumberLimitKey => string.Empty;

	protected virtual string ValidationControlId => m_selectionListControl.ID;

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

	public int OptionNumberLimit
	{
		get
		{
			string optionNumberLimitKey = OptionNumberLimitKey;
			return SPMobileUtility.GetMobileConfigValueAsInt(Web, optionNumberLimitKey);
		}
	}

	protected virtual string OptionTextLengthLimitKey => string.Empty;

	public int OptionTextLengthLimit
	{
		get
		{
			string optionTextLengthLimitKey = OptionTextLengthLimitKey;
			return SPMobileUtility.GetMobileConfigValueAsInt(Web, optionTextLengthLimitKey);
		}
	}

	protected virtual string DisplaySelectionNumberLimitKey => string.Empty;

	public int DisplaySelectionNumberLimit
	{
		get
		{
			string displaySelectionNumberLimitKey = DisplaySelectionNumberLimitKey;
			return SPMobileUtility.GetMobileConfigValueAsInt(Web, displaySelectionNumberLimitKey);
		}
	}

	public override object Value
	{
		get
		{
			object result = null;
			if (SelectionListControl.SelectedItem != null)
			{
				result = SelectionListControl.SelectedItem.Value;
			}
			return result;
		}
	}

	protected ListSelectType SelectType
	{
		get
		{
			return m_ListType;
		}
		set
		{
			m_ListType = value;
		}
	}

	internal virtual ListControl SelectionListControl
	{
		get
		{
			if (m_selectionListControl == null)
			{
				switch (SelectType)
				{
				case ListSelectType.CheckBox:
					m_selectionListControl = new SPMobileSelectionList();
					break;
				case ListSelectType.DropDown:
					m_selectionListControl = new SPMobileDropDownList();
					break;
				case ListSelectType.ListBox:
					m_selectionListControl = new ListBox();
					break;
				}
				if (IsForm && PageType != PAGETYPE.PAGE_DISPLAYFORM)
				{
					m_selectionListControl.ID = Field.InternalName + "_SelectionList";
				}
				m_selectionListControl.CssClass = "mb-field";
			}
			return m_selectionListControl;
		}
	}

	internal override bool IsViewFilterField => true;

	protected override BaseValidator[] CreateValidators()
	{
		if (Field == null || SPReadOnly || SelectType == ListSelectType.CheckBox)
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

	protected override Control CreateControlForEdit()
	{
		Control result = null;
		if (Item != null)
		{
			result = CreateControlForNew();
		}
		return result;
	}
}
