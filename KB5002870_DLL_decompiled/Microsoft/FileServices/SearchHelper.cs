using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal class SearchHelper : ISearchHelper
{
	public static readonly Guid LocalSharePointResultsSourceId;

	private static ISearchHelper s_searchHelper;

	private static readonly string[] DriveItemProperties;

	private static readonly Guid EncodeDecodedUrlsDuringNormalizationKillSwitch;

	public static ISearchHelper Instance { get; internal set; }

	static SearchHelper()
	{
		LocalSharePointResultsSourceId = Guid.Parse("8413cd39-2156-4e00-b54d-11efd9abdb89");
		DriveItemProperties = new string[22]
		{
			"Created", "Size", "UniqueId", "ListItemId", "IsContainer", "Size", "Path", "ServerRedirectedURL", "SPWebUrl", "LastModifiedTime",
			"FileName", "ResultTypeId", "ProgId", "AuthorOWSUser", "EditorOWSUser", "WebId", "SiteID", "ListID", "ParentId", "ParentLink",
			"SharedWithDetails", "SiteTemplateId"
		};
		EncodeDecodedUrlsDuringNormalizationKillSwitch = Guid.Parse("5e3a44e2-7501-4e61-83ac-db774ca50f27");
		Instance = new SearchHelper();
	}

	public Tuple<DataTable, string> ExecuteKeywordQuerySearch(string queryText, string queryTemplate, bool hasElevationPermissions, ISPWebWrapper webWrapper, params string[] fields)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		CodeToRunElevated val = null;
		int? top = null;
		int? skipToken = null;
		List<Tuple<string, SortDirection>> orderBy = null;
		TryParseSearchRequestParameters(out top, out skipToken, out orderBy);
		top = top ?? 200;
		skipToken = skipToken ?? 0;
		KeywordQuery val2 = new KeywordQuery();
		val2.EnableSorting = true;
		((Query)val2).QueryTemplate = queryTemplate;
		((Query)val2).QueryText = queryText;
		((Query)val2).RowLimit = top.GetValueOrDefault();
		((Query)val2).SourceId = LocalSharePointResultsSourceId;
		((Query)val2).StartRow = skipToken.GetValueOrDefault();
		((Query)val2).TrimDuplicates = false;
		KeywordQuery keywordQuery = val2;
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.SearchClientTypeKillSwitch, "04/16/2018", "SearchClientTypeKillSwitch"))
		{
			AddClientTypeAndFunctionToKeywordQuery(keywordQuery, "Vroom Search Api", webWrapper);
		}
		if (FileServiceHelper.WasIncludeCrossGeoResultsSpecified(((Query)keywordQuery).StartRow, ((Query)keywordQuery).RowLimit))
		{
			((Query)keywordQuery).Properties["EnableMultiGeoSearch"] = true;
			((Query)keywordQuery).EnableQueryRules = false;
			((Query)keywordQuery).ProcessPersonalFavorites = false;
			((Query)keywordQuery).ProcessBestBets = false;
		}
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2SupportOrderByForSearch) && orderBy != null)
		{
			foreach (Tuple<string, SortDirection> item in orderBy)
			{
				keywordQuery.SortList.Add(item.Item1, item.Item2);
			}
		}
		if (fields != null && fields.Length > 0)
		{
			keywordQuery.SelectProperties.Clear();
			foreach (string value in fields)
			{
				keywordQuery.SelectProperties.Add(value);
			}
		}
		SearchExecutor searchExecutor = new SearchExecutor();
		ResultTableCollection results = null;
		if (hasElevationPermissions)
		{
			if (FileServiceHelper.IsAppOnlyRequest())
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						results = searchExecutor.ExecuteQueryWithTracing(keywordQuery);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			else
			{
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					results = searchExecutor.ExecuteQueryWithTracing(keywordQuery);
				}
			}
		}
		else
		{
			results = searchExecutor.ExecuteQueryWithTracing(keywordQuery);
		}
		ResultTable val3 = results.Filter(results.QueryId, "TableType", (object)KnownTableTypes.RelevantResults).First();
		ULS.SendTraceTag(22418575u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Search returned {0} results", new object[1] { val3.RowCount });
		string skipTokenForSearch = GetSkipTokenForSearch(val3.RowCount, val3.TotalRows, top, skipToken);
		return Tuple.Create(val3.Table, skipTokenForSearch);
	}

	internal static string CreatePrefixQueryText(string term)
	{
		string result = "*";
		if (string.IsNullOrEmpty(term))
		{
			return result;
		}
		if (WordSeparator.ContainsMultipleWords(term))
		{
			term = string.Join(" ", WordSeparator.Tokenize(term));
		}
		term = term.Replace("'", "''");
		return (term.LastIndexOf("*", StringComparison.InvariantCulture) == term.Length - 1 || term.LastIndexOf(" ", StringComparison.InvariantCulture) == term.Length - 1) ? term.Trim() : string.Format("({0}) OR ({0}*)", term);
	}

	internal static DateTime GetDateTimeValue(DataRow row, string columnName)
	{
		object obj = null;
		try
		{
			obj = row[columnName];
			if (obj == null)
			{
				return DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
			}
			if (obj is DateTime dateTime)
			{
				return dateTime.ToUniversalTime();
			}
			string text = obj.ToString();
			if (string.IsNullOrEmpty(text))
			{
				return DateTime.MinValue;
			}
			return DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
		}
		catch
		{
			ULS.SendTraceTag(22381705u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to get DateTime for column '{0}' (raw value '{1}')", new object[2]
			{
				columnName,
				obj ?? "<null>"
			});
			throw;
		}
	}

	internal static Guid GetGuidValue(DataRow row, string columnName)
	{
		object obj = null;
		try
		{
			obj = row[columnName];
			if (obj == null)
			{
				return Guid.Empty;
			}
			if (!(obj is Guid result))
			{
				string text = obj.ToString();
				if (string.IsNullOrEmpty(text))
				{
					return Guid.Empty;
				}
				return Guid.Parse(text);
			}
			return result;
		}
		catch
		{
			ULS.SendTraceTag(22381706u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to get Guid for column '{0}' (raw value '{1}')", new object[2]
			{
				columnName,
				obj ?? "<null>"
			});
			throw;
		}
	}

	internal static string GetStringValue(DataRow row, string columnName)
	{
		object obj = null;
		try
		{
			obj = row[columnName];
			if (obj == null)
			{
				return null;
			}
			string value = obj.ToString();
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return obj.ToString();
		}
		catch
		{
			ULS.SendTraceTag(22381707u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to get data for column '{0}' (raw value '{1}')", new object[2]
			{
				columnName,
				obj ?? "<null>"
			});
			throw;
		}
	}

	internal static string GetUrlValue(DataRow row, string columnName, bool requiresEncode = false)
	{
		string text = GetStringValue(row, columnName);
		if (text != null)
		{
			text = text.TrimEnd('/');
			if (!FeatureHelper.Instance.IsKilled(EncodeDecodedUrlsDuringNormalizationKillSwitch, "20180328", "EncodeDecodedUrlsDuringNormalizationKillSwitch") && requiresEncode)
			{
				text = SPHttpUtility.UrlPathEncode(text, false);
			}
		}
		return text;
	}

	internal static void TryParseSearchRequestParameters(out int? top, out int? skipToken, out List<Tuple<string, SortDirection>> orderBy)
	{
		TryParseRequestParameters(SearchHelperConstants.SearchPropertyMap, out top, out skipToken, out orderBy);
	}

	internal static void TryParseSharedWithMeRequestParameters(out int? top, out int? skipToken, out Tuple<string, SortDirection> orderBy)
	{
		List<Tuple<string, SortDirection>> orderBy2 = null;
		orderBy = null;
		TryParseRequestParameters(SearchHelperConstants.SWMPropertyMap, out top, out skipToken, out orderBy2);
		if (orderBy2 != null)
		{
			orderBy = orderBy2.FirstOrDefault();
		}
	}

	internal static void TryParseRequestParameters(Dictionary<string, Tuple<string, SortDirection>> map, out int? top, out int? skipToken, out List<Tuple<string, SortDirection>> orderBy)
	{
		top = null;
		skipToken = null;
		orderBy = null;
		if (RESTfulOperationContext.Current == null || RESTfulOperationContext.Current.Query == null)
		{
			return;
		}
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.CapTopInsteadOfFailingKillSwitch, "20180129", "CapTopInsteadOfFailingKillSwitch"))
		{
			top = RESTfulOperationContext.Current.Query.GetRowLimit();
		}
		else
		{
			top = RESTfulOperationContext.Current.Query.QueryableExpression.Take;
		}
		IList<EdmParserNode> orderBys = RESTfulOperationContext.Current.Query.QueryableExpression.OrderBys;
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2SupportOrderByForSearch) && orderBys != null)
		{
			foreach (EdmParserNode item in orderBys)
			{
				if (orderBy == null)
				{
					orderBy = new List<Tuple<string, SortDirection>>();
				}
				string key = string.Join(" ", item.Exp1.Value, item.Value);
				if (map.ContainsKey(key))
				{
					orderBy.Add(map[key]);
					continue;
				}
				throw new NotSupportedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, $"Sorting on '{item.Exp1.Value}' isn't supported.");
			}
		}
		if (int.TryParse(RESTfulOperationContext.Current.Query.QueryableExpression.SkipToken, out var result))
		{
			skipToken = result;
		}
	}

	internal static void AddClientTypeAndFunctionToKeywordQuery(KeywordQuery keywordQuery, string clientFunction, ISPWebWrapper webWrapper)
	{
		StringBuilder stringBuilder = new StringBuilder("VroomAPI");
		if (FileServiceHelper.IsPersonalSite(webWrapper))
		{
			stringBuilder.Append("_odb");
		}
		if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.ClientId != null)
		{
			stringBuilder.AppendFormat("_{0}", SPAppRequestContext.Current.ClientId);
		}
		((Query)keywordQuery).ClientType = stringBuilder.ToString();
		((Query)keywordQuery).Properties["ClientFunction"] = clientFunction;
	}

	internal static void SetQuerySelectProperties(KeywordQuery keywordQuery)
	{
		keywordQuery.SelectProperties.Clear();
		string[] driveItemProperties = DriveItemProperties;
		foreach (string value in driveItemProperties)
		{
			keywordQuery.SelectProperties.Add(value);
		}
	}

	internal static string GetSkipTokenForSearch(int rowCount, int totalRows, int? rowLimit, int? startRow)
	{
		if (rowCount + startRow.GetValueOrDefault() == totalRows)
		{
			return null;
		}
		if (!rowLimit.HasValue)
		{
			return (startRow.GetValueOrDefault() + rowCount).ToString();
		}
		return (startRow.GetValueOrDefault() + (rowLimit ?? 0)).ToString();
	}

	internal static SearchResultEntitySet ExecuteKeywordQuerySearchForDriveItems(string queryText, string queryTemplate, bool hasElevationPermissions, ISPWebWrapper webWrapper)
	{
		Tuple<DataTable, string> tuple = Instance.ExecuteKeywordQuerySearch(queryText, queryTemplate, hasElevationPermissions, webWrapper, DriveItemProperties);
		List<FileSystemItem> list = new List<FileSystemItem>();
		foreach (DataRow row in tuple.Item1.Rows)
		{
			try
			{
				string siteId = row["SiteId"].ToString();
				string webId = row["WebId"].ToString();
				string listId = row["ListId"].ToString();
				string internalId = row["UniqueId"].ToString();
				string listItemId = row["ListItemId"].ToString();
				string parentId = row["ParentId"].ToString();
				string parentLink = row["ParentLink"].ToString();
				string webTemplateId = row["SiteTemplateId"].ToString();
				string fileName = row["FileName"].ToString();
				long size = long.Parse(row["size"].ToString());
				bool isFolder = bool.Parse(row["IsContainer"].ToString());
				string url = row["Path"].ToString();
				string serverRedirectedUrl = null;
				string webUrl = null;
				try
				{
					serverRedirectedUrl = row["ServerRedirectedURL"].ToString();
					webUrl = row["SPWebUrl"].ToString();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19678557u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception : {0}", new object[1] { ex.ToString() });
				}
				DateTime dateTime = DateTime.Parse(row["LastModifiedTime"].ToString());
				DateTime dateTime2 = DateTime.Parse(row["Created"].ToString());
				try
				{
					dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
					dateTime2 = DateTime.SpecifyKind(dateTime2, DateTimeKind.Utc);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(19173409u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "timeLastModified : {0}, timeCreated : {1}", new object[2] { dateTime, dateTime2 });
					ULS.SendTraceTag(19173410u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception converting time to UTC. Exception : {0}", new object[1] { ex2.Message });
				}
				string progId = row["ProgId"].ToString();
				Identity identityFromOWSUser = FileServiceHelper.GetIdentityFromOWSUser(row["AuthorOWSUser"].ToString());
				Identity identityFromOWSUser2 = FileServiceHelper.GetIdentityFromOWSUser(row["EditorOWSUser"].ToString());
				bool isItemShared = !string.IsNullOrEmpty(row["SharedWithDetails"] as string);
				FileSystemItem item = new FileSystemItem(siteId, webId, listId, parentId, parentLink, fileName, internalId, listItemId, size, isFolder, url, serverRedirectedUrl, dateTime, dateTime2, progId, identityFromOWSUser, identityFromOWSUser2, webUrl, isItemShared, webTemplateId);
				list.Add(item);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(19173411u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception : {0}", new object[1] { ex3.ToString() });
			}
		}
		return new SearchResultEntitySet(list, tuple.Item2);
	}
}
