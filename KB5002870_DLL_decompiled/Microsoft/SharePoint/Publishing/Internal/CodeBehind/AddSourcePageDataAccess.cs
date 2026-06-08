using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AddSourcePageDataAccess
{
	private const string CheckBoxID = "select";

	private const string HiddenFieldID = "itemId";

	internal static string ID = "ID";

	internal static string Name = "Name";

	internal static string Url = "URL";

	private IAddSourcePageView pageView;

	private CatalogConnectionManager catalogConfig;

	private IEnumerable<CatalogConnectionSettings> sources;

	private int totalNumOfSources = -1;

	internal CatalogConnectionManager ConnectedCatalogs => catalogConfig;

	public AddSourcePageDataAccess(IAddSourcePageView addSourcePage)
	{
		pageView = addSourcePage;
		catalogConfig = new CatalogConnectionManager(SPContext.Current.Site);
		IAddSourcePageView addSourcePageView = pageView;
		addSourcePageView.SourceRowBound = (EventHandler<GridViewRowEventArgs>)Delegate.Combine(addSourcePageView.SourceRowBound, new EventHandler<GridViewRowEventArgs>(SourceRowDataBound));
	}

	public DataTable GetDataTableFromCatalogDiscovery(int startRow, int numberOfRows)
	{
		SearchForCatalogSources(startRow, numberOfRows);
		if (sources == null)
		{
			return null;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add(new DataColumn(ID));
		dataTable2.Columns.Add(new DataColumn(Name));
		dataTable2.Columns.Add(new DataColumn(Url));
		foreach (CatalogConnectionSettings source in sources)
		{
			DataRow dataRow = dataTable2.NewRow();
			dataRow[ID] = source.CatalogId;
			dataRow[Name] = source.CatalogName;
			dataRow[Url] = source.CatalogUrl;
			dataTable2.Rows.Add(dataRow);
		}
		return dataTable2;
	}

	public int GetCountFromCatalogDiscovery()
	{
		if (totalNumOfSources != -1)
		{
			return totalNumOfSources;
		}
		SearchForCatalogSources(checked(pageView.PageIndex * pageView.PageSize), pageView.PageSize);
		return totalNumOfSources;
	}

	internal bool AddSourcesToCatalogConfig()
	{
		//IL_01b2: Expected O, but got Unknown
		try
		{
			if (!string.IsNullOrEmpty(pageView.ManualSourceUrl))
			{
				CatalogConnectionSettings catalogConnectionSettings = new CatalogConnectionSettings();
				catalogConnectionSettings.CatalogUrl = SPHttpUtility.UrlPathEncode(pageView.ManualSourceUrl, false);
				catalogConnectionSettings.CatalogName = pageView.ManualSourceUrl;
				catalogConnectionSettings.IsSite = pageView.IsSite;
				CatalogConnectionSettings catalogInfo = catalogConnectionSettings;
				catalogConfig.AddCatalogConnection(catalogInfo);
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (GridViewRow row in pageView.Rows)
			{
				HtmlInputCheckBox htmlInputCheckBox = (HtmlInputCheckBox)row.FindControl("select");
				HtmlInputHidden htmlInputHidden = (HtmlInputHidden)row.FindControl("itemId");
				if (htmlInputCheckBox.Checked && !htmlInputCheckBox.Disabled && !string.IsNullOrEmpty(htmlInputHidden.Value))
				{
					hashSet.Add(htmlInputHidden.Value);
				}
			}
			if (hashSet.Count > 0)
			{
				if (!SearchForCatalogSources(checked(pageView.PageIndex * pageView.PageSize), pageView.PageSize))
				{
					return false;
				}
				foreach (string catalogToAdd in hashSet)
				{
					IEnumerable<CatalogConnectionSettings> source = sources;
					Func<CatalogConnectionSettings, bool> predicate = (CatalogConnectionSettings info) => info.CatalogUrl == catalogToAdd;
					CatalogConnectionSettings catalogConnectionSettings2 = source.FirstOrDefault(predicate);
					if (catalogConnectionSettings2 != null)
					{
						catalogConfig.AddCatalogConnection(catalogConnectionSettings2);
					}
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(902045u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AddCatalogSourcePage.AddSourcesToCatalogConfig; Unable to add catalog source; Exception: {0}", ((Exception)(object)ex2).Message);
			pageView.PageErrorMsg = SPHttpUtility.NoEncode(((Exception)(object)ex2).Message);
			return false;
		}
		finally
		{
			catalogConfig.Update();
		}
		return true;
	}

	private void SourceRowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType != DataControlRowType.DataRow)
		{
			return;
		}
		HtmlInputHidden htmlInputHidden = (HtmlInputHidden)e.Row.FindControl("itemId");
		if (htmlInputHidden != null)
		{
			DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			htmlInputHidden.Value = dataRowView[Url].ToString();
			if (catalogConfig.Contains(htmlInputHidden.Value))
			{
				HtmlInputCheckBox htmlInputCheckBox = (HtmlInputCheckBox)e.Row.FindControl("select");
				htmlInputCheckBox.Checked = true;
				htmlInputCheckBox.Disabled = true;
			}
		}
	}

	private bool SearchForCatalogSources(int startRow, int numberOfRows)
	{
		//IL_0060: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(pageView.PageErrorMsg))
		{
			return false;
		}
		try
		{
			if (sources == null)
			{
				if (!pageView.IsSite)
				{
					sources = CatalogDiscovery.GetAvailableCatalogsFromSearch(startRow, numberOfRows, ref totalNumOfSources, pageView.SearchFilter);
				}
				else
				{
					sources = CatalogDiscovery.GetAvailableSitesFromSearch(startRow, numberOfRows, ref totalNumOfSources);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(824396u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AddSourcePageDataAccess.GetDataTableFromCatalogDiscovery; Unable to get available catalogs from search; Exception: {0}", ((Exception)(object)ex2).Message);
			pageView.PageErrorMsg = SPHttpUtility.NoEncode(Resources.GetString("IBCatalogDiscoverySearchFailure") + ((Exception)(object)ex2).Message);
			return false;
		}
		return true;
	}
}
