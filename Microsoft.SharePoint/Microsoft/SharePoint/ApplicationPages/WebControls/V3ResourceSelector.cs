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

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D6A RID: 3434
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class V3ResourceSelector : DropDownList
	{
		// Token: 0x060093F9 RID: 37881 RVA: 0x003F8DF5 File Offset: 0x003F6FF5
		public V3ResourceSelector()
		{
			this.SelectedResourceId = -1;
		}

		// Token: 0x17002C6D RID: 11373
		// (get) Token: 0x060093FA RID: 37882 RVA: 0x003F8E04 File Offset: 0x003F7004
		// (set) Token: 0x060093FB RID: 37883 RVA: 0x003F8E0C File Offset: 0x003F700C
		public string LabelText { get; set; }

		// Token: 0x17002C6E RID: 11374
		// (get) Token: 0x060093FC RID: 37884 RVA: 0x003F8E15 File Offset: 0x003F7015
		// (set) Token: 0x060093FD RID: 37885 RVA: 0x003F8E1D File Offset: 0x003F701D
		public string ScopeKey { get; set; }

		// Token: 0x17002C6F RID: 11375
		// (get) Token: 0x060093FE RID: 37886 RVA: 0x003F8E26 File Offset: 0x003F7026
		// (set) Token: 0x060093FF RID: 37887 RVA: 0x003F8E2E File Offset: 0x003F702E
		private int SelectedResourceId { get; set; }

		// Token: 0x17002C70 RID: 11376
		// (get) Token: 0x06009400 RID: 37888 RVA: 0x003F8E37 File Offset: 0x003F7037
		// (set) Token: 0x06009401 RID: 37889 RVA: 0x003F8E3F File Offset: 0x003F703F
		public string EventList { get; set; }

		// Token: 0x06009402 RID: 37890 RVA: 0x003F8E48 File Offset: 0x003F7048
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
			int num2;
			if (int.TryParse(text, out num2))
			{
				this.SelectedResourceId = num2;
				return true;
			}
			return false;
		}

		// Token: 0x06009403 RID: 37891 RVA: 0x003F8E98 File Offset: 0x003F7098
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.EventList == null)
			{
				throw new SPException(SPResource.GetString("ErrorMessageCannotResolveResourceListId", new object[0]));
			}
			if (this.Page.IsPostBack)
			{
				SPCalendarContainer spcalendarContainer = SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.SPCalendarContainer")) as SPCalendarContainer;
				if (spcalendarContainer != null)
				{
					this.ExtractGroupSelection = this.SelectedResourceId != -1 && (spcalendarContainer.ViewType == "week" || spcalendarContainer.ViewType == "day" || spcalendarContainer.ViewType == "month");
					Control control = spcalendarContainer.FindControl("PeopleSelector");
					if (control != null)
					{
						V3PeopleSelector v3PeopleSelector = control.FindControl("navPeopleSelector") as V3PeopleSelector;
						if (v3PeopleSelector != null && v3PeopleSelector != null && v3PeopleSelector.Accounts.Count > 0 && spcalendarContainer != null && spcalendarContainer.ViewType != "weekgroup" && spcalendarContainer.ViewType != "daygroup")
						{
							this.SelectedResourceId = -1;
							this.ExtractGroupSelection = false;
						}
					}
				}
			}
			SPList splist = SPContext.Current.Web.Lists[new Guid(this.EventList)];
			base.Attributes.Add("listid", splist.ResourceListId);
			ListItem listItem = new ListItem(this.LabelText, "");
			this.Items.Add(listItem);
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(V3ResourceSelector), "RESOURCE_SCRIPT_ONLOAD" + this.ClientID, string.Format(CultureInfo.InvariantCulture, "\r\nfunction _Init_{0}(){{\r\n  new SP.UI.ApplicationPages.V3ResourceSelector(document.getElementById('{0}'),'{1}');\r\n}} \r\nExecuteOrDelayUntilScriptLoaded(_Init_{0}, '{2}');", new object[] { this.ClientID, this.ScopeKey, "SP.UI.ApplicationPages.Calendar.js" }));
			base.Attributes.Add("onchange", string.Format(CultureInfo.InvariantCulture, "\r\nvar sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(1,'{0}'); if (sel) sel.onSelectChanged(); ", new object[] { this.ScopeKey }));
			try
			{
				this.QueryResources(splist);
			}
			catch (SPQueryThrottledException)
			{
				this.Enabled = false;
				Control control2 = this.Parent.FindControl("ResourceListErrorMessage");
				if (control2 != null)
				{
					control2.Visible = true;
				}
			}
		}

		// Token: 0x06009404 RID: 37892 RVA: 0x003F90C8 File Offset: 0x003F72C8
		private void QueryResources(SPList eventList)
		{
			if (eventList.BaseTemplate != SPListTemplateType.Events || !eventList.EnableResourceSelector)
			{
				return;
			}
			SPWeb web = SPContext.Current.Web;
			SPList listById = web.Lists.GetListById(new Guid(eventList.ResourceListId), false);
			if (listById == null)
			{
				return;
			}
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = 200U;
			spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Facilities\"/><FieldRef Name=\"ContentTypeId\"/>";
			spquery.Query = "<OrderBy><FieldRef Name=\"Title\"/></OrderBy>";
			SortedList<int, ListItem> sortedList = new SortedList<int, ListItem>();
			SortedList<int, ListItem> sortedList2 = new SortedList<int, ListItem>();
			SPListItemCollection items = listById.GetItems(spquery);
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				ListItem listItem = new ListItem((string)splistItem["Title"], splistItem.ID.ToString(CultureInfo.InvariantCulture));
				if (splistItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.ResourceGroup))
				{
					listItem.Value += ";#";
					SPFieldLookupValueCollection spfieldLookupValueCollection = splistItem.GetFieldValue("Facilities") as SPFieldLookupValueCollection;
					if (spfieldLookupValueCollection != null)
					{
						if (this.ExtractGroupSelection && this.SelectedResourceId == splistItem.ID)
						{
							this.SelectedResourceId = -1;
						}
						foreach (SPFieldLookupValue spfieldLookupValue in spfieldLookupValueCollection)
						{
							listItem.Value = listItem.Value + spfieldLookupValue.LookupId + ";#";
							if (this.ExtractGroupSelection && this.SelectedResourceId == -1)
							{
								this.SelectedResourceId = spfieldLookupValue.LookupId;
							}
						}
					}
					sortedList2.Add(splistItem.ID, listItem);
				}
				else
				{
					sortedList.Add(splistItem.ID, listItem);
				}
			}
			if (this.SelectedResourceId != -1)
			{
				if (sortedList2.ContainsKey(this.SelectedResourceId))
				{
					sortedList2[this.SelectedResourceId].Selected = true;
				}
				else if (sortedList.ContainsKey(this.SelectedResourceId))
				{
					sortedList[this.SelectedResourceId].Selected = true;
				}
			}
			foreach (ListItem listItem2 in sortedList2.Values)
			{
				this.Items.Add(listItem2);
			}
			foreach (ListItem listItem3 in sortedList.Values)
			{
				this.Items.Add(listItem3);
			}
		}

		// Token: 0x04005249 RID: 21065
		private const string RESOURCE_SCRIPT_SELECTED = "\r\nvar sel = SP.UI.ApplicationPages.CalendarSelector.instance().getSelector(1,'{0}'); if (sel) sel.onSelectChanged(); ";

		// Token: 0x0400524A RID: 21066
		private const string RESOURCE_SCRIPT_ONLOAD = "\r\nfunction _Init_{0}(){{\r\n  new SP.UI.ApplicationPages.V3ResourceSelector(document.getElementById('{0}'),'{1}');\r\n}} \r\nExecuteOrDelayUntilScriptLoaded(_Init_{0}, '{2}');";

		// Token: 0x0400524B RID: 21067
		private const int MAX_ITEMS = 200;

		// Token: 0x0400524C RID: 21068
		private bool ExtractGroupSelection;
	}
}
