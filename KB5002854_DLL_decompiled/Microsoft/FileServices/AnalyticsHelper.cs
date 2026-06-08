using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Web;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.SitesApi;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.FileServices;

internal static class AnalyticsHelper
{
	private const string ClientRequestIdHeader = "client-request-id";

	private const string ActivitiesExpand = "Activities";

	internal const string ExoSitePath = "/api/beta/Users('{0}')/files";

	internal const string ExoGroupSitePath = "/api/beta/Groups('{0}')/files";

	internal const string RESTAPINotEnabledForBusiness = "RESTAPINotEnabledForBusiness";

	internal const string RESTAPINotEnabledForGroup = "RESTAPINotEnabledForGroup";

	internal const int SpoolsSlaInSeconds = 3600;

	private const string GraphIdFormat = "SPO_{0}_{1}";

	private const char DriveCompositeIdSeparator = ',';

	private const int LimitOfListItemUniqueId = 20;

	internal const int MaxConcurrentHttpOperations = 100;

	internal const int MaxIdleTimeout = 50000;

	private static char[] PreferHeaderDelimeter = new char[1] { ',' };

	private static char[] KeyValueHeaderDelimeter = new char[1] { '=' };

	private static string UserAgent = "SPO VroomFileAnalytics";

	internal static string[] FileApiFileTypeWhiteList = new string[24]
	{
		"docx", "xlsx", "pptx", "doc", "xls", "ppt", "pdf", "vsdx", "vsdm", "vsd",
		"vdx", "vdw", "vss", "vssm", "vssx", "vst", "vstm", "vstx", "vtx", "vsx",
		"odc", "ods", "odt", "odp"
	};

	internal static string[] SiteApiFileTypeWhiteList = new string[25]
	{
		"docx", "xlsx", "pptx", "doc", "xls", "ppt", "pdf", "vsdx", "vsdm", "vsd",
		"vdx", "vdw", "vss", "vssm", "vssx", "vst", "vstm", "vstx", "vtx", "vsx",
		"odc", "ods", "odt", "odp", "aspx"
	};

	internal static void UpdateActivityStatFromAnalyticsStatsJson(JToken jToken, ref ActivityStat activityStat)
	{
		if (activityStat == null)
		{
			activityStat = new ActivityStat();
		}
		activityStat.Interval = ((jToken[(object)"Interval"] != null) ? ((object)jToken[(object)"Interval"]).ToString() : string.Empty);
		activityStat.IncompleteData = ((jToken[(object)"IncompleteData"] != null) ? ((IncompleteData)jToken[(object)"IncompleteData"].ToObject(typeof(IncompleteData))) : null);
		activityStat.StartDateTime = ((jToken[(object)"StartDateTime"] != null) ? ((DateTime)jToken[(object)"StartDateTime"]) : DateTime.MinValue);
		activityStat.ViewCount = ((jToken[(object)"ViewCount"] != null) ? Convert.ToInt32(((object)jToken[(object)"ViewCount"]).ToString()) : 0);
		activityStat.ViewerCount = ((jToken[(object)"ViewerCount"] != null) ? Convert.ToInt32(((object)jToken[(object)"ViewerCount"]).ToString()) : 0);
		activityStat.IsTrending = ((jToken[(object)"IsTrending"] != null) ? ((object)jToken[(object)"IsTrending"]).ToString() : null);
	}

	internal static void UpdateActivityFromActivityStatsJson(JToken jToken, ref AnalyticsActivity activity)
	{
		if (activity == null)
		{
			activity = new AnalyticsActivity();
		}
		activity.ActivityDateTime = ((jToken[(object)"ActivityDateTime"] != null) ? ((DateTime)jToken[(object)"ActivityDateTime"]) : DateTime.MinValue);
		activity.ActivityType = ((jToken[(object)"ActivityType"] != null) ? ((object)jToken[(object)"ActivityType"]).ToString() : string.Empty);
		if (jToken[(object)"Location"] != null)
		{
			activity.Location = new PhysicalAddress();
			activity.Location.City = ((jToken[(object)"City"] != null) ? ((object)jToken[(object)"City"]).ToString() : string.Empty);
			activity.Location.CountryOrRegion = ((jToken[(object)"CountryOrRegion"] != null) ? ((object)jToken[(object)"CountryOrRegion"]).ToString() : string.Empty);
			activity.Location.PostOfficeBox = ((jToken[(object)"PostOfficeBox"] != null) ? ((object)jToken[(object)"PostOfficeBox"]).ToString() : string.Empty);
			activity.Location.PostalCode = ((jToken[(object)"PostalCode"] != null) ? ((object)jToken[(object)"PostalCode"]).ToString() : string.Empty);
			activity.Location.State = ((jToken[(object)"State"] != null) ? ((object)jToken[(object)"State"]).ToString() : string.Empty);
			activity.Location.Street = ((jToken[(object)"Street"] != null) ? ((object)jToken[(object)"Street"]).ToString() : string.Empty);
			activity.Location.Type = ((jToken[(object)"Type"] != null) ? ((object)jToken[(object)"Type"]).ToString() : string.Empty);
		}
		if (jToken[(object)"Actor"] != null)
		{
			activity.Actor = new IdentitySet();
			if (jToken[(object)"Actor"][(object)"User"] != null)
			{
				activity.Actor.User = new Identity();
				activity.Actor.User.Id = ((jToken[(object)"Actor"][(object)"User"][(object)"Id"] != null) ? ((object)jToken[(object)"Actor"][(object)"User"][(object)"Id"]).ToString() : string.Empty);
				activity.Actor.User.Name = ((jToken[(object)"Actor"][(object)"User"][(object)"DisplayName"] != null) ? ((object)jToken[(object)"Actor"][(object)"User"][(object)"DisplayName"]).ToString() : string.Empty);
				activity.Actor.User.Email = ((jToken[(object)"Actor"][(object)"User"][(object)"Email"] != null) ? ((object)jToken[(object)"Actor"][(object)"User"][(object)"Email"]).ToString() : string.Empty);
			}
			if (jToken[(object)"Actor"][(object)"Application"] != null)
			{
				activity.Actor.Application = new Identity();
				activity.Actor.Application.Id = ((jToken[(object)"Actor"][(object)"Application"][(object)"Id"] != null) ? ((object)jToken[(object)"Actor"][(object)"Application"][(object)"Id"]).ToString() : string.Empty);
				activity.Actor.Application.Name = ((jToken[(object)"Actor"][(object)"Application"][(object)"DisplayName"] != null) ? ((object)jToken[(object)"Actor"][(object)"Application"][(object)"DisplayName"]).ToString() : string.Empty);
			}
		}
	}

