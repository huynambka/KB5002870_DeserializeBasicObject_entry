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
public sealed class SPMobileMultiUserField : SPMobileUserField
{
	private List<int> m_lookupIds;

	public override object Value
	{
		get
		{
			SPFieldUserValueCollection sPFieldUserValueCollection = new SPFieldUserValueCollection();
			foreach (MobileListItem item in SelectionListControl.Items)
			{
				if (item.Selected)
				{
					SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(Web);
					sPFieldUserValue.LookupId = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture);
					sPFieldUserValueCollection.Add(sPFieldUserValue);
				}
			}
			return sPFieldUserValueCollection;
		}
	}

	protected override IList<int> LookupIds
	{
		get
		{
			if (!(ItemFieldValue is SPFieldUserValueCollection sPFieldUserValueCollection))
			{
				return null;
			}
			m_lookupIds = new List<int>(sPFieldUserValueCollection.Count);
			for (int i = 0; i < sPFieldUserValueCollection.Count; i++)
			{
				m_lookupIds.Add(sPFieldUserValueCollection[i].LookupId);
			}
			return m_lookupIds;
		}
	}

	protected override MobileControl CreateChoiceControl()
	{
		SelectionListControl.Items.Clear();
		SelectionListControl.SelectType = ListSelectType.CheckBox;
		int num = 0;
		foreach (int key in base.EntityDictionary.Keys)
		{
			if (base.OptionNumberLimit > 0 && num++ >= base.OptionNumberLimit)
			{
				break;
			}
			string source = base.EntityDictionary[key];
			string ellipsisString = SPMobileUtility.GetEllipsisString(source, base.OptionTextLengthLimit);
			string value = Convert.ToString(key, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(ellipsisString) && !string.IsNullOrEmpty(value))
			{
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, value);
				if (LookupIds != null && !Page.IsPostBack)
				{
					mobileListItem.Selected = LookupIds.Contains(key);
				}
				SelectionListControl.Items.Add(mobileListItem);
			}
		}
		return SelectionListControl;
	}
}
