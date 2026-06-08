using System;
using System.Collections.Generic;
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
public sealed class SPMobileMultipleLookupField : SPMobileLookupField
{
	private List<int> lookupIds;

	public override object Value
	{
		get
		{
			SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
			foreach (MobileListItem item in SelectionListControl.Items)
			{
				if (item.Selected)
				{
					SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue();
					sPFieldLookupValue.LookupId = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture);
					sPFieldLookupValueCollection.Add(sPFieldLookupValue);
				}
			}
			return sPFieldLookupValueCollection;
		}
	}

	protected override IList<int> LookupIds
	{
		get
		{
			if (lookupIds == null)
			{
				if (!(LookupFieldValue is SPFieldLookupValueCollection sPFieldLookupValueCollection))
				{
					return null;
				}
				lookupIds = new List<int>(sPFieldLookupValueCollection.Count);
				for (int i = 0; i < sPFieldLookupValueCollection.Count; i++)
				{
					lookupIds.Add(sPFieldLookupValueCollection[i].LookupId);
				}
			}
			return lookupIds;
		}
	}

	protected override MobileControl CreateChoiceControl()
	{
		if (base.LookupListItems == null)
		{
			return null;
		}
		SelectionListControl.Items.Clear();
		SelectionListControl.SelectType = ListSelectType.CheckBox;
		int num = 0;
		foreach (SPListItem lookupListItem in base.LookupListItems)
		{
			if (base.OptionNumberLimit <= 0 || num++ < base.OptionNumberLimit)
			{
				object value = lookupListItem[LookupField.InternalName];
				string fieldValueAsText = LookupField.GetFieldValueAsText(value);
				string ellipsisString = SPMobileUtility.GetEllipsisString(fieldValueAsText, base.OptionTextLengthLimit);
				string value2 = Convert.ToString(lookupListItem.ID, CultureInfo.InvariantCulture);
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, value2);
				if (!Page.IsPostBack && LookupIds != null)
				{
					mobileListItem.Selected = LookupIds.Contains(lookupListItem.ID);
				}
				SelectionListControl.Items.Add(mobileListItem);
				continue;
			}
			break;
		}
		return SelectionListControl;
	}
}
