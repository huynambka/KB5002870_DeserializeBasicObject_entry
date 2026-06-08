using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class V3ResourceSelector : DropDownList
{
	private const string RESOURCE_SCRIPT_SELECTED = "\r\nvar sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(1,'{0}'); if (sel) sel.onSelectChanged(); ";

	private const string RESOURCE_SCRIPT_ONLOAD = "\r\nfunction _Init_{0}(){{\r\n  new SP.UI.ApplicationPages.V3ResourceSelector(document.getElementById('{0}'),'{1}');\r\n}} \r\nExecuteOrDelayUntilScriptLoaded(_Init_{0}, '{2}');";

	private const int MAX_ITEMS = 200;

	private bool ExtractGroupSelection;

	public string LabelText { get; set; }

	public string ScopeKey { get; set; }

	private int SelectedResourceId { get; set; }

	public string EventList { get; set; }

	public V3ResourceSelector()
	{
		SelectedResourceId = -1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		string text = postCollection[postDataKey];
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		int num = text.IndexOf(";#", StringComparison.Ordinal);
		if (num != -1)
		{
			text = text.Substring(0, num);
		}
		if (int.TryParse(text, out var result))
		{
			SelectedResourceId = result;
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (EventList == null)
		{
			throw new SPException(SPResource.GetString("ErrorMessageCannotResolveResourceListId"));
		}
		if (Page.IsPostBack && SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.SPCalendarContainer")) is SPCalendarContainer sPCalendarContainer)
		{
			ExtractGroupSelection = SelectedResourceId != -1 && (sPCalendarContainer.ViewType == "week" || sPCalendarContainer.ViewType == "day" || sPCalendarContainer.ViewType == "month");
			Control control = sPCalendarContainer.FindControl("PeopleSelector");
			if (control != null && control.FindControl("navPeopleSelector") is V3PeopleSelector v3PeopleSelector && v3PeopleSelector != null && v3PeopleSelector.Accounts.Count > 0 && sPCalendarContainer != null && sPCalendarContainer.ViewType != "weekgroup" && sPCalendarContainer.ViewType != "daygroup")
			{
				SelectedResourceId = -1;
				ExtractGroupSelection = false;
			}
		}
		SPList sPList = SPContext.Current.Web.Lists[new Guid(EventList)];
		base.Attributes.Add("listid", sPList.ResourceListId);
		ListItem item = new ListItem(LabelText, "");
		Items.Add(item);
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(V3ResourceSelector), "RESOURCE_SCRIPT_ONLOAD" + ClientID, string.Format(CultureInfo.InvariantCulture, "\r\nfunction _Init_{0}(){{\r\n  new SP.UI.ApplicationPages.V3ResourceSelector(document.getElementById('{0}'),'{1}');\r\n}} \r\nExecuteOrDelayUntilScriptLoaded(_Init_{0}, '{2}');", new object[3] { ClientID, ScopeKey, "SP.UI.ApplicationPages.Calendar.js" }));
		base.Attributes.Add("onchange", string.Format(CultureInfo.InvariantCulture, "\r\nvar sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(1,'{0}'); if (sel) sel.onSelectChanged(); ", new object[1] { ScopeKey }));
		try
		{
			QueryResources(sPList);
		}
		catch (SPQueryThrottledException)
		{
			Enabled = false;
			Control control2 = Parent.FindControl("ResourceListErrorMessage");
			if (control2 != null)
			{
				control2.Visible = true;
			}
		}
	}

	private void QueryResources(SPList eventList)
	{
		if (eventList.BaseTemplate != SPListTemplateType.Events || !eventList.EnableResourceSelector)
		{
			return;
		}
		SPWeb web = SPContext.Current.Web;
		SPList listById = web.Lists.GetListById(new Guid(eventList.ResourceListId), bThrowException: false);
		if (listById == null)
		{
			return;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.RowLimit = 200u;
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Facilities\"/><FieldRef Name=\"ContentTypeId\"/>";
		sPQuery.Query = "<OrderBy><FieldRef Name=\"Title\"/></OrderBy>";
		SortedList<int, ListItem> sortedList = new SortedList<int, ListItem>();
		SortedList<int, ListItem> sortedList2 = new SortedList<int, ListItem>();
		SPListItemCollection sPListItemCollection = listById.GetItems(sPQuery);
		foreach (SPListItem item in sPListItemCollection)
		{
			ListItem listItem = new ListItem((string)item["Title"], item.ID.ToString(CultureInfo.InvariantCulture));
			if (item.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.ResourceGroup))
			{
				listItem.Value += ";#";
				if (item.GetFieldValue("Facilities") is SPFieldLookupValueCollection sPFieldLookupValueCollection)
				{
					if (ExtractGroupSelection && SelectedResourceId == item.ID)
					{
						SelectedResourceId = -1;
					}
					foreach (SPFieldLookupValue item2 in sPFieldLookupValueCollection)
					{
						listItem.Value = listItem.Value + item2.LookupId + ";#";
						if (ExtractGroupSelection && SelectedResourceId == -1)
						{
							SelectedResourceId = item2.LookupId;
						}
					}
				}
				sortedList2.Add(item.ID, listItem);
			}
			else
			{
				sortedList.Add(item.ID, listItem);
			}
		}
		if (SelectedResourceId != -1)
		{
			if (sortedList2.ContainsKey(SelectedResourceId))
			{
				sortedList2[SelectedResourceId].Selected = true;
			}
			else if (sortedList.ContainsKey(SelectedResourceId))
			{
				sortedList[SelectedResourceId].Selected = true;
			}
		}
		foreach (ListItem value in sortedList2.Values)
		{
			Items.Add(value);
		}
		foreach (ListItem value2 in sortedList.Values)
		{
			Items.Add(value2);
		}
	}
}
