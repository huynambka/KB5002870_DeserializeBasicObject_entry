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
public class SPMobileBaseChoiceField : SPMobileBaseFieldControl
{
	private RequiredFieldValidator m_RequiredFieldValidatorControl;

	private SPMobileSafeSelectionList m_selectionListControl;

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
				m_RequiredFieldValidatorControl.ErrorMessage = SPResource.GetString("MissingRequiredField");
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
			if (SelectionListControl.Selection != null)
			{
				result = SelectionListControl.Selection.Value;
			}
			return result;
		}
	}

	internal virtual SPMobileSafeSelectionList SelectionListControl
	{
		get
		{
			if (m_selectionListControl == null)
			{
				m_selectionListControl = new SPMobileSafeSelectionList();
				m_selectionListControl.BreakAfter = false;
				if (IsForm && PageType != PAGETYPE.PAGE_DISPLAYFORM)
				{
					m_selectionListControl.ID = Field.InternalName + "_SelectionList";
				}
			}
			return m_selectionListControl;
		}
	}

	internal override bool IsViewFilterField => true;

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

	protected override MobileControl CreateControlForEdit()
	{
		MobileControl result = null;
		if (Item != null)
		{
			result = CreateControlForNew();
		}
		return result;
	}
}
