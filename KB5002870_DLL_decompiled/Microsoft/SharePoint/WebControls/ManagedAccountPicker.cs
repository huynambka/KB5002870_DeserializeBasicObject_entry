using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ManagedAccountPicker : DropDownList
{
	private Dictionary<string, SPManagedAccount> m_idToObjectMap = new Dictionary<string, SPManagedAccount>();

	public SPManagedAccount ManagedAccount => m_idToObjectMap[SelectedValue];

	private bool DoesUserHavePermissions => SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPFarmManagedAccountCollection sPFarmManagedAccountCollection = new SPFarmManagedAccountCollection(SPFarm.Local);
		SortedList sortedList = new SortedList();
		foreach (SPManagedAccount item in sPFarmManagedAccountCollection)
		{
			string username = item.Username;
			sortedList.Add(username.ToLower(CultureInfo.InvariantCulture), username);
			m_idToObjectMap[username] = item;
		}
		foreach (string value in sortedList.GetValueList())
		{
			Items.Add(new ListItem(value));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (DoesUserHavePermissions)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(SPResource.GetString("ManagedAccountPickerTitle")));
			base.Render(writer);
			return;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PeoplePickerNoPermission")));
		writer.RenderEndTag();
	}
}