	internal static ActivityStat ParseAnalyticsReturnFromExo(string responseString, string exofacet)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)42), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)3), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		ActivityStat activityStat = new ActivityStat();
		try
		{
			JObject val2 = (JObject)JsonConvert.DeserializeObject(responseString);
			if (val2[exofacet] != null)
			{
				UpdateActivityStatFromAnalyticsStatsJson(val2[exofacet], ref activityStat);
			}
			bool displayNamesOfFileViewers = GetDisplayNamesOfFileViewers();
			if (val2["ActivityStats"] != null && displayNamesOfFileViewers)
			{
				activityStat.Activities = new List<AnalyticsActivity>();
				foreach (JToken item in (IEnumerable<JToken>)val2["ActivityStats"])
				{
					AnalyticsActivity activity = new AnalyticsActivity();
					UpdateActivityFromActivityStatsJson(item, ref activity);
					activityStat.Activities.Add(activity);
				}
			}
			else
			{
				activityStat.Activities = null;
			}
			activityStat.DisplayNamesOfFileViewers = displayNamesOfFileViewers;
			((QosEventBase)val).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return activityStat;
		}
		catch (Exception ex)
		{
			((QosEventBase)val).SetResult((QosErrorType)2, ex.GetType().ToString(), 0, ex.Message);
			throw;
		}
		finally
		{
			LogQosEvent((IQosEvent)(object)val, null);
		}
	}

	internal static AnalyticsItemEntitySet ParsePopularItemsReturnFromExo(string response)
	{
		Tuple<List<FileSystemItem>, string> tuple = ParseFileSystemItemsReturnFromExo(response);
		List<FileSystemItem> item = tuple.Item1;
		string item2 = tuple.Item2;
		return new AnalyticsItemEntitySet(item, item2);
	}

	internal static SearchResultEntitySet ParseDriveSearchItemsReturnFromExo(string response)
	{
		Tuple<List<FileSystemItem>, string> tuple = ParseFileSystemItemsReturnFromExo(response);
		List<FileSystemItem> item = tuple.Item1;
		string item2 = tuple.Item2;
		return new SearchResultEntitySet(item, item2);
	}

	private static Tuple<List<FileSystemItem>, string> ParseFileSystemItemsReturnFromExo(string response)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		List<FileSystemItem> list = new List<FileSystemItem>();
		JObject val = (JObject)JsonConvert.DeserializeObject(response);
		foreach (JToken item3 in (IEnumerable<JToken>)val["value"])
		{
			using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor("VroomFileAnalytics.SendHttpRequestToExo.ParseFileSystemItemsReturnFromExo", TaggingUtilities.ReserveTag(23127073u), TaggingUtilities.ReserveTag(23127074u), TaggingUtilities.ReserveTag(23127075u));
			try
			{
				string fileName = ((object)item3[(object)"FileName"]).ToString();
				string graphId = ((object)item3[(object)"Id"]).ToString();
				string item = GetDriveIdAndItemIdFromGraphId(graphId).Item2;
				long size = ((item3[(object)"FileSize"] != null) ? Convert.ToInt64(item3[(object)"FileSize"]) : 0);
				JToken val2 = item3[(object)"SharePointItem"];
				if (val2 == null)
				{
					iSPReliabilityMonitorWrapper.UnexpectedFailure(TaggingUtilities.ReserveTag(23421074u), "SharePoint item was null");
					SPTracer.Instance.SendTraceTag(23421075u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ParseFileSystemItemsReturnFromExo:: SharePoint item was null");
					continue;
				}
				string url = ((val2[(object)"DefaultEncodingUrl"] != null) ? ((object)val2[(object)"DefaultEncodingUrl"]).ToString() : string.Empty);
				string siteUrl = ((val2[(object)"SitePath"] != null) ? ((object)val2[(object)"SitePath"]).ToString() : string.Empty);
				string text = ((val2[(object)"SiteId"] != null) ? ((object)val2[(object)"SiteId"]).ToString() : string.Empty);
				string text2 = ((val2[(object)"WebId"] != null) ? ((object)val2[(object)"WebId"]).ToString() : string.Empty);
				string listId = ((val2[(object)"ListId"] != null) ? ((object)val2[(object)"ListId"]).ToString() : string.Empty);
				string listItemId = ((val2[(object)"ListItemId"] != null) ? ((object)val2[(object)"ListItemId"]).ToString() : string.Empty);
				string modifiedBy = ((val2[(object)"ModifiedByDisplayName"] != null) ? ((object)val2[(object)"ModifiedByDisplayName"]).ToString() : string.Empty);
				DateTime lastModifiedDateTime = ((item3[(object)"FileModifiedTime"] != null) ? ((DateTime)item3[(object)"FileModifiedTime"]) : DateTime.MinValue);
				DateTime createdDateTime = ((item3[(object)"FileCreatedTime"] != null) ? ((DateTime)item3[(object)"FileCreatedTime"]) : DateTime.MinValue);
				string empty = string.Empty;
				JToken val3 = item3[(object)"Visualization"];
				string serverRedirectUrl = string.Empty;
				if (val3 == null)
				{
					SPTracer.Instance.SendTraceTag(23421076u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ParseFileSystemItemsReturnFromExo:: visualization was null");
				}
				else
				{
					serverRedirectUrl = ((val3[(object)"AccessUrl"] != null) ? ((object)val3[(object)"AccessUrl"]).ToString() : string.Empty);
				}
				bool isFolder = false;
				_ = string.Empty;
				string listItemUniqueId = FileServiceHelper.DecodeId(item, Guid.Parse(text), Guid.Parse(text2)).ToString();
				FileSystemItem fileSystemItem = new FileSystemItem(item, text, text2, listId, listItemUniqueId, listItemId, fileName, size, isFolder, url, serverRedirectUrl, siteUrl, lastModifiedDateTime, createdDateTime, empty, modifiedBy);
				AnalyticsItem analyticsItem = new AnalyticsItem();
				ActivityStat activityStat = new ActivityStat();
				if (item3[(object)"AllTimeAnalyticsStats"] != null)
				{
					UpdateActivityStatFromAnalyticsStatsJson(item3[(object)"AllTimeAnalyticsStats"], ref activityStat);
				}
				else
				{
					SPTracer.Instance.SendTraceTag(23421078u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ParseFileSystemItemsReturnFromExo:: AllTime analytics was null");
				}
				analyticsItem.AllTime = activityStat;
				ActivityStat activityStat2 = new ActivityStat();
				if (item3[(object)"LastSevenDaysAnalyticsStats"] != null)
				{
					UpdateActivityStatFromAnalyticsStatsJson(item3[(object)"LastSevenDaysAnalyticsStats"], ref activityStat2);
				}
				else
				{
					SPTracer.Instance.SendTraceTag(23421079u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ParseFileSystemItemsReturnFromExo:: LastSevenDays analytics was null");
				}
				analyticsItem.LastSevenDays = activityStat2;
				fileSystemItem.Analytics = analyticsItem;
				list.Add(fileSystemItem);
				iSPReliabilityMonitorWrapper.Success();
			}
			catch (Exception ex)
			{
				iSPReliabilityMonitorWrapper.UnexpectedFailure(ex);
				SPTracer.Instance.SendTraceTag(23127104u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ParseFileSystemItemsReturnFromExo::Exception Parsing a single item : {0}", ex.ToString());
			}
		}
		string item2 = string.Empty;
		try
		{
			if (val["@odata.nextLink"] != null)
			{
				string text3 = ((object)val["@odata.nextLink"]).ToString();
				if (!string.IsNullOrEmpty(text3))
				{
					Uri uri = new Uri(text3);
					item2 = ExtractQuerystringParameterFromUri(uri, "$skiptoken");
				}
			}
		}
		catch (Exception ex2)
		{
			SPTracer.Instance.SendTraceTag(23127105u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ParseFileSystemItemsReturnFromExo::Exception Parsing NextLink From Exo", ex2.ToString());
		}
		return new Tuple<List<FileSystemItem>, string>(list, item2);
	}

	internal static SiteAnalyticsItemEntitySet ParseSiteSearchItemsReturnFromExo(string response)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		List<ListItem> list = new List<ListItem>();
		JObject val = (JObject)JsonConvert.DeserializeObject(response);
		foreach (JToken item2 in (IEnumerable<JToken>)val["value"])
		{
			using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor("VroomFileAnalytics.SendHttpRequestToExo.ParseSiteSearchItemsReturnFromExo", TaggingUtilities.ReserveTag(23626569u), TaggingUtilities.ReserveTag(23626570u), TaggingUtilities.ReserveTag(23626571u));
			try
			{
				string fileName = ((object)item2[(object)"FileName"]).ToString();
				string graphId = ((object)item2[(object)"Id"]).ToString();
				string item = GetDriveIdAndItemIdFromGraphId(graphId).Item2;
				JToken val2 = item2[(object)"SharePointItem"];
				if (val2 == null)
				{
					iSPReliabilityMonitorWrapper.UnexpectedFailure(TaggingUtilities.ReserveTag(23626572u), "SharePoint item was null");
					SPTracer.Instance.SendTraceTag(23626573u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ParseSearchItemsSingle:: SharePoint item was null");
					continue;
				}
				string url = ((val2[(object)"DefaultEncodingUrl"] != null) ? ((object)val2[(object)"DefaultEncodingUrl"]).ToString() : string.Empty);
				string siteUrl = ((val2[(object)"SitePath"] != null) ? ((object)val2[(object)"SitePath"]).ToString() : string.Empty);
				string text = ((val2[(object)"SiteId"] != null) ? ((object)val2[(object)"SiteId"]).ToString() : string.Empty);
				string text2 = ((val2[(object)"WebId"] != null) ? ((object)val2[(object)"WebId"]).ToString() : string.Empty);
				string listId = ((val2[(object)"ListId"] != null) ? ((object)val2[(object)"ListId"]).ToString() : string.Empty);
				string listItemId = ((val2[(object)"ListItemId"] != null) ? ((object)val2[(object)"ListItemId"]).ToString() : string.Empty);
				string modifiedBy = ((val2[(object)"ModifiedByDisplayName"] != null) ? ((object)val2[(object)"ModifiedByDisplayName"]).ToString() : string.Empty);
				DateTime lastModifiedDateTime = ((item2[(object)"FileModifiedTime"] != null) ? ((DateTime)item2[(object)"FileModifiedTime"]) : DateTime.MinValue);
				DateTime createdDateTime = ((item2[(object)"FileCreatedTime"] != null) ? ((DateTime)item2[(object)"FileCreatedTime"]) : DateTime.MinValue);
				string empty = string.Empty;
				string listItemUniqueId = FileServiceHelper.DecodeId(item, Guid.Parse(text), Guid.Parse(text2)).ToString();
				ListItem listItem = new ListItem(item, text, text2, listId, listItemUniqueId, listItemId, fileName, url, siteUrl, lastModifiedDateTime, createdDateTime, empty, modifiedBy);
				AnalyticsItem analyticsItem = new AnalyticsItem();
				if (item2[(object)"AllTimeAnalyticsStats"] != null)
				{
					ActivityStat activityStat = new ActivityStat();
					UpdateActivityStatFromAnalyticsStatsJson(item2[(object)"AllTimeAnalyticsStats"], ref activityStat);
					analyticsItem.AllTime = activityStat;
				}
				if (item2[(object)"LastSevenDaysAnalyticsStats"] != null)
				{
					ActivityStat activityStat2 = new ActivityStat();
					UpdateActivityStatFromAnalyticsStatsJson(item2[(object)"LastSevenDaysAnalyticsStats"], ref activityStat2);
					analyticsItem.LastSevenDays = activityStat2;
				}
				listItem.Analytics = analyticsItem;
				list.Add(listItem);
				iSPReliabilityMonitorWrapper.Success();
			}
			catch (Exception ex)
			{
				iSPReliabilityMonitorWrapper.UnexpectedFailure(ex);
				SPTracer.Instance.SendTraceTag(23626574u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SiteSearch::Exception Parsing a single item : {0}", ex.ToString());
			}
		}
		string skipToken = string.Empty;
		try
		{
			if (val["@odata.nextLink"] != null)
			{
				string text3 = ((object)val["@odata.nextLink"]).ToString();
				if (!string.IsNullOrEmpty(text3))
				{
					Uri uri = new Uri(text3);
					skipToken = ExtractQuerystringParameterFromUri(uri, "$skiptoken");
				}
			}
		}
		catch (Exception ex2)
		{
			SPTracer.Instance.SendTraceTag(23626575u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SiteSearch::Exception Parsing NextLink From Exo", ex2.ToString());
		}
		return new SiteAnalyticsItemEntitySet(list, skipToken);
	}

	internal static string ExtractMsTimezoneHeader(NameValueCollection headers)
	{
		string result = string.Empty;
		if (headers["Prefer"] != null)
		{
			string[] array = headers["Prefer"].ToString().Split(PreferHeaderDelimeter);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.StartsWith("ms.timezone="))
				{
					string[] array3 = text.Split(KeyValueHeaderDelimeter);
					if (array3.Length == 2)
					{
						result = array3[1];
						break;
					}
				}
			}
		}
		return result;
	}

	internal static Tuple<string, string> GetDriveIdAndItemIdFromGraphId(string graphId)
	{
		string[] array = graphId.Split('_');
		if (array.Length == 3)
		{
			CompositeDriveId compositeDriveId = DriveIdHelper.Decode(array[1]);
			string item = DriveIdHelper.Encode(compositeDriveId.SiteId, compositeDriveId.WebId, compositeDriveId.ListId);
			return new Tuple<string, string>(item, array[2]);
		}
		return null;
	}

	internal static string GetGraphId(string siteId, string webId, string listId, string fileId)
	{
		string text = siteId + "," + webId + (string.IsNullOrEmpty(listId) ? "" : ",") + listId;
		string arg = SPHttpUtility.Base64UrlEncode(text);
		return $"SPO_{arg}_{fileId}";
	}

	public static List<ActivityStat> GetAnalyticsByInterval(string startDateTime, string endDateTime, string interval, string siteId, string webId, string listId, string itemId, string ownerEmail, string tenantId, string fileName, bool isSiteApi, int templateId, Dictionary<string, object> properties, DateTime fileCreatedTime, Guid groupId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Expected O, but got Unknown
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		List<ActivityStat> list = null;
		SPOperationId val = ((!isSiteApi) ? ((SPOperationId)36) : ((SPOperationId)35));
		IncomingRequestQosEvent val2 = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)val), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)3), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		try
		{
			if (!IsTenantTypeSupported(HttpContext.Current.Request.Url.Host))
			{
				throw new InvalidRequestFileServiceException(MonitoringDataProvider.RetrieveActivityStatsGetData, exposeMessageToClient: true, isExpected: true, null, "TenantTypeNotSupported");
			}
			if (!IsFileTypeSupported(fileName, isSiteApi))
			{
				throw new InvalidRequestFileServiceException(MonitoringDataProvider.RetrieveActivityStatsGetData, exposeMessageToClient: true, isExpected: true, null, "FileTypeNotSupported");
			}
			DateTime utcNow = DateTime.UtcNow;
			string text = "$select=AnalyticsStats";
			if (!string.IsNullOrEmpty(interval))
			{
				text += $"&interval={interval}";
			}
			if (!string.IsNullOrEmpty(startDateTime))
			{
				text += $"&startDateTime={startDateTime}";
			}
			if (!string.IsNullOrEmpty(endDateTime))
			{
				text += $"&endDateTime={endDateTime}";
			}
			string outlookTimeZone = ExtractMsTimezoneHeader(HttpContext.Current.Request.Headers);
			string graphId = GetGraphId(siteId, webId, listId, itemId);
			UpdateProperties(ref properties, "GraphId", graphId);
			string xAnchorMailbox = string.Empty;
			string arg = string.Format(AnalyticsItem.ArbitrationMailboxIdTemplate, siteId, tenantId);
			string text2;
			if (isSiteApi)
			{
				text2 = (FeatureHelper.Instance.IsKilled(FileServiceConstants.ExchangePathToGroupSites, "8/1/2017", "Group site path.") ? string.Format(AnalyticsItem.ExchangeActivityStatsRequestTemplate, arg, graphId) : ((!IsGroup(templateId, groupId)) ? string.Format(AnalyticsItem.ExchangeActivityStatsRequestTemplate, arg, graphId) : string.Format(AnalyticsItem.ExchangeActivityStatsRequestTemplateForGroup, arg, graphId)));
			}
			else if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseSiteIdTenantIdForMailboxPath, "1/29/2018", "Use SiteId and TenantId for mailbox path."))
			{
				text2 = ((!IsGroup(templateId, groupId)) ? string.Format(AnalyticsItem.ExchangeActivityStatsRequestTemplate, arg, graphId) : string.Format(AnalyticsItem.ExchangeActivityStatsRequestTemplateForGroup, arg, graphId));
			}
			else
			{
				text2 = string.Format(AnalyticsItem.ExchangeActivityStatsRequestTemplate, ownerEmail, graphId);
				xAnchorMailbox = ownerEmail;
			}
			string text3 = string.Empty;
			bool flag = false;
			try
			{
				text3 = ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.AnalyticsPermissionScope, "7/6/2017", "Analytics permission scope.")) ? SendHttpRequestToExo(text2, text, IsGroup(templateId, groupId) ? "Group.Read.Shared Files.Read.All Group.ReadWrite.All" : "Files.Read.All", outlookTimeZone, xAnchorMailbox, NullableEnum.op_Implicit((Enum)(object)val), properties, skipFileSecurityTrimming: true) : SendHttpRequestToExo(text2, text, isSiteApi ? "Sites.Read.All" : "Files.Read.All", outlookTimeZone, xAnchorMailbox, NullableEnum.op_Implicit((Enum)(object)val), properties, skipFileSecurityTrimming: true));
			}
			catch (WebException ex)
			{
				bool flag2 = false;
				bool flag3 = false;
				TimeSpan timeSpan = DateTime.UtcNow - fileCreatedTime;
				if (ex.Status == WebExceptionStatus.ProtocolError)
				{
					HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
					if (httpWebResponse != null)
					{
						if (httpWebResponse.StatusCode == HttpStatusCode.NotFound)
						{
							using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
							{
								string text4 = streamReader.ReadToEnd();
								UpdateProperties(ref properties, "ErrorResponseString", text4);
								if (text4.Contains("RESTAPINotEnabledForBusiness"))
								{
									text2 = string.Format(AnalyticsItem.ExchangeActivityStatsRequestTemplate, arg, graphId);
									flag2 = true;
								}
								else if (text4.Contains("RESTAPINotEnabledForGroup"))
								{
									text2 = string.Format(AnalyticsItem.ExchangeActivityStatsRequestTemplateForGroup, arg, graphId);
									flag2 = true;
								}
								if (flag2)
								{
									try
									{
										text3 = SendHttpRequestToExo(text2, text, "Group.Read.Shared Files.Read.All Group.ReadWrite.All", outlookTimeZone, xAnchorMailbox, NullableEnum.op_Implicit((Enum)(object)val), properties, skipFileSecurityTrimming: true);
										flag3 = true;
									}
									catch (Exception ex2)
									{
										UpdateProperties(ref properties, "RetryException", ex2.ToString());
										if (timeSpan.TotalSeconds <= 3600.0)
										{
											flag = true;
										}
										if (!flag)
										{
											UpdateProperties(ref properties, "ResultsPending", flag.ToString());
											throw;
										}
									}
								}
							}
							if (!flag3 && timeSpan.TotalSeconds <= 3600.0)
							{
								flag = true;
							}
						}
						else if (httpWebResponse.StatusCode == HttpStatusCode.Unauthorized)
						{
							if (FileServiceHelper.IsGuestUser())
							{
								UpdateProperties(ref properties, "401_GuestUser", bool.TrueString);
								throw new AccessDeniedFileServiceException(MonitoringDataProvider.RetrieveActivityStatsGetData, exposeMessageToClient: true, isExpected: true, null, "UserTypeNotSupported");
							}
							UpdateProperties(ref properties, "401_GuestUser", bool.FalseString);
						}
						else if (httpWebResponse.StatusCode == HttpStatusCode.InternalServerError)
						{
							if (FileServiceHelper.IsGuestUser())
							{
								UpdateProperties(ref properties, "500_GuestUser", bool.TrueString);
								throw new AccessDeniedFileServiceException(MonitoringDataProvider.RetrieveActivityStatsGetData, exposeMessageToClient: true, isExpected: true, null, "UserTypeNotSupported");
							}
							UpdateProperties(ref properties, "500_GuestUser", bool.FalseString);
						}
					}
					httpWebResponse.Dispose();
				}
				UpdateProperties(ref properties, "ResultsPending", flag.ToString());
				if (!flag3 && !flag)
				{
					throw;
				}
			}
			list = new List<ActivityStat>();
			if (flag)
			{
				ActivityStat activityStat = new ActivityStat();
				activityStat.IncompleteData = new IncompleteData
				{
					ResultsPending = true
				};
				ActivityStat item = activityStat;
				list.Add(item);
				SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetAnalyticsByInterval : File was just created, analytics data is pending.");
			}
			else if (!string.IsNullOrEmpty(text3))
			{
				JObject val3 = (JObject)JsonConvert.DeserializeObject(text3);
				if (val3["AnalyticsStats"] != null)
				{
					foreach (JToken item2 in (IEnumerable<JToken>)val3["AnalyticsStats"])
					{
						ActivityStat activityStat2 = new ActivityStat();
						UpdateActivityStatFromAnalyticsStatsJson(item2, ref activityStat2);
						list.Add(activityStat2);
					}
				}
				else
				{
					SPTracer.Instance.SendTraceTag(23626579u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetAnalyticsByInterval : AnalyticsStats return from EXO contained no data");
				}
			}
			double totalMilliseconds = DateTime.UtcNow.Subtract(utcNow).TotalMilliseconds;
			SPTracer.Instance.SendTraceTag(23626580u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, $"GetAnalyticsByInterval : GetAnalyticsByInterval finished in {totalMilliseconds.ToString()} milliseconds, exchangePath: {text2}, queryString: {text}, responseString: {text3}");
			((QosEventBase)val2).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return list;
		}
		catch (Exception ex3)
		{
			Exception ex4 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetAnalyticsByIntervalGetData, ex3);
			if (ex4 != null)
			{
				UpdateProperties(ref properties, "Exception", ex4.ToString());
				if (ex4 is NotAllowedFileServiceException)
				{
					((QosEventBase)val2).SetResult((QosErrorType)1, ex4.GetType().ToString(), 0, (string)null);
				}
				else
				{
					((QosEventBase)val2).SetResult((QosErrorType)2, ex3.GetType().ToString(), 0, (string)null);
				}
				throw ex4;
			}
			if (ex3 is InvalidRequestFileServiceException && string.Equals("FileTypeNotSupported", ex3.Message))
			{
				((QosEventBase)val2).SetResult((QosErrorType)1, ex3.GetType().ToString(), 0, (string)null);
			}
			else if (ex3 is InvalidRequestFileServiceException && string.Equals("TenantTypeNotSupported", ex3.Message))
			{
				((QosEventBase)val2).SetResult((QosErrorType)1, ex3.GetType().ToString(), 0, (string)null);
			}
			else if (ex3 is AccessDeniedFileServiceException && string.Equals("UserTypeNotSupported", ex3.Message))
			{
				((QosEventBase)val2).SetResult((QosErrorType)1, ex3.GetType().ToString(), 0, (string)null);
			}
			else
			{
				UpdateProperties(ref properties, "Exception", ex3.ToString());
				((QosEventBase)val2).SetResult((QosErrorType)2, ex3.GetType().ToString(), 0, (string)null);
			}
			throw;
		}
		finally
		{
			LogQosEvent((IQosEvent)(object)val2, properties, logToUls: true);
		}
	}

	public static string SendHttpRequestToExo(string path, string queryString, string scopes, string outlookTimeZone, string xAnchorMailbox, NullableEnum parentOperation, Dictionary<string, object> properties, bool skipFileSecurityTrimming = false)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		ICredentials credentials = null;
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileAnalyticsSkipFileSecurityTrimming) && skipFileSecurityTrimming)
		{
			scopes = ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.NewScopeForBypassSecurityTrimming, "2/2/2018", "NewScopeForBypassSecurityTrimming")) ? (scopes + " Privilege.SkipFileSecurityTrimming Privilege.SkipClientAccessRules") : (scopes + " Privilege.SkipFileSecurityTrimming"));
		}
		credentials = GetExchangeCredentials(scopes);
		string text = string.Empty;
		int num = 0;
		HttpWebRequest httpWebRequest = null;
		Stopwatch stopwatch = new Stopwatch();
		OutgoingRequestQosEvent val = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)47), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)3), NullableEnum.op_Implicit((Enum)null), parentOperation, NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		OutgoingRequestQosEvent val2 = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)29), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)3), NullableEnum.op_Implicit((Enum)null), parentOperation, NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		UpdateProperties(ref properties, "Path", path);
		UpdateProperties(ref properties, "Query", queryString);
		UpdateProperties(ref properties, "Scopes", scopes);
		UpdateProperties(ref properties, "timezone", outlookTimeZone);
		UpdateProperties(ref properties, "XAnchorMailbox", xAnchorMailbox);
		try
		{
			if (credentials == null)
			{
				((QosEventBase)val).SetResult((QosErrorType)2, "NullCredentials", 0, (string)null);
				SPTracer.Instance.SendTraceTag(22835914u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Credentials were null.");
				return string.Empty;
			}
			string text2 = GenerateScenarioTag(parentOperation);
			UpdateProperties(ref properties, "scenarioTag", text2);
			httpWebRequest = GenerateHttpWebRequest(path, queryString, scopes, outlookTimeZone, UserAgent, xAnchorMailbox, credentials, text2, skipFileSecurityTrimming);
			stopwatch.Start();
			text = GetHttpWebResponse(httpWebRequest, properties);
			stopwatch.Stop();
			if (string.IsNullOrEmpty(text))
			{
				SPTracer.Instance.SendTraceTag(22620288u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Response String was empty");
				((QosEventBase)val).SetResult((QosErrorType)2, "ResponseStringEmpty", 0, (string)null);
			}
			else
			{
				((QosEventBase)val).SetResult((QosErrorType)0, HttpStatusCode.OK.ToString(), 0, (string)null);
			}
		}
		catch (WebException ex)
		{
			stopwatch.Stop();
			string text3 = string.Empty;
			if (ex.Response != null && ex.Response.Headers.AllKeys.Contains("request-id"))
			{
				text3 = ex.Response.Headers["request-id"];
				UpdateProperties(ref properties, "request-id", text3);
			}
			SPTracer.Instance.SendTraceTag(22620290u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::WebException : {0} : request-id {1}", ex.ToString(), text3);
			if (ex.Status == WebExceptionStatus.ProtocolError)
			{
				if (ex.Response is HttpWebResponse httpWebResponse)
				{
					((QosEventBase)val).SetResult((QosErrorType)2, httpWebResponse.StatusCode.ToString(), 0, (string)null);
				}
				else
				{
					((QosEventBase)val).SetResult((QosErrorType)2, "ProtocolError", 0, (string)null);
				}
			}
			else if (ex.Status == WebExceptionStatus.Timeout)
			{
				((QosEventBase)val).SetResult((QosErrorType)2, "Timeout", 0, (string)null);
			}
			else
			{
				((QosEventBase)val).SetResult((QosErrorType)2, "WebException", 0, (string)null);
				SPTracer.Instance.SendTraceTag(24462598u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::WebException : {0}, exo request id : {1}", ex.ToString(), text3);
			}
			throw;
		}
		catch (Exception ex2)
		{
			stopwatch.Stop();
			UpdateProperties(ref properties, "Exception", ex2.ToString());
			((QosEventBase)val).SetResult((QosErrorType)2, "GeneralException", 0, (string)null);
			SPTracer.Instance.SendTraceTag(22620291u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Exception getting HttpWebResponse : {0}", ex2.ToString());
			throw;
		}
		finally
		{
			int num2 = (int)stopwatch.ElapsedMilliseconds;
			num = 0;
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.ExtractAuthHeaderFromRequestKillSwitch, "9/26/2017", "Extract Latency headers for Auth from Request"))
			{
				if (httpWebRequest != null)
				{
					if (httpWebRequest.Headers.AllKeys.Contains("Auth-Token-Time") && httpWebRequest.Headers["Auth-Token-Time"] != null)
					{
						if (int.TryParse(httpWebRequest.Headers["Auth-Token-Time"], out num))
						{
							((QosEventBase)val2).SetResult((QosErrorType)0, "Success", 0, (string)null);
						}
						else
						{
							((QosEventBase)val2).SetResult((QosErrorType)2, "FailedLatencyRetrieve", 0, (string)null);
						}
					}
					else
					{
						((QosEventBase)val2).SetResult((QosErrorType)2, "MissingHeader", 0, (string)null);
					}
				}
				else
				{
					((QosEventBase)val2).SetResult((QosErrorType)2, "NullHttpRequest", 0, (string)null);
				}
			}
			else
			{
				((QosEventBase)val2).SetResult((QosErrorType)1, "KillSwitchActivated", 0, (string)null);
			}
			((QosEventBase)val2).LatencyMs = num;
			((QosEventBase)val).LatencyMs = num2 - num;
			LogQosEvent((IQosEvent)(object)val, properties);
			LogQosEvent((IQosEvent)(object)val2, properties);
		}
		return text;
	}

	internal static string GenerateScenarioTag(NullableEnum parentOperation)
	{
		string text = string.Empty;
		try
		{
			if (((NullableEnum)(ref parentOperation)).HasValue)
			{
				text = ((NullableEnum)(ref parentOperation)).Value.ToString().Replace("Analytics_VroomAPIs_", "");
				if (text.Length > 30)
				{
					SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(25564762u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GenerateScenarioTag::ScenarioTag {0} length is greater than 30. returning first 30 characters", text);
					text = text.Substring(0, 30);
				}
			}
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(25564763u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GenerateScenarioTag::Failed Extracting Scenario Tag : {0}", ex.Message);
		}
		SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(25564764u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GenerateScenarioTag::ScenarioTag will be set to {0}", text);
		return text;
	}

	public static HttpWebRequest GenerateHttpWebRequest(string path, string queryString, string scopes, string outlookTimeZone, string userAgent, string xAnchorMailbox, ICredentials credentials, string scenarioTag, bool skipFileSecurityTrimming = false)
	{
		string host = ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.DefaultExchangeEndPoint, "7/28/2017", "Set default exchange endpoint to substrate.office.com")) ? "substrate.office.com" : (((SPPersistedObject)SPContext.Current.Site.WebApplication).Properties["ExchangeAutodiscoverDomain"] as string));
		queryString = UpdateQueryStringWithPrivacySettings(queryString);
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = Uri.UriSchemeHttps;
		uriBuilder.Host = host;
		uriBuilder.Path = path;
		uriBuilder.Query = queryString;
		UriBuilder uriBuilder2 = uriBuilder;
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uriBuilder2.Uri);
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AnalyticsHelperXAnchorMailbox, "8/21/2017", "AnalyticsHelper Adding XAnchormailbox to header") && !string.IsNullOrEmpty(xAnchorMailbox))
		{
			httpWebRequest.Headers.Add("X-AnchorMailbox", xAnchorMailbox);
		}
		httpWebRequest.Credentials = credentials;
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.PreAuthenticate = true;
		httpWebRequest.Method = "GET";
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.UserAgent = userAgent;
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		httpWebRequest.AllowAutoRedirect = false;
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AnalyticsHelperSetHttpWebRequestProxyToNull, "5/16/2017", "AnalyticsHelper GenearteHTtpWebRequest can set Proxy to Null for Performance Reasons"))
		{
			httpWebRequest.Proxy = null;
		}
		string text = "exchange.behavior=\"FilesRead,ExtensionsAsCvt,FileAnalytics,EhamJitProvisioning\"";
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalyticsBehavior))
		{
			text = "exchange.behavior=\"FilesRead,ExtensionsAsCvt,EhamJitProvisioning\"";
		}
		if (!string.IsNullOrEmpty(outlookTimeZone))
		{
			text = text + ",outlook.timezone=" + outlookTimeZone;
		}
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileAnalyticsSkipFileSecurityTrimming) && skipFileSecurityTrimming)
		{
			text += ",substrate.skip-file-security-trimming";
		}
		if (!string.IsNullOrEmpty(scenarioTag))
		{
			httpWebRequest.Headers.Add("scenarioTag", scenarioTag);
		}
		httpWebRequest.Headers.Add("Prefer", text);
		httpWebRequest.Headers["client-request-id"] = ULS.CorrelationGetVisibleID().ToString();
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomServerCertificateValidationCallback))
		{
			httpWebRequest.ServerCertificateValidationCallback = delegate
			{
				SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ServerCertificateValidationCallback bypass");
				return true;
			};
		}
		SPTracer.Instance.SendTraceTag(22620292u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exchange REST Uri : {0}", uriBuilder2.Uri);
		return httpWebRequest;
	}

	public static void LogServicePointInfo(HttpWebRequest request)
	{
		SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(25207041u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, $"Uri={request.ServicePoint.Address.OriginalString} ConnectionLimit={request.ServicePoint.ConnectionLimit} CurrentConnections={request.ServicePoint.CurrentConnections} Expect100Continue={request.ServicePoint.Expect100Continue}, IdleSince={request.ServicePoint.IdleSince} MaxIdleTime={request.ServicePoint.MaxIdleTime} ConnectionLeaseTimeout={request.ServicePoint.ConnectionLeaseTimeout} UseNagleAlgorithm={request.ServicePoint.UseNagleAlgorithm}, ServicePointManager.DefaultConnectionLimit={ServicePointManager.DefaultConnectionLimit}, ServicePointManager.DnsRefreshTimeout={ServicePointManager.DnsRefreshTimeout}, ServicePointManager.EnableDnsRoundRobin={ServicePointManager.EnableDnsRoundRobin}, ServicePointManager.Expect100Continue={ServicePointManager.Expect100Continue}, ServicePointManager.MaxServicePointIdleTime={ServicePointManager.MaxServicePointIdleTime}, ServicePointManager.MaxServicePoints={ServicePointManager.MaxServicePoints}, ServicePointManager.UseNagleAlgorithm={ServicePointManager.UseNagleAlgorithm}");
	}

	public static string GetHttpWebResponse(HttpWebRequest request, Dictionary<string, object> properties)
	{
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalyticsConnectionGroupName))
		{
			request.ConnectionGroupName = UserAgent;
		}
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalyticsMaxIdleTime))
		{
			request.ServicePoint.MaxIdleTime = 900000;
		}
		else
		{
			request.ServicePoint.MaxIdleTime = 50000;
		}
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalyticsConnectionLeaseTimeout))
		{
			request.ServicePoint.ConnectionLeaseTimeout = 60000;
		}
		request.ServicePoint.Expect100Continue = false;
		request.ServicePoint.UseNagleAlgorithm = false;
		request.ServicePoint.SetTcpKeepAlive(enabled: true, 1000, 2000);
		int workerThreads = 0;
		int completionPortThreads = 0;
		ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
		if (completionPortThreads > 200 && workerThreads > 200)
		{
			request.ServicePoint.ConnectionLimit = 100;
		}
		LogServicePointInfo(request);
		using (HttpWebResponse httpWebResponse = request.GetResponse() as HttpWebResponse)
		{
			SPTracer.Instance.SendTraceTag(23127106u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetHttpWebResponse : Get Response Completed");
			LogServicePointInfo(request);
			if (httpWebResponse != null)
			{
				using Stream stream = httpWebResponse.GetResponseStream();
				string text = httpWebResponse.Headers["request-id"].ToString();
				UpdateProperties(ref properties, "request-id", text);
				string text2 = httpWebResponse.Headers["Preference-Applied"].ToString();
				UpdateProperties(ref properties, "Preference-Applied", text2);
				SPTracer.Instance.SendTraceTag(23127107u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, $"GetHttpWebResponse : Get Response Stream Completed, exo request id: {text}, Preference-Applied: {text2}");
				if (stream != null)
				{
					using (StreamReader streamReader = new StreamReader(stream))
					{
						return streamReader.ReadToEnd();
					}
				}
			}
		}
		return string.Empty;
	}

	public static ICredentials GetExchangeCredentials(string scope)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ICredentials result = null;
		SPReliabilityMonitor val = new SPReliabilityMonitor("VroomFileAnalytics.SendHttpRequestToExo.GetExchangeCredentials", TaggingUtilities.ReserveTag(22620253u), TaggingUtilities.ReserveTag(22620254u), TaggingUtilities.ReserveTag(22620255u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPServiceContext current = SPServiceContext.Current;
			string text = default(string);
			if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(current, ref text))
			{
				text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(current);
			}
			SPIdentityContext current2 = SPIdentityContext.Current;
			result = (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential(current2, scope, text);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
			SPTracer.Instance.SendTraceTag(22620293u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Error in GetExchangeCredentials : failed to retrieve credentials :{0}", ex.Message);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	internal static string ExtractAndBuildActivityStatsQueryString(HttpRequest request, string exofacet)
	{
		if (string.IsNullOrEmpty(exofacet))
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'exofacet' was not provided.");
		}
		string text = $"$select=ActivityStats,{exofacet}";
		string text2 = request.QueryString["$expand"];
		if (text2 != null && text2.StartsWith("Activities", StringComparison.InvariantCultureIgnoreCase))
		{
			text += "&$expand=ActivityStats";
			string text3 = string.Empty;
			int num = text2.Length - "Activities".Length;
			if (num > 0)
			{
				text3 = text2.Substring("Activities".Length, num);
			}
			text += text3;
		}
		return text;
	}

	internal static string ExtractQuerystringParameterFromUri(Uri uri, string parameterName)
	{
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
		string result = string.Empty;
		if (nameValueCollection[parameterName] != null)
		{
			result = nameValueCollection[parameterName];
		}
		return result;
	}

	internal static string TranslatePopularItemsQueryStringToExo(HttpRequest request, DateTime sinceDateTime)
	{
		string arg = sinceDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
		string text = $"$select=FileName,Id,FileSize,SharePointItem,Visualization,FileCreatedTime,FileModifiedTime,AllTimeAnalyticsStats,LastSevenDaysAnalyticsStats&$orderBy=LastSevenDaysAnalyticsStats/ViewerCount desc&$filter=LastSevenDaysAnalyticsStats/LastActivityDateTime gt {arg} and (SharePointItem/ContentClass eq 'STS_ListItem_DocumentLibrary' or SharePointItem/ContentClass eq 'STS_ListItem_MySiteDocumentLibrary')";
		string text2 = request.QueryString["$skipToken"];
		if (!string.IsNullOrEmpty(text2))
		{
			text = text + "&$skipToken=" + text2;
		}
		string text3 = request.QueryString["$top"];
		if (!string.IsNullOrEmpty(text3))
		{
			text = text + "&$top=" + text3;
		}
		return text;
	}

	internal static string TranslateSearchItemsQueryStringToExo(HttpRequest request, DateTime sinceDateTime)
	{
		string text = sinceDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
		string text2 = request.QueryString["$filter"];
		string text3 = request.QueryString["$select"];
		string text4 = request.QueryString["$orderBy"];
		string text5 = request.QueryString["$top"];
		string text6 = request.QueryString["$skipToken"];
		string text7 = string.Empty;
		if (!string.IsNullOrEmpty(text3))
		{
			if (text3.Contains("analytics/lastSevenDays"))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					text2 += " and ";
				}
				text2 = text2 + "LastSevenDaysAnalyticsStats/LastActivityDateTime gt " + text;
				text7 = "$select=FileName,FileExtension,Id,SharePointItem,FileCreatedTime,FileModifiedTime,LastSevenDaysAnalyticsStats";
			}
			else if (text3.Contains("analytics/allTime"))
			{
				text7 = "$select=FileName,FileExtension,Id,SharePointItem,FileCreatedTime,FileModifiedTime,AllTimeAnalyticsStats";
			}
			if (!string.IsNullOrEmpty(text4))
			{
				text4 = text4.Replace("analytics/lastSevenDays", "LastSevenDaysAnalyticsStats").Replace("analytics/allTime", "AllTimeAnalyticsStats");
				text7 = text7 + "&$orderBy=" + text4;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				int num = text2.Count((char f) => f.Equals("listItemUniqueId"));
				if (num > 20)
				{
					throw new InvalidRequestFileServiceException(MonitoringDataProvider.SiteSearchGetData, exposeMessageToClient: false, isExpected: false, null, "Number of listUnqiueItemId exceeded limit " + 20);
				}
				text2 = text2.Replace("analytics/lastSevenDays", "LastSevenDaysAnalyticsStats").Replace("analytics/allTime", "AllTimeAnalyticsStats");
				text2 = text2.Replace("sharepointIds/", "SharePointItem/").Replace("listItemUniqueId", "UniqueId").Replace("'", "");
				text7 = text7 + "&$filter=" + text2;
			}
			if (!string.IsNullOrEmpty(text6))
			{
				text7 = text7 + "&$skipToken=" + text6;
			}
			if (!string.IsNullOrEmpty(text5))
			{
				text7 = text7 + "&$top=" + text5;
			}
			return text7;
		}
		return text7;
	}

	internal static bool IsGroup(int templateId, Guid groupId)
	{
		bool flag = false;
		if (FeatureHelper.Instance.IsKilled(FileServiceConstants.UseGroupIdForGroupDetection, "1/2/2018", "Use groupId for group detection."))
		{
			return 64 == templateId;
		}
		return groupId != Guid.Empty && 64 == templateId;
	}

	internal static bool GetDisplayNamesOfFileViewers()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		if (FeatureHelper.Instance.IsKilled(FileServiceConstants.AnalyticsUpdateQueryStringFromPrivacySettings, "6/26/2017", "AnalyticsUpdateQueryStringFromPrivacySettings Tenant Level Privacy Settings"))
		{
			SPTracer.Instance.SendTraceTag(23633922u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GetDisplayNamesOfFileViewers: AnalyticsUpdateQueryStringFromPrivacySettings kill switch was enabled");
			return true;
		}
		bool result = false;
		using (ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor("VroomFileAnalytics.GetDisplayNamesOfFileViewers", TaggingUtilities.ReserveTag(23633923u), TaggingUtilities.ReserveTag(23633924u), TaggingUtilities.ReserveTag(23633925u)))
		{
			try
			{
				SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
				SPAnalyticsPrivacySettingsHelper val = new SPAnalyticsPrivacySettingsHelper(siteSubscription);
				result = val.DisplayNamesOfFileViewers;
				iSPReliabilityMonitorWrapper.Success();
				SPTracer.Instance.SendTraceTag(23633926u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GetDisplayNamesOfFileViewers::Privacy Setting was set to: {0}", result.ToString());
			}
			catch (Exception ex)
			{
				iSPReliabilityMonitorWrapper.UnexpectedFailure(ex);
			}
		}
		return result;
	}

	internal static string UpdateQueryStringWithPrivacySettings(string queryString)
	{
		if (FeatureHelper.Instance.IsKilled(FileServiceConstants.AnalyticsUpdateQueryStringFromPrivacySettings, "6/26/2017", "AnalyticsUpdateQueryStringFromPrivacySettings Tenant Level Privacy Settings"))
		{
			SPTracer.Instance.SendTraceTag(23633927u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "UpdateQueryStringWithPrivacySettings: AnalyticsUpdateQueryStringFromPrivacySettings kill switch was enabled");
			return queryString;
		}
		try
		{
			queryString = ((!string.IsNullOrEmpty(queryString)) ? (queryString + "&") : "?");
			queryString = queryString + "DisplayNamesOfFileViewers=" + GetDisplayNamesOfFileViewers();
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(23633928u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Error UpdateQueryStringWithPrivacySettings: Failed updating Privacy Setting: {0}", ex.Message);
		}
		return queryString;
	}

	internal static string GetDriveOwnerEmailWithElevatedFallback(Drive drive)
	{
		string text = string.Empty;
		using (ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor("GetDriveOwnerEmailWithElevatedFallback", TaggingUtilities.ReserveTag(23633929u), TaggingUtilities.ReserveTag(23633930u), TaggingUtilities.ReserveTag(23633931u)))
		{
			try
			{
				if (drive.Owner != null && drive.Owner.User != null)
				{
					text = drive.Owner.User.Email;
				}
				if (string.IsNullOrEmpty(text))
				{
					SPTracer.Instance.SendTraceTag(23633932u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GetDriveOwnerEmailWithElevatedFallback: Email was empty, will try with elevated permissions");
					SPUser driveOwner = FileServiceHelper.GetDriveOwner(drive.Site);
					text = driveOwner.EmailWithFallback;
				}
				if (string.IsNullOrEmpty(text))
				{
					iSPReliabilityMonitorWrapper.UnexpectedFailure(TaggingUtilities.ReserveTag(23633933u), "Failed to retrieve owner email");
				}
				else
				{
					iSPReliabilityMonitorWrapper.Success();
				}
			}
			catch (Exception ex)
			{
				iSPReliabilityMonitorWrapper.UnexpectedFailure(ex);
				SPTracer.Instance.SendTraceTag(23633934u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GetDriveOwnerEmailWithElevatedFallback: Exception getting Drive owner email", ex.ToString());
			}
		}
		return text;
	}

	internal static bool IsTenantTypeSupported(string tenant)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(tenant))
		{
			return true;
		}
		return !tenant.ToLower().Contains("a830edad9050849");
	}

	internal static bool IsFileTypeSupported(string fileName, bool isSiteApi)
	{
		bool result = false;
		if (string.IsNullOrEmpty(fileName))
		{
			result = true;
		}
		else
		{
			string[] array = fileName.Split('.');
			if (array.Length > 1)
			{
				string value = array[array.Length - 1].ToLowerInvariant();
				if (isSiteApi)
				{
					if (SiteApiFileTypeWhiteList.Contains(value))
					{
						result = true;
					}
				}
				else if (FileApiFileTypeWhiteList.Contains(value))
				{
					result = true;
				}
			}
		}
		return result;
	}

	internal static string ConvertPropertiesToString(Dictionary<string, object> properties)
	{
		string result = string.Empty;
		try
		{
			if (properties == null || properties.Count == 0)
			{
				return string.Empty;
			}
			result = string.Join(";", properties.Select((KeyValuePair<string, object> x) => x.Key + "," + ((x.Value != null) ? x.Value.ToString() : string.Empty)));
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(24462599u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Analytics: Failed to convert properties to string : {0}", ex.Message);
		}
		return result;
	}

	internal static void UpdateProperties(ref Dictionary<string, object> properties, string key, string value)
	{
		try
		{
			if (!string.IsNullOrEmpty(key))
			{
				if (properties == null)
				{
					properties = new Dictionary<string, object>();
				}
				if (!properties.ContainsKey(key))
				{
					properties.Add(key, value);
				}
				else
				{
					properties[key] = value;
				}
			}
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(24462600u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Analytics: Failed Updating Property for QoS: Key : {0} Value : {1) : Error : {2}", key, value, ex.Message);
		}
	}

	internal static void InitializeProperties(ref Dictionary<string, object> properties, Drive drive)
	{
		if (drive == null)
		{
			return;
		}
		try
		{
			UpdateProperties(ref properties, "Drive_Id", drive.Id);
			UpdateProperties(ref properties, "SiteId", drive.Site.ID.ToString());
			UpdateProperties(ref properties, "WebId", drive.Web.ID.ToString());
			UpdateProperties(ref properties, "ListId", drive.List.ID.ToString());
			UpdateProperties(ref properties, "Drive_CreatedDateTime", drive.CreatedDateTime.ToString());
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(24462601u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Analytics: Failed getting Drive Properties for QoS: {0}", ex.Message);
		}
	}

	internal static void InitializeProperties(ref Dictionary<string, object> properties, FileSystemItem fileSystemItem)
	{
		if (fileSystemItem == null)
		{
			return;
		}
		try
		{
			InitializeProperties(ref properties, fileSystemItem.Drive);
			UpdateProperties(ref properties, "FileItem_Name", fileSystemItem.Name);
			UpdateProperties(ref properties, "FileItem_Id", fileSystemItem.Id);
			UpdateProperties(ref properties, "FileItem_WebUrl", fileSystemItem.WebUrl);
			UpdateProperties(ref properties, "FileItem_IsFolder", fileSystemItem.IsFolder.ToString());
			UpdateProperties(ref properties, "FileItem_CreatedDateTime", fileSystemItem.CreatedDateTime.GetValueOrDefault().ToString("u"));
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(24462602u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Analytics: Failed getting FileSystemItem Properties for QoS: {0}", ex.Message);
		}
	}

	internal static void InitializeProperties(ref Dictionary<string, object> properties, ListItem listItem)
	{
		if (listItem == null)
		{
			return;
		}
		try
		{
			InitializeProperties(ref properties, listItem.DriveItem.Drive);
			UpdateProperties(ref properties, "ListItem_Name", listItem.Name);
			UpdateProperties(ref properties, "ListItem_Id", listItem.Id);
			UpdateProperties(ref properties, "ListItem_CreatedDateTime", listItem.CreatedDateTime.ToString());
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(24462603u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Analytics: Failed getting ListItem Properties for QoS: {0}", ex.Message);
		}
	}

	internal static void InitializeProperties(Dictionary<string, object> properties, Site site)
	{
		if (site == null)
		{
			return;
		}
		try
		{
			InitializeProperties(ref properties, site.Drive);
			UpdateProperties(ref properties, "Site_Name", site.Name);
			UpdateProperties(ref properties, "Site_Id", site.Id);
			UpdateProperties(ref properties, "Site_CreatedDateTime", site.CreatedDateTime.ToString());
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(24462604u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Analytics: Failed getting Site Properties for QoS: {0}", ex.Message);
		}
	}

	internal static void LogQosEvent(IQosEvent monitor, Dictionary<string, object> properties, bool logToUls = false)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (monitor == null)
		{
			SPTracer.Instance.SendTraceTag(24462605u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "LogQosEvent: Monitor object was null");
			return;
		}
		string text = string.Empty;
		UpdateProperties(ref properties, "MonitorLatency", ((IQosEvent)monitor).LatencyMs.ToString());
		try
		{
			text = ConvertPropertiesToString(properties);
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(24462606u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "LogQosEvent: Failed getting QoS Monitor metadata : {0}", ex.Message);
		}
		((IQosEvent)monitor).ErrorInfo = text;
		SPTracer.Instance.LogEvent(monitor, (SPLogLevel)4, "LogQosEvent", "d:\\dbs\\el\\zlt\\dev\\spdx\\fsv2\\core\\Helpers\\AnalyticsHelper.cs", 1947);
		if (!logToUls)
		{
			return;
		}
		string text2 = string.Empty;
		try
		{
			if (monitor is IncomingRequestQosEvent)
			{
				text2 = ((object)((IncomingRequestQosEvent)monitor).OperationName/*cast due to .constrained prefix*/).ToString();
			}
			else if (monitor is OutgoingRequestQosEvent)
			{
				text2 = ((object)((OutgoingRequestQosEvent)monitor).TargetOperationName/*cast due to .constrained prefix*/).ToString();
			}
		}
		catch (Exception ex2)
		{
			SPTracer.Instance.SendTraceTag(24462607u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "LogQosEvent: Failed getting monitor name from QosMonitor : {0}", ex2.Message);
		}
		SPTracer.Instance.SendTraceTag(24462608u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Monitor,{0};{1}", text2, text);
	}
}
