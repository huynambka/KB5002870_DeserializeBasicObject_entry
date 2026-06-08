using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class SPMobileGroupBoardMultiUserField : SPMobileUserField
{
	private List<int> m_lookupIds;

	public override object Value
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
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
		if (ReadOnly)
		{
			return CreateControlForDisplay();
		}
		SelectionListControl.Items.Clear();
		SelectionListControl.SelectType = ListSelectType.CheckBox;
		int num = base.OptionNumberLimit;
		IList list = QueryEntities();
		for (int i = 0; i < list.Count && i < num; i++)
		{
			object obj = list[i];
			int num2 = 0;
			string source = null;
			if (obj is SPUser sPUser)
			{
				if (!sPUser.LoginName.Equals("SHAREPOINT\\system"))
				{
					num2 = sPUser.ID;
					source = sPUser.Name;
				}
				else
				{
					num++;
				}
			}
			else if (obj is SPGroup sPGroup)
			{
				num2 = sPGroup.ID;
				source = sPGroup.Name;
			}
			string ellipsisString = SPMobileUtility.GetEllipsisString(source, base.OptionTextLengthLimit);
			string value = Convert.ToString(num2, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(ellipsisString) && !string.IsNullOrEmpty(value))
			{
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, value);
				if (LookupIds != null && !Page.IsPostBack)
				{
					mobileListItem.Selected = LookupIds.Contains(num2);
				}
				SelectionListControl.Items.Add(mobileListItem);
			}
		}
		return SelectionListControl;
	}
}
