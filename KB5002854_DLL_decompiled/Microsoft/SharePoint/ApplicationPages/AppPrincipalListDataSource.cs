using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppPrincipalListDataSource
{
	public static readonly int MaxItemCountToFetch = 2000;

	private SPWeb m_web;

	private AppPrincipalListDataSourceScope m_scope;

	public int SelectCount { get; private set; }

	public AppPrincipalListDataSource(SPWeb web, AppPrincipalListDataSourceScope scope)
	{
		m_web = web;
		m_scope = scope;
	}

	public DataView ListApps(string sortExpression)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPAppPrincipalPermissionsManager val = new SPAppPrincipalPermissionsManager(m_web);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentUICulture;
		dataTable.Columns.Add("Id", typeof(string));
		dataTable.Columns.Add("Title", typeof(string));
		IEnumerable<SPAppPrincipalInfo> enumerable = ((m_scope != AppPrincipalListDataSourceScope.Web) ? val.GetAppPrincipalsHavingPermissionInSite() : val.GetAppPrincipalsHavingPermissionInWeb());
		foreach (SPAppPrincipalInfo item in enumerable)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Id"] = item.Name;
			dataRow["Title"] = item.Title;
			dataTable.Rows.Add(dataRow);
		}
		SelectCount = dataTable.Rows.Count;
		DataView defaultView = dataTable.DefaultView;
		if (!string.IsNullOrEmpty(sortExpression))
		{
			defaultView.Sort = sortExpression;
		}
		return defaultView;
	}

	public DataView SelectApps(int startRowIndex, int maximumRows, string searchString)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		AppRegistration val = new AppRegistration(SPServiceContext.Current);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentUICulture;
		dataTable.Columns.Add("Id", typeof(string));
		dataTable.Columns.Add("Title", typeof(string));
		List<SPAppPrincipalInfo> list;
		if (string.IsNullOrWhiteSpace(searchString))
		{
			ReadOnlyCollection<SPAppPrincipalInfo> appPrincipalsHavingPermissions = val.GetAppPrincipalsHavingPermissions(MaxItemCountToFetch);
			list = new List<SPAppPrincipalInfo>(appPrincipalsHavingPermissions);
		}
		else
		{
			searchString = searchString.Trim();
			list = new List<SPAppPrincipalInfo>();
			SPAppPrincipalInfo appInfo = val.GetAppInfo(searchString, false);
			if (appInfo != null)
			{
				list.Add(appInfo);
			}
			if (!SPClaimEncodingManager.IsEncodedClaim(searchString))
			{
				string text = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, searchString, true);
				appInfo = val.GetAppInfo(text, false);
				if (appInfo != null && list.FirstOrDefault((SPAppPrincipalInfo item) => item.Name == appInfo.Name) == null)
				{
					list.Add(appInfo);
				}
				text = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, searchString, false);
				appInfo = val.GetAppInfo(text, false);
				if (appInfo != null && list.FirstOrDefault((SPAppPrincipalInfo item) => item.Name == appInfo.Name) == null)
				{
					list.Add(appInfo);
				}
			}
		}
		SelectCount = list.Count;
		list.Sort((SPAppPrincipalInfo x, SPAppPrincipalInfo y) => string.Compare(x.Title, y.Title, StringComparison.CurrentCulture));
		if (startRowIndex >= list.Count)
		{
			startRowIndex = 0;
		}
		if (startRowIndex + maximumRows > list.Count)
		{
			maximumRows = list.Count - startRowIndex;
		}
		list = list.GetRange(startRowIndex, maximumRows);
		foreach (SPAppPrincipalInfo item in list)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Id"] = item.Name;
			dataRow["Title"] = item.Title;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable.DefaultView;
	}

	public int SelectAppsCount(string searchString)
	{
		return SelectCount;
	}
}
