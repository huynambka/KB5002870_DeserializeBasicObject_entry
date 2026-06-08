using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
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
public class SPMobileLookupField : SPMobileChoiceField
{
	private SPListItemCollection m_lookupListItems;

	private SPList m_LookupList;

	private SPField m_LookupField;

	private int m_LookupId;

	private string m_LookupValue;

	private object m_LookupFieldValue;

	protected override string OptionNumberLimitKey => "mobile_lookupfieldoptionnumberlimit";

	protected override string OptionTextLengthLimitKey => "mobile_lookupfieldoptiontextlimit";

	protected override string DisplaySelectionNumberLimitKey => "mobile_multilookup_displaylimitforselectedlookups";

	public override int OptionCount
	{
		get
		{
			if (LookupListItems != null)
			{
				return LookupListItems.Count;
			}
			return 0;
		}
	}

	internal MobileListItem NoneOption
	{
		get
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string value = Convert.ToString(0, invariantCulture);
			string source = SPResource.GetString("LookupFieldNoneOption");
			source = SPMobileUtility.GetEllipsisString(source, base.OptionTextLengthLimit);
			return new MobileListItem(source, value);
		}
	}

	internal SPListItemCollection LookupListItems
	{
		get
		{
			if (m_lookupListItems == null && LookupField != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<FieldRef Name='Title'/>");
				stringBuilder.Append("<FieldRef Name='ID'/>");
				stringBuilder.Append("<FieldRef Name='" + LookupField.InternalName + "'/>");
				SPQuery sPQuery = new SPQuery();
				sPQuery.RowLimit = (uint)SPMobileUtility.GetRowLimit(Web);
				sPQuery.ViewFields = stringBuilder.ToString();
				sPQuery.Query = "<OrderBy><FieldRef Name='" + LookupField.InternalName + "'/></OrderBy>";
				m_lookupListItems = LookupList.GetItems(sPQuery);
			}
			return m_lookupListItems;
		}
	}

	protected virtual SPList LookupList
	{
		get
		{
			if (m_LookupList == null && Field is SPFieldLookup field)
			{
				m_LookupList = SPMobileUtility.GetLookupList(field, Web);
			}
			return m_LookupList;
		}
	}

	protected virtual SPField LookupField
	{
		get
		{
			if (m_LookupField == null && Field is SPFieldLookup field)
			{
				m_LookupField = SPMobileUtility.GetLookupField(field, Web);
			}
			return m_LookupField;
		}
	}

	protected virtual int LookupId
	{
		get
		{
			if (m_LookupId == 0 && LookupFieldValue != null && LookupFieldValue is SPFieldLookupValue sPFieldLookupValue)
			{
				m_LookupId = sPFieldLookupValue.LookupId;
			}
			return m_LookupId;
		}
	}

	protected virtual IList<int> LookupIds => null;

	protected virtual string LookupValue
	{
		get
		{
			if (string.IsNullOrEmpty(m_LookupValue) && LookupFieldValue != null && LookupFieldValue is SPFieldLookupValue sPFieldLookupValue)
			{
				m_LookupValue = sPFieldLookupValue.LookupValue;
			}
			return m_LookupValue;
		}
	}

	protected virtual object LookupFieldValue
	{
		get
		{
			if (m_LookupFieldValue == null)
			{
				string value = Convert.ToString(ItemFieldValue, CultureInfo.InvariantCulture);
				m_LookupFieldValue = Field.GetFieldValue(value);
			}
			return m_LookupFieldValue;
		}
	}

	internal override bool IsViewFilterField
	{
		get
		{
			if (LookupField != null)
			{
				SPMobileBaseFieldControl fieldRenderingMobileControl = LookupField.FieldRenderingMobileControl;
				fieldRenderingMobileControl.Field = LookupField;
				return fieldRenderingMobileControl.IsViewFilterField;
			}
			return false;
		}
	}

	protected override MobileControl CreateControlForDisplay()
	{
		if (LookupField != null && (LookupField is SPFieldDateTime || LookupField is SPFieldNumber))
		{
			return CreateControlForView();
		}
		return base.CreateControlForDisplay();
	}

	protected override MobileControl CreateControlForView()
	{
		if (Field is SPFieldLookup sPFieldLookup && ItemFieldValue != null)
		{
			int length = 0;
			if (NeedEllipsisRendering)
			{
				length = TextLengthLimit;
			}
			string fieldValueAsText = sPFieldLookup.GetFieldValueAsText(ItemFieldValue);
			LabelControl.Text = SPMobileUtility.GetEllipsisString(fieldValueAsText, length);
			return LabelControl;
		}
		return base.CreateControlForView();
	}

	protected override MobileControl CreateChoiceControl()
	{
		if (LookupListItems == null)
		{
			return null;
		}
		SelectionListControl.Items.Clear();
		int num = 0;
		foreach (SPListItem lookupListItem in LookupListItems)
		{
			if (base.OptionNumberLimit <= 0 || num++ < base.OptionNumberLimit)
			{
				object value = lookupListItem[LookupField.InternalName];
				string fieldValueAsText = LookupField.GetFieldValueAsText(value);
				string ellipsisString = SPMobileUtility.GetEllipsisString(fieldValueAsText, base.OptionTextLengthLimit);
				string value2 = Convert.ToString(lookupListItem.ID, CultureInfo.InvariantCulture);
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, value2);
				if (!Page.IsPostBack)
				{
					mobileListItem.Selected = lookupListItem.ID.Equals(LookupId);
				}
				SelectionListControl.Items.Add(mobileListItem);
				continue;
			}
			break;
		}
		if (!base.Required)
		{
			MobileListItem noneOption = NoneOption;
			SelectionListControl.Items.Insert(0, noneOption);
		}
		return SelectionListControl;
	}
}
