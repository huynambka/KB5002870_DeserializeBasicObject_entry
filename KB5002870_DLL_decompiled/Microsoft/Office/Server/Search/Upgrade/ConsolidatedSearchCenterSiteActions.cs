using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("14.0.1.0")]
internal class ConsolidatedSearchCenterSiteActions : SiteAction
{
	private const string _TabName = "TabName";

	private const string _Page = "Page";

	private const string _Comment = "Comments";

	public override string Description => "1.Add tabs list to the SearchCenterLite site template 2.Visual upgrade search center 3.Remove site admin links in search center webs";

	public override void Upgrade()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		((SPAction)this).Log.InfoTag(2474317u, "Enter: ConsolidatedSearchCenterSiteActions:Upgrade()");
		Guid guid = new Guid("90CD055F-F21F-42c5-B3FE-BB67173583D4");
		foreach (SPWeb item in (SPBaseCollection)base.Site.AllWebs)
		{
			SPWeb val = item;
			if (val == null)
			{
				continue;
			}
			try
			{
				if (!val.WebTemplate.Equals("SRCHCEN", StringComparison.OrdinalIgnoreCase) && !val.WebTemplate.Equals("SRCHCENTERLITE", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				((SPAction)this).Log.InfoTag(2474318u, "Found a SPWeb based on the SRCHCEN or SRCHCENTERLITE site template '{0}'. The UIVersion of SRCHCEN or SRCHCENLITE is: '{1}'", new object[2] { val.Title, val.UIVersion });
				if (val.WebTemplate.Equals("SRCHCENTERLITE", StringComparison.OrdinalIgnoreCase))
				{
					((SPAction)this).Log.InfoTag(2474319u, "The SPWeb is based on SRCHCENTERLITE site template '{0}'", new object[1] { val.Title });
					((SPAction)this).Log.InfoTag(2474320u, "Executing site action 'SearchCenterLiteAddTabsList'");
					string localizedString = SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,SearchCenterOnet_SearchCenterListName;", (string)null, val.Language);
					((SPAction)this).Log.InfoTag(2474321u, "Creating tab list: {0}", new object[1] { localizedString });
					if (CreateListIfNotExist(val, localizedString, SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,SearchCenterOnet_SearchCenterListDescription;", (string)null, val.Language), 301))
					{
						((SPAction)this).Log.InfoTag(2474322u, "Populating tab list: {0}", new object[1] { localizedString });
						AddTab(val, localizedString, SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,DocumentsTab;", (string)null, val.Language), "default.aspx", SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,DocumentsTabComment;", (string)null, val.Language));
						AddTab(val, localizedString, SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,DocumentsTab;", (string)null, val.Language), "advanced.aspx", SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,DocumentsTabComment;", (string)null, val.Language));
						AddTab(val, localizedString, SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,PeopleTab;", (string)null, val.Language), "people.aspx", SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,PeopleTabComment;", (string)null, val.Language));
					}
					localizedString = SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,SearchCenterOnet_SearchResultsListName;", (string)null, val.Language);
					((SPAction)this).Log.InfoTag(2474323u, "Creating tab list: {0}", new object[1] { localizedString });
					if (CreateListIfNotExist(val, localizedString, SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,SearchCenterOnet_SearchResultsListDescription;", (string)null, val.Language), 301))
					{
						((SPAction)this).Log.InfoTag(2474324u, "Populating tab list: {0}", new object[1] { localizedString });
						AddTab(val, localizedString, SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,DocumentsTab;", (string)null, val.Language), "results.aspx", SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,DocumentsTabComment;", (string)null, val.Language));
						AddTab(val, localizedString, SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,PeopleTab;", (string)null, val.Language), "peopleresults.aspx", SPUtility.GetLocalizedString("$Resources:Microsoft.Office.Server.Search,PeopleTabComment;", (string)null, val.Language));
					}
					((SPAction)this).Log.InfoTag(2474325u, "Executing site action 'SearchCenterSiteAdminLinks'");
					if (val.Features[guid] != null)
					{
						((SPAction)this).Log.InfoTag(2474326u, "Attempting feature deactivation for O12SearchUsageLinksFeature");
						val.Features.Remove(guid, true);
						((SPAction)this).Log.InfoTag(2474327u, "O12SearchUsageLinksFeature feature deactivated");
					}
				}
				((SPAction)this).Log.InfoTag(2474328u, "Executing site action 'SearchCenterVisualUpgrade'");
				string text = "/_catalogs/masterpage/minimal.master";
				SPList val2 = (val.IsRootWeb ? val.GetCatalog((SPListTemplateType)116) : base.Site.RootWeb.GetCatalog((SPListTemplateType)116));
				if (val2 != null)
				{
					string text2 = val2.RootFolder.ServerRelativeUrl + "/minimal.master";
					text = text2;
				}
				if (val.UIVersion == 4)
				{
					val.CustomMasterUrl = text;
				}
				val.AllProperties["v4customMaster"] = text;
				val.Update();
			}
			catch (Exception ex)
			{
				((SPAction)this).Log.InfoTag(2474329u, "Exception encountered while running the ConsolidatedSearchCenterSiteActions {0}", new object[1] { ex.Message });
			}
			finally
			{
				val.Dispose();
			}
		}
		((SPAction)this).Log.InfoTag(2474330u, "Exit: ConsolidatedSearchCenterSiteActions:Upgrade()");
	}

	private bool CreateListIfNotExist(SPWeb web, string listName, string description, int templateType)
	{
		//IL_005f: Expected O, but got Unknown
		((SPAction)this).Log.InfoTag(2474331u, "Creating tab list {0} in web {1}", new object[2] { listName, web.Title });
		if (web == null || web.Lists == null)
		{
			((SPAction)this).Log.ErrorTag(2474332u, "Either SPWeb object or its Lists member of the SearchCenterLite site is null");
			return false;
		}
		try
		{
			web.Lists.Add(listName, description, (SPListTemplateType)templateType);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode == -2130575342)
			{
				((SPAction)this).Log.InfoTag(2474333u, "Tabs list already exists");
			}
			else
			{
				((SPAction)this).Log.ErrorTag(2474334u, "Could not create the tabs list '{0}' in the SearchCenterLite site '{1}', ex={2}", new object[3]
				{
					listName,
					web.Title,
					((Exception)(object)ex2).Message
				});
			}
			return false;
		}
		((SPAction)this).Log.InfoTag(2474335u, "Successfuly created tab list {0} in web {1}", new object[2] { listName, web.Title });
		return true;
	}

	private void AddTab(SPWeb web, string listName, string tabName, string page, string comments)
	{
		//IL_01a4: Expected O, but got Unknown
		((SPAction)this).Log.InfoTag(2474336u, "ENTER AddTab(): Adding tab list item (tabName={0}, page={1}, comments={2}) to List={3}", new object[4] { tabName, page, comments, listName });
		if (web == null || string.IsNullOrEmpty(listName) || string.IsNullOrEmpty(tabName) || string.IsNullOrEmpty(page) || string.IsNullOrEmpty(comments))
		{
			((SPAction)this).Log.ErrorTag(2474337u, "AddTab: null or empty value for web, listName, tabName, page, or comment");
			return;
		}
		try
		{
			SPList val = web.Lists[listName];
			if (val == null)
			{
				((SPAction)this).Log.ErrorTag(2474338u, "AddTab: can't find the list {0} in site {1}", new object[2] { listName, web.Title });
				return;
			}
			SPView defaultView = val.DefaultView;
			SPListItemCollection items = val.GetItems(defaultView);
			if (items == null)
			{
				((SPAction)this).Log.ErrorTag(2474339u, "AddTab: can't get the list item collection of list {0} in site {1}", new object[2] { listName, web.Title });
				return;
			}
			SPListItem val2 = items.Add();
			if (val2 == null)
			{
				((SPAction)this).Log.ErrorTag(2474368u, "AddTab: can't add a new tab list item to the list item collection of list {0} in site {1}", new object[2] { listName, web.Title });
				return;
			}
			((SPItem)val2)["TabName"] = tabName;
			((SPItem)val2)["Page"] = page;
			((SPItem)val2)["Comments"] = comments;
			((SPItem)val2).Update();
			((SPAction)this).Log.InfoTag(2474369u, "Succeeded adding the tab list item (tabName={0}, page={1}, comments={2}) to List={3} in site={4}", new object[5] { tabName, page, comments, listName, web.Title });
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((SPAction)this).Log.ErrorTag(2474370u, "Caught exception when adding the tab list item in list={0} in site={1}, ex={2}", new object[3]
			{
				listName,
				web.Title,
				((Exception)(object)ex2).Message
			});
		}
		((SPAction)this).Log.InfoTag(2474371u, "EXIT AddTab(): Adding tab list item (tabName={0}, page={1}, comments={2}) to List={3}", new object[4] { tabName, page, comments, listName });
	}
}
