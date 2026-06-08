using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class CatalogDiscovery
{
	private const string TitleManagedProperty = "Title";

	private const string PathManagedProperty = "Path";

	private const string DescriptionManagedProperty = "Description";

	private const string SPSiteURLManagedProperty = "SPSiteURL";

	private const string SiteTitleManagedProperty = "SiteTitle";

	private const string ListUrlManagedProperty = "ListUrl";

	private const string ListIDManagedProperty = "ListID";

	private const string ListItemIDManagedProperty = "ListItemID";

	private const string ListParentUrlManagedProperty = "SPSiteUrl";

	private const string CatalogSettingsProperty = "PublishingCatalogSettings";

	private static string CatalogConfigKeywordQueryString => "NOT contentclass:STS_ListItem AND contentclass:STS_List AND IsPublishingCatalog:" + bool.TrueString;

	internal static List<CatalogConnectionSettings> GetAvailableCatalogsFromSearch(int startRow, int numberOfRows, ref int totalRow, string queryTextToAdd, SPSite site = null)
	{
		if (startRow < 0)
		{
			throw new ArgumentOutOfRangeException("startRow");
		}
		if (numberOfRows < 0)
		{
			throw new ArgumentOutOfRangeException("numberOfRows");
		}
		string[] propertiesToQuery = new string[5] { "Title", "Description", "ListID", "ListUrl", "SPSiteUrl" };
		ResultTable val = IssueQuery(startRow, numberOfRows, propertiesToQuery, null, queryTextToAdd, site);
		DataTable dataTable = DataTableFromResultTable(val);
		if (dataTable == null || dataTable.Columns.Count == 0 || dataTable.Rows.Count == 0)
		{
			ULS.SendTraceTag(824415u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogDiscovery.GetAvailableCatalogsFromSearch; Search complete, no available catalogs has been found.");
			return null;
		}
		totalRow = val.TotalRows;
		List<CatalogConnectionSettings> list = new List<CatalogConnectionSettings>(numberOfRows);
		list.AddRange((from DataRow row in dataTable.Rows
			select new CatalogConnectionSettings
			{
				CatalogName = row["Title"].ToString(),
				CatalogId = row["ListID"].ToString(),
				CatalogDescription = row["Description"].ToString(),
				CatalogUrl = row["ListUrl"].ToString(),
				CatalogSiteUrl = row["SPSiteUrl"].ToString(),
				IsSite = false
			}).Distinct());
		ULS.SendTraceTag(824416u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogDiscovery.GetAvailableCatalogsFromSearch; Search complete, number of available catalogs returned: {0}.", list.Count());
		return list;
	}

	internal static CatalogConnectionSettings GetCatalogInfoFromSearch(string catalogPath, bool isID = false, SPSite site = null, string catalogSitePath = "")
	{
		CatalogConnectionSettings catalogConnectionSettings = new CatalogConnectionSettings();
		catalogConnectionSettings.CatalogUrl = catalogPath;
		CatalogConnectionSettings result = catalogConnectionSettings;
		if (string.IsNullOrEmpty(catalogPath))
		{
			return result;
		}
		string text = (isID ? "ListID" : "ListUrl");
		string queryTextToAdd = text + ":" + SearchUtilities.PrepValueForSearch(catalogPath) + (isID ? (" spsiteUrl:" + catalogSitePath) : string.Empty);
		string[] propertiesToQuery = new string[6] { "Title", "ListUrl", "Description", "ListID", "SPSiteUrl", "PublishingCatalogSettings" };
		ResultTable result2 = IssueQuery(0, 1, propertiesToQuery, null, queryTextToAdd, site);
		DataTable dataTable = DataTableFromResultTable(result2);
		if (dataTable == null || dataTable.Columns.Count == 0 || dataTable.Rows.Count == 0)
		{
			ULS.SendTraceTag(1585698u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogDiscovery.GetCatalogInfoFromSearch; Search complete, no available catalogs has been found.");
			return result;
		}
		DataRow dataRow = dataTable.Rows[0];
		CatalogConnectionSettings catalogConnectionSettings2 = new CatalogConnectionSettings();
		catalogConnectionSettings2.CatalogName = dataRow["Title"].ToString();
		catalogConnectionSettings2.CatalogId = dataRow["ListID"].ToString();
		catalogConnectionSettings2.CatalogDescription = dataRow["Description"].ToString();
		catalogConnectionSettings2.CatalogUrl = dataRow["ListUrl"].ToString();
		catalogConnectionSettings2.IsSite = false;
		catalogConnectionSettings2.CatalogSettings = (dataTable.Columns.Contains("PublishingCatalogSettings") ? (dataRow["PublishingCatalogSettings"] as string) : string.Empty);
		catalogConnectionSettings2.CatalogSiteUrl = dataRow["SPSiteUrl"] as string;
		return catalogConnectionSettings2;
	}

	internal static IEnumerable<CatalogConnectionSettings> GetAvailableSitesFromSearch(int startRow, int numberOfRows, ref int totalRow)
	{
		if (startRow < 0)
		{
			throw new ArgumentOutOfRangeException("startRow");
		}
		if (numberOfRows < 0)
		{
			throw new ArgumentOutOfRangeException("numberOfRows");
		}
		List<CatalogConnectionSettings> list = new List<CatalogConnectionSettings>(numberOfRows);
		string[] propertiesToQuery = new string[5] { "Title", "Path", "Description", "SPSiteURL", "SiteTitle" };
		ResultTable val = IssueQuery(startRow, numberOfRows, propertiesToQuery, "SPSiteURL", null);
		DataTable dataTable = DataTableFromResultTable(val);
		if (dataTable == null || dataTable.Columns.Count == 0 || dataTable.Rows.Count == 0)
		{
			return null;
		}
		totalRow = val.TotalRows;
		for (int i = 0; i < dataTable.Rows.Count; i = checked(i + 1))
		{
			CatalogConnectionSettings catalogConnectionSettings = new CatalogConnectionSettings();
			catalogConnectionSettings.CatalogName = dataTable.Rows[i]["SiteTitle"].ToString();
			catalogConnectionSettings.CatalogUrl = dataTable.Rows[i]["SPSiteURL"].ToString();
			catalogConnectionSettings.IsSite = true;
			CatalogConnectionSettings item = catalogConnectionSettings;
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		ULS.SendTraceTag(824417u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogDiscovery.GetAvailableSitesFromSearch; Search complete, number of available sites returned: {0}.", list.Count());
		return list;
	}

	private static ResultTable IssueQuery(int startRow, int numberOfRows, IEnumerable<string> propertiesToQuery, string trimDuplicateProperty, string queryTextToAdd, SPSite site = null)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (site == null && (SPContext.Current == null || SPContext.Current.Site == null))
		{
			throw new ArgumentException("site is null and there is no site in request context.");
		}
		if (site == null)
		{
			site = SPContext.Current.Site;
		}
		KeywordQuery val = new KeywordQuery(site);
		((Query)val).ResultTypes = (ResultType)1;
		((Query)val).StartRow = startRow;
		((Query)val).RowLimit = numberOfRows;
		((Query)val).TrimDuplicates = false;
		((Query)val).QueryText = ((queryTextToAdd == null) ? CatalogConfigKeywordQueryString : (CatalogConfigKeywordQueryString + " " + queryTextToAdd));
		KeywordQuery val2 = val;
		if (propertiesToQuery != null)
		{
			foreach (string item in propertiesToQuery)
			{
				val2.SelectProperties.Add(item);
			}
		}
		if (trimDuplicateProperty != null)
		{
			val2.TrimDuplicatesOnProperty = trimDuplicateProperty;
		}
		((Query)val2).Properties[CatalogSearchContext.CatalogDoNotOverwriteKey] = "True";
		try
		{
			ResultTableCollection val3 = ((Query)val2).Execute();
			if (!val3.Exists((ResultType)1))
			{
				return null;
			}
			return val3[(ResultType)1];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(824450u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CatalogDiscovery.IssueQuery; Query for available lists failed from site collection {0}.", site.Url);
			if (ex is SearchServiceNotFoundException || ex is FaultException || ex is UnauthorizedAccessException || ex is TimeoutException)
			{
				throw new SPException(ex.Message);
			}
			throw;
		}
	}

	private static DataTable DataTableFromResultTable(ResultTable result)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable2 = dataTable;
		dataTable2.Load((IDataReader)result, LoadOption.OverwriteChanges);
		return dataTable2;
	}
}
