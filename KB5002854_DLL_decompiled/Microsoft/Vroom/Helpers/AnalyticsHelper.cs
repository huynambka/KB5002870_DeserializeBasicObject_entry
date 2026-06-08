using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Caching;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.OData.Query;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Exchange.OfficeGraph.SpoolsScaleOutMapper;
using Microsoft.Exchange.OfficeGraph.SpoolsScaleOutMapper.Cache;
using Microsoft.Exchange.OfficeGraph.SpoolsScaleOutMapper.MailboxMapper;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Cache;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Query;
using Microsoft.Vroom.Wrappers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Vroom.Helpers;

internal static class AnalyticsHelper
{
	internal const string ClientRequestIdHeader = "client-request-id";

	private const string ActivitiesExpand = "Activities";

	internal const string ExoSitePath = "/api/beta/Users('{0}')/files";

	internal const string ExoGroupSitePath = "/api/beta/Groups('{0}')/files";

	internal const int SpoolsSlaInSeconds = 3600;

	internal const string ExoSitePathBatch = "/api/beta/Users('{0}')/$batch";

	internal const string ExoGroupSitePathBatch = "/api/beta/Groups('{0}')/$batch";

	internal const int CompositeIdLength = 34;

	internal const int CompositeIdPrefixLength = 2;

	internal const string AnalyticsMailboxMapper = "AnalyticsMailboxMapper";

	internal const string LastSevenDaysAnalyticsStats = "LastSevenDaysAnalyticsStats";

	internal const string AllTimeAnalyticsStats = "AllTimeAnalyticsStats";

	internal const string Exo_FilesReadAll_Permissions = "Files.Read.All";

	internal const string Exo_GroupReadSharedAndFilesReadAll_Permissions = "Group.Read.Shared Files.Read.All Group.ReadWrite.All";

	internal const string Exo_SitesReadAll_Permissions = "Sites.Read.All";

	internal const string BatchDelimiter = "--batchresponse_";

	internal const string Batch200OK = "HTTP/1.1 200 OK";

	internal const string OdataContext = "{\"@odata.context";

	internal const string Exo_Skip_File_Security_Trimming_Permissions = "Privilege.SkipFileSecurityTrimming";

	internal const string Exo_Skip_File_Security_Trimming_Skip_Client_Access_Rules_Permissions = "Privilege.SkipFileSecurityTrimming Privilege.SkipClientAccessRules";

	internal const string Exo_Domain = "substrate.office.com";

	private const string GraphIdFormat = "SPO_{0}_{1}";

	private const char DriveCompositeIdSeparator = ',';

	private const int LimitOfListItemUniqueId = 20;

	internal const int MaximumAllowedRedirections = 5;

	internal const string RESTAPINotEnabledForBusiness = "RESTAPINotEnabledForBusiness";

	internal const string RESTAPINotEnabledForGroup = "RESTAPINotEnabledForGroup";

	internal const int MaxConcurrentHttpOperations = 100;

	internal const int MaxIdleTimeout = 50000;

	private static char[] PreferHeaderDelimeter = new char[1] { ',' };

	private static char[] KeyValueHeaderDelimeter = new char[1] { '=' };

	internal static string ExchangeActivityStatsRequestTemplate = "/api/beta/Users('{0}')/Files('{1}')";

	internal static string SearchSingleRequestTemplate = "GET {0}?$select=FileName,FileExtension,Id,FileSize,SharePointItem,Visualization,FileCreatedTime,FileModifiedTime,{1} HTTP/1.1";

	internal static string ExchangeActivityStatsRequestTemplateForGroup = "/api/beta/Groups('{0}')/Files('{1}')";

	internal static string MailboxIdTemplate = "SPO_{0}@SPO_{1}";

	internal static IMailboxMapperStorage MapperStorageWithDistributedCache = (IMailboxMapperStorage)new CacheBasedMailboxMapperStorage((IMailboxMapperCache)(object)new MailboxMapperDistributedCache(SPAnalyticsMailboxMappingCache.Current));

	internal static IMailboxMapperStorage MapperStorageWithInMemoryCache = (IMailboxMapperStorage)new CacheBasedMailboxMapperStorage((IMailboxMapperCache)new MailboxMapperMemoryCache(new MemoryCache("MailboxMapperStorageSharedCache")));

	private static string UserAgent = "SPO VroomFileAnalytics 21";

	internal static string[] AnaltyicsApiFileTypeWhiteList = new string[24]
	{
		"docx", "xlsx", "pptx", "doc", "xls", "ppt", "pdf", "vsdx", "vsdm", "vsd",
		"vdx", "vdw", "vss", "vssm", "vssx", "vst", "vstm", "vstx", "vtx", "vsx",
		"odc", "ods", "odt", "odp"
	};

	internal static ItemActivityStatsFacet GetActivitiesByInterval(bool isSiteApi, Guid siteId, Guid webId, Guid listId, Guid listItemId, Guid tenantId, int templateId, Guid groupId, HttpRequestMessage request, ISPWeb spwebWrapper, SPWeb spweb)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Expected O, but got Unknown
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Expected O, but got Unknown
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Expected O, but got Unknown
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Expected O, but got Unknown
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected O, but got Unknown
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, object> properties = new Dictionary<string, object>();
		SPOperationId val = (SPOperationId)(isSiteApi ? 35 : 36);
		string callerId = GetCallerId(request);
		IncomingRequestQosEvent val2 = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)val), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, callerId, default(Guid), ULS.CorrelationGetVisibleID());
		try
		{
			if (!IsTenantTypeSupported(request.RequestUri.Host))
			{
				throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "TenantTypeNotSupported")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36964384u));
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.RequestUri.Query);
			string endDateTime = nameValueCollection["endDateTime"];
			string queryString = TranslateGetActivitiesByIntervalQueryStringToExo(nameValueCollection);
			string text = FileServiceHelper.EncodeId(siteId, webId, listItemId);
			string graphId = GetGraphId(siteId.ToString(), webId.ToString(), listId.ToString(), text);
			UpdateProperties(ref properties, "SiteId", siteId.ToString());
			UpdateProperties(ref properties, "GroupId", groupId.ToString());
			UpdateProperties(ref properties, "WebTemplateId", templateId.ToString());
			UpdateProperties(ref properties, "WebId", webId.ToString());
			UpdateProperties(ref properties, "ListId", listId.ToString());
			UpdateProperties(ref properties, "ListItemId", listItemId.ToString());
			UpdateProperties(ref properties, "EncodedItemId", text);
			UpdateProperties(ref properties, "GraphId", graphId);
			string mailboxId = GetMailboxId(siteId.ToString(), graphId, tenantId, siteId);
			string xAnchorMailbox = string.Empty;
			if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.XAnchorMailboxKillSwitch, "12/7/2017", "Set xAnchorMailbox to be empty.") && !isSiteApi)
			{
				xAnchorMailbox = mailboxId;
			}
			bool flag = IsGroup(templateId, groupId);
			string path = ((!flag) ? string.Format(ExchangeActivityStatsRequestTemplate, mailboxId, graphId) : string.Format(ExchangeActivityStatsRequestTemplateForGroup, mailboxId, graphId));
			string outlookTimeZone = ExtractMsTimezoneHeader(request.Headers);
			string scopes = ((!flag) ? "Files.Read.All" : "Group.Read.Shared Files.Read.All Group.ReadWrite.All");
			string responseString = string.Empty;
			bool flag2 = false;
			bool flag3 = true;
			try
			{
				responseString = SendHttpRequestToExo(path, queryString, string.Empty, scopes, outlookTimeZone, xAnchorMailbox, string.Empty, HttpMethod.Get, NullableEnum.op_Implicit((Enum)(object)val), properties, siteId.ToString(), skipFileSecurityTrimming: true);
			}
			catch (WebException ex)
			{
				bool flag4 = false;
				bool flag5 = false;
				if (ex.Status == WebExceptionStatus.ProtocolError)
				{
					HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
					if (httpWebResponse != null)
					{
						if (httpWebResponse.StatusCode == HttpStatusCode.NotFound)
						{
							string fileName = GetFileName(spwebWrapper, spweb, listItemId);
							if (!IsFileTypeSupported(fileName, isSiteApi))
							{
								throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "FileTypeNotSupported")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36964385u));
							}
							double fileCreatedSeconds = GetFileCreatedSeconds(spwebWrapper, spweb, listItemId, ref properties);
							using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
							{
								string text2 = streamReader.ReadToEnd();
								UpdateProperties(ref properties, "ErrorResponseString", text2);
								if (text2.Contains("RESTAPINotEnabledForBusiness"))
								{
									path = string.Format(ExchangeActivityStatsRequestTemplate, mailboxId, graphId);
									flag4 = true;
								}
								else if (text2.Contains("RESTAPINotEnabledForGroup"))
								{
									path = string.Format(ExchangeActivityStatsRequestTemplateForGroup, mailboxId, graphId);
									flag4 = true;
								}
								if (flag4)
								{
									try
									{
										responseString = SendHttpRequestToExo(path, queryString, string.Empty, "Group.Read.Shared Files.Read.All Group.ReadWrite.All", outlookTimeZone, xAnchorMailbox, string.Empty, HttpMethod.Get, NullableEnum.op_Implicit((Enum)(object)val), properties, siteId.ToString(), skipFileSecurityTrimming: true);
										flag5 = true;
									}
									catch (Exception ex2)
									{
										UpdateProperties(ref properties, "RetryException", ex2.ToString());
										if (fileCreatedSeconds <= 3600.0)
										{
											flag2 = true;
										}
										if (!flag2)
										{
											UpdateProperties(ref properties, "ResultsPending", flag2.ToString());
											throw;
										}
									}
								}
							}
							if (!flag5 && fileCreatedSeconds <= 3600.0)
							{
								flag2 = true;
							}
						}
						else if (httpWebResponse.StatusCode == HttpStatusCode.Unauthorized)
						{
							if (IsGuestUser(ref properties))
							{
								UpdateProperties(ref properties, "401_GuestUser", bool.TrueString);
								throw FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, "UserTypeNotSupported")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(36964386u));
							}
							UpdateProperties(ref properties, "401_GuestUser", bool.FalseString);
						}
						else if (httpWebResponse.StatusCode == HttpStatusCode.InternalServerError)
						{
							if (IsGuestUser(ref properties))
							{
								UpdateProperties(ref properties, "500_GuestUser", bool.TrueString);
								throw FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, "UserTypeNotSupported")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(36964387u));
							}
							UpdateProperties(ref properties, "500_GuestUser", bool.FalseString);
						}
					}
					httpWebResponse.Dispose();
				}
				UpdateProperties(ref properties, "ResultsPending", flag2.ToString());
				if (!flag5 && !flag2)
				{
					throw;
				}
			}
			ItemActivityStatsFacet val3;
			if (flag2)
			{
				val3 = new ItemActivityStatsFacet();
				ItemActivityStat val4 = new ItemActivityStat();
				IncompleteDataFacet val5 = new IncompleteDataFacet();
				val5.ResultsPending = true;
				val4.IncompleteData = val5;
				ItemActivityStat val6 = val4;
				((Collection<ItemActivityStat>)(object)val3).Add(val6);
				ULS.SendTraceTag(35131905u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "File was just created, analytics data is pending.");
			}
			else
			{
				val3 = ParseActivityStatsReturnFromExo(responseString, outlookTimeZone, endDateTime);
			}
			((QosEventBase)val2).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return val3;
		}
		catch (Exception ex3)
		{
			Exception ex4 = TranslateToVroomException(ex3, (ErrorType)1);
			UpdateProperties(ref properties, "Exception", ex3.ToString());
			SetMonitorResult(val2, ex4);
			throw ex4;
		}
		finally
		{
			LogQosEvent((IQosEvent)(object)val2, properties, logToUls: true);
		}
	}

	internal static ItemsFacet SearchItemsWithAnalytics(bool isSiteApi, Guid siteId, Guid webId, Guid listId, int webTemplateId, Guid groupId, Guid tenantId, ODataQueryOptions queryOptions, ISPWeb web)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, object> properties = new Dictionary<string, object>();
		UpdateProperties(ref properties, "SiteId", siteId.ToString());
		UpdateProperties(ref properties, "WebId", webId.ToString());
		UpdateProperties(ref properties, "ListId", listId.ToString());
		UpdateProperties(ref properties, "GroupId", groupId.ToString());
		UpdateProperties(ref properties, "WebTemplateId", webTemplateId.ToString());
		HttpRequestMessage request = queryOptions.Request;
		string callerId = GetCallerId(request);
		bool flag = IsSearchById(request);
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)(flag ? 27 : 28)), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, callerId, default(Guid), ULS.CorrelationGetVisibleID());
		try
		{
			if (!IsTenantTypeSupported(request.RequestUri.Host))
			{
				throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "TenantTypeNotSupported")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36964416u));
			}
			HttpRequestHeaders headers = request.Headers;
			DateTime dateTime = DateTime.UtcNow.Date.AddDays(-6.0);
			DateTime sinceDateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, DateTimeKind.Utc);
			string xAnchorMailbox = string.Empty;
			if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.XAnchorMailboxKillSwitch, "12/7/2017", "Set xAnchorMailbox to be empty.") && !isSiteApi)
			{
				xAnchorMailbox = string.Format(MailboxIdTemplate, siteId.ToString(), tenantId.ToString());
			}
			string outlookTimeZone = ExtractMsTimezoneHeader(headers);
			string arg = string.Format(MailboxIdTemplate, siteId.ToString(), tenantId.ToString());
			string text = Guid.NewGuid().ToString();
			UpdateProperties(ref properties, "batchId", text);
			ItemsFacet result;
			if (flag)
			{
				string text2 = ((!IsGroup(webTemplateId, groupId)) ? $"/api/beta/Users('{arg}')/$batch" : $"/api/beta/Groups('{arg}')/$batch");
				string queryString = GenerateBatchQueryString();
				string body = GenerateBatchSearchBody(request, sinceDateTime, queryOptions, text2, text, tenantId, siteId, webId, listId, groupId, webTemplateId, web);
				string response = SendHttpRequestToExo(text2, queryString, body, "Group.Read.Shared Files.Read.All Group.ReadWrite.All", outlookTimeZone, xAnchorMailbox, text, HttpMethod.Post, NullableEnum.op_Implicit((Enum)(object)(SPOperationId)27), properties, siteId.ToString());
				result = ParseDriveSearchItemsReturnFromExo(response, queryOptions, outlookTimeZone);
				ODataQueryOptionsExtensions.RemoveFilterFromQuery(queryOptions, queryOptions.Filter);
			}
			else
			{
				string text2 = ((!IsGroup(webTemplateId, groupId)) ? $"/api/beta/Users('{arg}')/files" : $"/api/beta/Groups('{arg}')/files");
				string queryString2 = TranslateSearchItemsQueryStringToExo(request, sinceDateTime, queryOptions);
				string response2 = SendHttpRequestToExo(text2, queryString2, string.Empty, "Group.Read.Shared Files.Read.All Group.ReadWrite.All", outlookTimeZone, xAnchorMailbox, string.Empty, HttpMethod.Get, NullableEnum.op_Implicit((Enum)(object)(SPOperationId)28), properties, siteId.ToString());
				result = ParseDriveItemsReturnFromExo(response2, queryOptions, outlookTimeZone);
				ODataQueryOptionsExtensions.RemoveOrderByFromQuery(queryOptions, queryOptions.OrderBy);
			}
			((QosEventBase)val).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return result;
		}
		catch (Exception e)
		{
			Exception ex = TranslateToVroomException(e, (ErrorType)1);
			UpdateProperties(ref properties, "Exception", ex.ToString());
			SetMonitorResult(val, ex);
			throw ex;
		}
		finally
		{
			LogQosEvent((IQosEvent)(object)val, properties, logToUls: true);
		}
	}

	internal static ItemsFacet GetPopularItems(Guid siteId, Guid tenantId, ODataQueryOptions queryOptions)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, object> properties = new Dictionary<string, object>();
		UpdateProperties(ref properties, "SiteId", siteId.ToString());
		HttpRequestMessage request = queryOptions.Request;
		string callerId = GetCallerId(request);
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)26), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, callerId, default(Guid), ULS.CorrelationGetVisibleID());
		try
		{
			if (!IsTenantTypeSupported(request.RequestUri.Host))
			{
				throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "TenantTypeNotSupported")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36964417u));
			}
			DateTime dateTime = DateTime.UtcNow.Date.AddDays(-6.0);
			DateTime sinceDateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, DateTimeKind.Utc);
			string xAnchorMailbox = string.Empty;
			if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.XAnchorMailboxKillSwitch, "12/7/2017", "Set xAnchorMailbox to be empty."))
			{
				xAnchorMailbox = string.Format(MailboxIdTemplate, siteId.ToString(), tenantId.ToString());
			}
			string queryString = TranslatePopularItemsQueryStringToExo(sinceDateTime, queryOptions);
			string outlookTimeZone = ExtractMsTimezoneHeader(queryOptions.Request.Headers);
			string arg = string.Format(MailboxIdTemplate, siteId.ToString(), tenantId.ToString());
			string path = $"/api/beta/Users('{arg}')/files";
			string response = SendHttpRequestToExo(path, queryString, string.Empty, "Files.Read.All", outlookTimeZone, xAnchorMailbox, string.Empty, HttpMethod.Get, NullableEnum.op_Implicit((Enum)(object)(SPOperationId)26), properties, siteId.ToString());
			ItemsFacet result = ParseDriveItemsReturnFromExo(response, queryOptions, outlookTimeZone);
			((QosEventBase)val).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return result;
		}
		catch (Exception e)
		{
			Exception ex = TranslateToVroomException(e, (ErrorType)1);
			UpdateProperties(ref properties, "Exception", ex.ToString());
			SetMonitorResult(val, ex);
			throw ex;
		}
		finally
		{
			LogQosEvent((IQosEvent)(object)val, properties, logToUls: true);
		}
	}

	internal static ItemActivityStat RetrieveActivityStats(bool isSiteApi, Guid siteId, Guid webId, Guid listId, Guid listItemId, Guid tenantId, string exofacet, int templateId, Guid groupId, HttpRequestMessage request, ISPWeb spwebWrapper, SPWeb spweb)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Expected O, but got Unknown
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Expected O, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Expected O, but got Unknown
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Expected O, but got Unknown
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		SPOperationId val = (SPOperationId)(isSiteApi ? 44 : 45);
		string callerId = GetCallerId(request);
		IncomingRequestQosEvent val2 = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)val), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, callerId, default(Guid), ULS.CorrelationGetVisibleID());
		Dictionary<string, object> properties = new Dictionary<string, object>();
		try
		{
			if (!IsTenantTypeSupported(request.RequestUri.Host))
			{
				throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "TenantTypeNotSupported")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36964418u));
			}
			string text = FileServiceHelper.EncodeId(siteId, webId, listItemId);
			string graphId = GetGraphId(siteId.ToString(), webId.ToString(), listId.ToString(), text);
			UpdateProperties(ref properties, "SiteId", siteId.ToString());
			UpdateProperties(ref properties, "GroupId", groupId.ToString());
			UpdateProperties(ref properties, "WebTemplateId", templateId.ToString());
			UpdateProperties(ref properties, "WebId", webId.ToString());
			UpdateProperties(ref properties, "ListId", listId.ToString());
			UpdateProperties(ref properties, "ListItemId", listItemId.ToString());
			UpdateProperties(ref properties, "EncodedItemId", text);
			UpdateProperties(ref properties, "GraphId", graphId);
			string mailboxId = GetMailboxId(siteId.ToString(), graphId, tenantId, siteId);
			string xAnchorMailbox = string.Empty;
			if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.XAnchorMailboxKillSwitch, "12/7/2017", "Set xAnchorMailbox to be empty.") && !isSiteApi)
			{
				xAnchorMailbox = mailboxId;
			}
			bool flag = IsGroup(templateId, groupId);
			string path = ((!flag) ? string.Format(ExchangeActivityStatsRequestTemplate, mailboxId, graphId) : string.Format(ExchangeActivityStatsRequestTemplateForGroup, mailboxId, graphId));
			string outlookTimeZone = ExtractMsTimezoneHeader(request.Headers);
			string queryString = ExtractAndBuildActivityStatsQueryString(request, exofacet);
			string scopes = ((!flag) ? "Files.Read.All" : "Group.Read.Shared Files.Read.All Group.ReadWrite.All");
			string responseString = string.Empty;
			bool flag2 = false;
			bool flag3 = true;
			try
			{
				responseString = SendHttpRequestToExo(path, queryString, string.Empty, scopes, outlookTimeZone, xAnchorMailbox, string.Empty, HttpMethod.Get, NullableEnum.op_Implicit((Enum)(object)val), properties, siteId.ToString(), skipFileSecurityTrimming: true);
			}
			catch (WebException ex)
			{
				bool flag4 = false;
				bool flag5 = false;
				if (ex.Status == WebExceptionStatus.ProtocolError)
				{
					HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
					if (httpWebResponse != null)
					{
						if (httpWebResponse.StatusCode == HttpStatusCode.NotFound)
						{
							string fileName = GetFileName(spwebWrapper, spweb, listItemId);
							if (!IsFileTypeSupported(fileName, isSiteApi))
							{
								throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "FileTypeNotSupported")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36964419u));
							}
							double fileCreatedSeconds = GetFileCreatedSeconds(spwebWrapper, spweb, listItemId, ref properties);
							using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
							{
								string text2 = streamReader.ReadToEnd();
								UpdateProperties(ref properties, "ErrorResponseString", text2);
								if (text2.Contains("RESTAPINotEnabledForBusiness"))
								{
									path = string.Format(ExchangeActivityStatsRequestTemplate, mailboxId, graphId);
									flag4 = true;
								}
								else if (text2.Contains("RESTAPINotEnabledForGroup"))
								{
									path = string.Format(ExchangeActivityStatsRequestTemplateForGroup, mailboxId, graphId);
									flag4 = true;
								}
								if (flag4)
								{
									try
									{
										responseString = SendHttpRequestToExo(path, queryString, string.Empty, "Group.Read.Shared Files.Read.All Group.ReadWrite.All", outlookTimeZone, xAnchorMailbox, string.Empty, HttpMethod.Get, NullableEnum.op_Implicit((Enum)(object)val), properties, siteId.ToString(), skipFileSecurityTrimming: true);
										flag5 = true;
									}
									catch (Exception ex2)
									{
										UpdateProperties(ref properties, "RetryException", ex2.ToString());
										if (fileCreatedSeconds <= 3600.0)
										{
											flag2 = true;
										}
										if (!flag2)
										{
											UpdateProperties(ref properties, "ResultsPending", flag2.ToString());
											throw;
										}
									}
								}
							}
							if (!flag5 && fileCreatedSeconds <= 3600.0)
							{
								flag2 = true;
							}
						}
						else if (httpWebResponse.StatusCode == HttpStatusCode.Unauthorized)
						{
							if (IsGuestUser(ref properties))
							{
								UpdateProperties(ref properties, "401_GuestUser", bool.TrueString);
								throw FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, "UserTypeNotSupported")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(36964420u));
							}
							UpdateProperties(ref properties, "401_GuestUser", bool.FalseString);
						}
						else if (httpWebResponse.StatusCode == HttpStatusCode.InternalServerError)
						{
							if (IsGuestUser(ref properties))
							{
								UpdateProperties(ref properties, "500_GuestUser", bool.TrueString);
								throw FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, "UserTypeNotSupported")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(36964421u));
							}
							UpdateProperties(ref properties, "500_GuestUser", bool.FalseString);
						}
					}
					httpWebResponse.Dispose();
				}
				UpdateProperties(ref properties, "ResultsPending", flag2.ToString());
				if (!flag5 && !flag2)
				{
					throw;
				}
			}
			ItemActivityStat val5;
			if (flag2)
			{
				ItemActivityStat val3 = new ItemActivityStat();
				IncompleteDataFacet val4 = new IncompleteDataFacet();
				val4.ResultsPending = true;
				val3.IncompleteData = val4;
				val5 = val3;
				if (!Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.AllowExpandWhenResultIsPending, "2/2/2018", "AllowExpandWhenResultIsPending"))
				{
					VroomObjectExtensions.SetExpandedOn<ItemActivityStat>(val5, new string[1] { "activities" });
				}
				ULS.SendTraceTag(35131906u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "File was just created, analytics data is pending.");
			}
			else
			{
				val5 = ParseAnalyticsReturnFromExo(responseString, exofacet, outlookTimeZone, properties);
				if (val5.Access != null)
				{
					UpdateProperties(ref properties, "ViewCount", val5.Access.ActionCount.ToString());
					UpdateProperties(ref properties, "ViewerCount", val5.Access.ActorCount.ToString());
				}
			}
			((QosEventBase)val2).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return val5;
		}
		catch (Exception e)
		{
			Exception ex3 = TranslateToVroomException(e, (ErrorType)1);
			UpdateProperties(ref properties, "Exception", ex3.ToString());
			SetMonitorResult(val2, ex3);
			throw ex3;
		}
		finally
		{
			LogQosEvent((IQosEvent)(object)val2, properties, logToUls: true);
		}
	}

	internal static ItemsFacet ParseDriveSearchItemsReturnFromExo(string response, ODataQueryOptions queryOptions, string outlookTimeZone)
	{
		string response2 = ParseBatchRequestResult(response);
		return ParseDriveItemsReturnFromExo(response2, queryOptions, outlookTimeZone);
	}

	internal static ItemsFacet ParseDriveItemsReturnFromExo(string response, ODataQueryOptions queryOptions, string outlookTimeZone)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		Tuple<ItemsFacet, string> tuple = ParseItemsReturnFromExo(response, outlookTimeZone);
		ItemsFacet item = tuple.Item1;
		string item2 = tuple.Item2;
		if (queryOptions != null)
		{
			ODataQueryOptionsExtensions.SetResponseSkipToken(queryOptions, new SkipToken(item2, (int?)null));
		}
		return item;
	}

	internal static string TranslateGetActivitiesByIntervalQueryStringToExo(NameValueCollection queryStringCollection)
	{
		string text = queryStringCollection["interval"];
		string text2 = queryStringCollection["startDateTime"];
		string text3 = queryStringCollection["endDateTime"];
		string text4 = "$select=AnalyticsStats";
		if (!string.IsNullOrEmpty(text))
		{
			text4 += $"&interval={text}";
		}
		if (!string.IsNullOrEmpty(text2))
		{
			text4 += $"&startDateTime={text2}";
		}
		if (!string.IsNullOrEmpty(text3))
		{
			text4 += $"&endDateTime={text3}";
		}
		return text4;
	}

	internal static string GenerateBatchQueryString()
	{
		return string.Empty;
	}

	internal static bool IsSearchById(HttpRequestMessage request)
	{
		bool result = false;
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.RequestUri.Query);
		string value = nameValueCollection["$filter"];
		if (!string.IsNullOrWhiteSpace(value))
		{
			result = true;
		}
		return result;
	}

	internal static string GenerateBatchSearchBody(HttpRequestMessage request, DateTime sinceDateTime, ODataQueryOptions queryOptions, string sitePath, string batchId, Guid tenantId, Guid siteId, Guid webId, Guid listId, Guid groupId, int templateId, ISPWeb web)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		sinceDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.RequestUri.Query);
		string text = nameValueCollection["$filter"];
		string text2 = nameValueCollection["$expand"];
		string empty = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(text2))
		{
			if (text2.Contains("analytics($expand=allTime)") && text2.Contains("analytics($expand=lastSevenDays)"))
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Search doesn't support expand both allTime and lastSevenDays at the same time.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964422u));
			}
			if (text2.Contains("analytics($expand=lastSevenDays)"))
			{
				empty = "LastSevenDaysAnalyticsStats";
			}
			else
			{
				if (!text2.Contains("analytics($expand=allTime)"))
				{
					throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Expand either analytics($expand=allTime) or analytics($expand=lastSevenDays) is required.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964423u));
				}
				empty = "AllTimeAnalyticsStats";
			}
			if (!string.IsNullOrEmpty(text))
			{
				int count = Regex.Matches(text, "listItemUniqueId").Count;
				if (count > 20)
				{
					throw ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Number of listItemUnqiueId exceeded limit " + 20), TaggingUtilities.ReserveTag(36964425u));
				}
				if (count <= 0)
				{
					throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "listItemUnqiueId doesn't exist in filter")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964426u));
				}
				string[] array = Regex.Split(text, " or ", RegexOptions.IgnoreCase);
				bool flag = IsGroup(templateId, groupId);
				string[] array2 = array;
				foreach (string item in array2)
				{
					Tuple<Guid, Guid> tuple = ExtractListIdAndListItemUniqueId(item);
					if (listId == Guid.Empty)
					{
						listId = tuple.Item1;
					}
					Guid item2 = tuple.Item2;
					if (item2 != Guid.Empty && HasPermission(web, item2))
					{
						stringBuilder.AppendLine("--" + batchId);
						stringBuilder.AppendLine("Content-Type: application/http");
						stringBuilder.AppendLine("Content-Transfer-Encoding: binary");
						stringBuilder.AppendLine();
						string fileId = FileServiceHelper.EncodeId(siteId, webId, item2);
						string graphId = GetGraphId(siteId.ToString(), webId.ToString(), listId.ToString(), fileId);
						string mailboxId = GetMailboxId(siteId.ToString(), graphId, tenantId, siteId);
						string arg = string.Format(flag ? ExchangeActivityStatsRequestTemplateForGroup : ExchangeActivityStatsRequestTemplate, mailboxId, graphId);
						string value = string.Format(SearchSingleRequestTemplate, arg, empty);
						stringBuilder.AppendLine(value);
						stringBuilder.AppendLine();
					}
				}
			}
			return stringBuilder.ToString();
		}
		throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Expand cannot be null or empty.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964424u));
	}

	internal static string TranslateSearchItemsQueryStringToExo(HttpRequestMessage request, DateTime sinceDateTime, ODataQueryOptions queryOptions)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		string text = sinceDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.RequestUri.Query);
		string text2 = nameValueCollection["$filter"];
		string text3 = nameValueCollection["$orderBy"];
		string text4 = nameValueCollection["$expand"];
		string empty = string.Empty;
		new StringBuilder();
		if (!string.IsNullOrEmpty(text4))
		{
			if (text4.Contains("analytics($expand=allTime)") && text4.Contains("analytics($expand=lastSevenDays)"))
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Search doesn't support expand both allTime and lastSevenDays at the same time.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964427u));
			}
			if (text4.Contains("analytics($expand=lastSevenDays)"))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					text2 += " and ";
				}
				string text5 = string.Empty;
				if (!string.IsNullOrEmpty(text3) && text3.Contains("actionCount"))
				{
					text5 += "LastSevenDaysAnalyticsStats/ViewCount gt 0 and ";
				}
				if (!string.IsNullOrEmpty(text3) && text3.Contains("actorCount"))
				{
					text5 += "LastSevenDaysAnalyticsStats/ViewerCount gt 0 and ";
				}
				text2 = text2 + text5 + "LastSevenDaysAnalyticsStats/LastActivityDateTime gt " + text;
				empty = "$select=FileName,FileExtension,Id,FileSize,SharePointItem,Visualization,FileCreatedTime,FileModifiedTime,LastSevenDaysAnalyticsStats";
			}
			else
			{
				if (!text4.Contains("analytics($expand=allTime)"))
				{
					throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Expand either analytics($expand=allTime) or analytics($expand=lastSevenDays) is required.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964428u));
				}
				empty = "$select=FileName,FileExtension,Id,FileSize,SharePointItem,Visualization,FileCreatedTime,FileModifiedTime,AllTimeAnalyticsStats";
			}
			if (!string.IsNullOrEmpty(text3))
			{
				text3 = text3.Replace("analytics/lastSevenDays/access", "LastSevenDaysAnalyticsStats").Replace("analytics/allTime/access", "AllTimeAnalyticsStats");
				text3 = text3.Replace("actionCount", "ViewCount").Replace("actorCount", "ViewerCount");
				if (text3.Contains("LastSevenDaysAnalyticsStats"))
				{
					text3 += ",LastSevenDaysAnalyticsStats/LastActivityDateTime desc";
				}
				empty = empty + "&$orderBy=" + text3;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				empty = empty + "&$filter=" + text2;
			}
			SkipToken requestSkipToken = ODataQueryOptionsExtensions.GetRequestSkipToken(queryOptions);
			if (requestSkipToken != null)
			{
				empty = empty + "&$skipToken=" + requestSkipToken.CustomPayload;
				empty = empty + "&$top=" + requestSkipToken.PageSize;
			}
			return empty;
		}
		throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Expand cannot be null or empty.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964429u));
	}

	internal static string TranslatePopularItemsQueryStringToExo(DateTime sinceDateTime, ODataQueryOptions queryOptions)
	{
		string arg = sinceDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
		string text = $"$select=FileName,Id,FileSize,SharePointItem,Visualization,FileCreatedTime,FileModifiedTime,AllTimeAnalyticsStats,LastSevenDaysAnalyticsStats&$orderBy=LastSevenDaysAnalyticsStats/ViewerCount desc,LastSevenDaysAnalyticsStats/LastActivityDateTime desc,UserRelationship/LastModifiedDateTime,SharePointItem/ContentClass&$filter=LastSevenDaysAnalyticsStats/ViewerCount gt 0 and LastSevenDaysAnalyticsStats/LastActivityDateTime gt {arg} and (SharePointItem/ContentClass eq 'STS_ListItem_DocumentLibrary' or SharePointItem/ContentClass eq 'STS_ListItem_MySiteDocumentLibrary')";
		SkipToken requestSkipToken = ODataQueryOptionsExtensions.GetRequestSkipToken(queryOptions);
		if (requestSkipToken != null)
		{
			text = text + "&$skipToken=" + requestSkipToken.CustomPayload;
			text = text + "&$top=" + requestSkipToken.PageSize;
		}
		return text;
	}

	internal static string GetLoggedInUserInfo(UserInfo property)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		string result = null;
		if (SPContext.Current != null || SPContext.Current.Web != null)
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser != null)
			{
				switch (property)
				{
				case UserInfo.Email:
					result = currentUser.Email;
					break;
				case UserInfo.Name:
					result = ((SPPrincipal)currentUser).Name;
					break;
				}
				return result;
			}
			ULS.SendTraceTag(25294818u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "User is null");
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "User identity is null in the request.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964430u));
		}
		ULS.SendTraceTag(25294819u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SPContext isnt set");
		throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The request context isnt set.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964431u));
	}

	internal static bool IsGuestUser(ref Dictionary<string, object> properties)
	{
		bool result = false;
		if (SPContext.Current != null || SPContext.Current.Web != null)
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser != null)
			{
				bool isEmailAuthenticationGuestUser = currentUser.IsEmailAuthenticationGuestUser;
				bool isShareByEmailGuestUser = currentUser.IsShareByEmailGuestUser;
				bool isShareByLinkGuestUser = currentUser.IsShareByLinkGuestUser;
				UpdateProperties(ref properties, "IsEmailAuthenticationGuestUser", isEmailAuthenticationGuestUser.ToString());
				UpdateProperties(ref properties, "IsShareByEmailGuestUser", isShareByEmailGuestUser.ToString());
				UpdateProperties(ref properties, "IsShareByLinkGuestUser", isShareByLinkGuestUser.ToString());
				string text = ((SPPrincipal)currentUser).LoginName.ToLower();
				bool flag = text.Contains("urn:spo:anon") || text.Contains("urn:spo:guest") || text.Contains("#ext#") || text.Contains("urn%3aspo%3aanon") || text.Contains("urn%3aspo%3aguest");
				result = isEmailAuthenticationGuestUser || isShareByEmailGuestUser || isShareByLinkGuestUser || flag;
			}
			else
			{
				ULS.SendTraceTag(35775188u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "User is null");
			}
		}
		else
		{
			ULS.SendTraceTag(35775189u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SPContext isnt set");
		}
		return result;
	}

	internal static SPUser GetDriveOwner(SPSite site)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPUser owner = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(site.ID);
			try
			{
				owner = val.Owner;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return owner;
	}

	internal static bool IsAppOnlyRequest()
	{
		if (SPAppRequestContext.Current != null)
		{
			return SPAppRequestContext.Current.IsAppOnlyRequest;
		}
		return false;
	}

	internal static Guid GetTenantIdFromSiteSubscriptionId()
	{
		Guid result = Guid.Empty;
		SPTenantStore val = SPTenantStore.TryLoadFromSiteSubscriptionId(SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId), true);
		if (val != null)
		{
			result = val.CompanyId;
			val.Dispose();
		}
		return result;
	}

	internal static void UpdateActivityStatFromAnalyticsStatsJson(JToken jToken, ref ItemActivityStat activityStat, string outlookTimeZone, string endDateTime = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (activityStat == null)
		{
			ItemActivityStat val = new ItemActivityStat();
			val.Access = new ItemActionStatFacet();
			activityStat = val;
		}
		activityStat.IncompleteData = ((jToken[(object)"IncompleteData"] == null) ? ((IncompleteDataFacet)null) : ((IncompleteDataFacet)jToken[(object)"IncompleteData"].ToObject(typeof(IncompleteDataFacet))));
		activityStat.StartDateTime = ((jToken[(object)"StartDateTime"] != null) ? ((DateTimeOffset)jToken[(object)"StartDateTime"]) : DateTimeOffset.MinValue);
		activityStat.EndDateTime = ((jToken[(object)"EndDateTime"] != null) ? ((DateTimeOffset)jToken[(object)"EndDateTime"]) : DateTimeOffset.MinValue);
		activityStat.Access.ActionCount = ((jToken[(object)"ViewCount"] != null) ? Convert.ToInt32(((object)jToken[(object)"ViewCount"]).ToString()) : 0);
		activityStat.Access.ActorCount = ((jToken[(object)"ViewerCount"] != null) ? Convert.ToInt32(((object)jToken[(object)"ViewerCount"]).ToString()) : 0);
		activityStat.IsTrending = ((jToken[(object)"IsTrending"] != null) ? jToken[(object)"IsTrending"].ToObject<bool?>() : ((bool?)null));
	}

	internal static Guid DecodeId(string id, Guid expectedSiteId, Guid expectedWebId)
	{
		try
		{
			if (string.IsNullOrEmpty(id) || id.Length != 34)
			{
				ULS.SendTraceTag(25294848u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileServiceHelper.DecodeId has input either is empty or incorrect length: id={0}.", new object[1] { id });
				return Guid.Empty;
			}
			string text = id.Substring(2, 32);
			byte[] source = Base32Encoding.ConvertFromBase32(text.ToUpperInvariant()).ToArray();
			byte[] first = ComputeHashFromSiteIdWebId(expectedSiteId, expectedWebId);
			if (!first.SequenceEqual(source.Take(4).ToArray()))
			{
				ULS.SendTraceTag(25294849u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileServiceHelper.DecodeDocId input targetId={0} because either siteId or webIdis not as expected: siteId={1}, webId={2}.", new object[3] { id, expectedSiteId, expectedWebId });
				return Guid.Empty;
			}
			Guid guid = new Guid(source.Skip(4).Take(16).ToArray());
			ULS.SendTraceTag(25294850u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "FileServiceHelper.DecodeId: id={0} : return docId={1}.", new object[2] { id, guid });
			return guid;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25294851u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileServiceHelper.DecodeId threw exception on input id={0} : \n{1}", new object[2] { id, ex });
			throw;
		}
	}

	internal static void UpdateActivityFromActivityStatsJson(JToken jToken, ref ItemActivity activity, int id)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		if (activity == null)
		{
			activity = new ItemActivity();
		}
		activity.Id = id.ToString("D5");
		activity.ActivityDateTime = ((jToken[(object)"ActivityDateTime"] != null) ? ((DateTimeOffset?)jToken[(object)"ActivityDateTime"]) : ((DateTimeOffset?)null));
		AddActivityType(activity, (jToken[(object)"ActivityType"] != null) ? ((object)jToken[(object)"ActivityType"]).ToString() : string.Empty);
		if (jToken[(object)"Location"] != null)
		{
			activity.Location = new LocationFacet();
			activity.Location.Address = new PhysicalAddressFacet();
			activity.Location.Address.City = ((jToken[(object)"City"] != null) ? ((object)jToken[(object)"City"]).ToString() : string.Empty);
			activity.Location.Address.CountryOrRegion = ((jToken[(object)"CountryOrRegion"] != null) ? ((object)jToken[(object)"CountryOrRegion"]).ToString() : string.Empty);
			activity.Location.Address.PostalCode = ((jToken[(object)"PostalCode"] != null) ? ((object)jToken[(object)"PostalCode"]).ToString() : string.Empty);
			activity.Location.Address.State = ((jToken[(object)"State"] != null) ? ((object)jToken[(object)"State"]).ToString() : string.Empty);
			activity.Location.Address.Street = ((jToken[(object)"Street"] != null) ? ((object)jToken[(object)"Street"]).ToString() : string.Empty);
		}
		if (jToken[(object)"Actor"] == null)
		{
			return;
		}
		activity.Actor = new IdentitySet();
		if (jToken[(object)"Actor"][(object)"User"] != null)
		{
			activity.Actor.User = new Identity();
			activity.Actor.User.Id = ((jToken[(object)"Actor"][(object)"User"][(object)"Id"] != null) ? ((object)jToken[(object)"Actor"][(object)"User"][(object)"Id"]).ToString() : string.Empty);
			activity.Actor.User.DisplayName = ((jToken[(object)"Actor"][(object)"User"][(object)"DisplayName"] != null) ? ((object)jToken[(object)"Actor"][(object)"User"][(object)"DisplayName"]).ToString() : string.Empty);
			if (!Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.SupportEmailInActivities, "2/2/2018", "SupportEmailInActivities"))
			{
				activity.Actor.User.Email = ((jToken[(object)"Actor"][(object)"User"][(object)"Email"] != null) ? ((object)jToken[(object)"Actor"][(object)"User"][(object)"Email"]).ToString() : string.Empty);
			}
		}
		if (jToken[(object)"Actor"][(object)"Application"] != null)
		{
			activity.Actor.Application = new Identity();
			activity.Actor.Application.Id = ((jToken[(object)"Actor"][(object)"Application"][(object)"Id"] != null) ? ((object)jToken[(object)"Actor"][(object)"Application"][(object)"Id"]).ToString() : string.Empty);
			activity.Actor.Application.DisplayName = ((jToken[(object)"Actor"][(object)"Application"][(object)"DisplayName"] != null) ? ((object)jToken[(object)"Actor"][(object)"Application"][(object)"DisplayName"]).ToString() : string.Empty);
		}
	}

	internal static void AddActivityType(ItemActivity activity, string activityType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		string text;
		if ((text = activityType.ToLower()) != null && text == "access")
		{
			activity.Access = new AccessActionFacet();
		}
	}

	internal static ItemActivityStatsFacet ParseActivityStatsReturnFromExo(string responseString, string outlookTimeZone, string endDateTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		ItemActivityStatsFacet val = new ItemActivityStatsFacet();
		JObject val2 = (JObject)JsonConvert.DeserializeObject(responseString);
		if (val2["AnalyticsStats"] != null)
		{
			foreach (JToken item in (IEnumerable<JToken>)val2["AnalyticsStats"])
			{
				ItemActivityStat val3 = new ItemActivityStat();
				val3.Access = new ItemActionStatFacet();
				ItemActivityStat activityStat = val3;
				UpdateActivityStatFromAnalyticsStatsJson(item, ref activityStat, outlookTimeZone, endDateTime);
				((Collection<ItemActivityStat>)(object)val).Add(activityStat);
			}
		}
		return val;
	}

	internal static ItemActivityStat ParseAnalyticsReturnFromExo(string responseString, string exofacet, string outlookTimeZone, Dictionary<string, object> properties)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)42), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		ItemActivityStat val2 = new ItemActivityStat();
		val2.Access = new ItemActionStatFacet();
		ItemActivityStat activityStat = val2;
		try
		{
			JObject val3 = (JObject)JsonConvert.DeserializeObject(responseString);
			if (val3[exofacet] != null)
			{
				UpdateActivityStatFromAnalyticsStatsJson(val3[exofacet], ref activityStat, outlookTimeZone);
			}
			bool displayNamesOfFileViewers = GetDisplayNamesOfFileViewers();
			if (val3["ActivityStats"] != null && displayNamesOfFileViewers)
			{
				activityStat.Activities = new List<ItemActivity>();
				int num = 0;
				foreach (JToken item in (IEnumerable<JToken>)val3["ActivityStats"])
				{
					ItemActivity activity = new ItemActivity();
					UpdateActivityFromActivityStatsJson(item, ref activity, num);
					num++;
					activityStat.Activities.Add(activity);
				}
			}
			else
			{
				activityStat.Activities = null;
			}
			IAnnotatableExtensions.AddInstanceAnnotation((IAnnotatable)(object)activityStat, "@oneDrive.displayNamesOfFileViewers", (object)displayNamesOfFileViewers, true);
			VroomObjectExtensions.SetExpandedOn<ItemActivityStat>(activityStat, new string[1] { "activities" });
			if (val3["FileCreatedTime"] != null)
			{
				DateTimeOffset? dateTimeOffset = (DateTimeOffset?)val3["FileCreatedTime"];
				UpdateProperties(ref properties, "FileCreatedTime", dateTimeOffset.HasValue ? dateTimeOffset.Value.ToString("u") : string.Empty);
			}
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
			LogQosEvent((IQosEvent)(object)val, properties);
		}
	}

	public static ICredentials GetExchangeCredentials(string scope)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ICredentials result = null;
		SPReliabilityMonitor val = new SPReliabilityMonitor("VroomAnalytics21.SendHttpRequestToExo.GetExchangeCredentials", TaggingUtilities.ReserveTag(25294852u), TaggingUtilities.ReserveTag(25294853u), TaggingUtilities.ReserveTag(25294854u), (SPLogType)0, (Dictionary<string, object>)null);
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
			ULS.SendTraceTag(25294855u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Error in GetExchangeCredentials : failed to retrieve credentials :{0}", new object[1] { ex.Message });
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	public static string SendHttpRequestToExo(string path, string queryString, string body, string scopes, string outlookTimeZone, string xAnchorMailbox, string batchId, HttpMethod httpMethod, NullableEnum parentOperation, Dictionary<string, object> properties, string mailboxMapperCacheKey, bool skipFileSecurityTrimming = false)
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
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		ICredentials credentials = null;
		if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.FileAnalyticsSkipFileSecurityTrimming) && skipFileSecurityTrimming)
		{
			scopes = ((!Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.NewScopeForBypassSecurityTrimming, "2/2/2018", "NewScopeForBypassSecurityTrimming")) ? (scopes + " Privilege.SkipFileSecurityTrimming Privilege.SkipClientAccessRules") : (scopes + " Privilege.SkipFileSecurityTrimming"));
		}
		credentials = GetExchangeCredentials(scopes);
		string text = string.Empty;
		int num = 0;
		HttpWebRequest httpWebRequest = null;
		Stopwatch stopwatch = new Stopwatch();
		OutgoingRequestQosEvent val = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)47), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), parentOperation, NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		OutgoingRequestQosEvent val2 = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)29), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), parentOperation, NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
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
				ULS.SendTraceTag(25294856u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Credentials were null.");
				return string.Empty;
			}
			string text2 = GenerateScenarioTag(parentOperation);
			UpdateProperties(ref properties, "scenarioTag", text2);
			httpWebRequest = GenerateHttpWebRequest(path, queryString, body, scopes, outlookTimeZone, UserAgent, xAnchorMailbox, batchId, httpMethod, credentials, text2, skipFileSecurityTrimming);
			stopwatch.Start();
			text = GetHttpWebResponse(httpWebRequest, mailboxMapperCacheKey, properties);
			stopwatch.Stop();
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(25294857u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Response String was empty");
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
			ULS.SendTraceTag(25294858u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::WebException : {0} : request-id {1}", new object[2]
			{
				ex.ToString(),
				text3
			});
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
				ULS.SendTraceTag(25294859u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::WebException : {0}, exo request id : {1}", new object[2]
				{
					ex.ToString(),
					text3
				});
			}
			throw;
		}
		catch (Exception ex2)
		{
			stopwatch.Stop();
			UpdateProperties(ref properties, "Exception", ex2.ToString());
			((QosEventBase)val).SetResult((QosErrorType)2, "GeneralException", 0, (string)null);
			ULS.SendTraceTag(25294860u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Exception getting HttpWebResponse : {0}", new object[1] { ex2.ToString() });
			throw;
		}
		finally
		{
			int num2 = (int)stopwatch.ElapsedMilliseconds;
			num = 0;
			if (!Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.ExtractAuthHeaderFromRequestKillSwitch, "9/26/2017", "Extract Latency headers for Auth from Request"))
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

	internal static bool IsGroup(int templateId, Guid groupId)
	{
		bool flag = false;
		if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.UseGroupIdForGroupDetection, "1/2/2018", "Use groupId for group detection."))
		{
			return 64 == templateId;
		}
		return groupId != Guid.Empty && 64 == templateId;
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
					ULS.SendTraceTag(34719312u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GenerateScenarioTag::ScenarioTag {0} length is greater than 30. returning first 30 characters", new object[1] { text });
					text = text.Substring(0, 30);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34719313u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GenerateScenarioTag::Failed Extracting Scenario Tag : {0}", new object[1] { ex.Message });
		}
		ULS.SendTraceTag(34719314u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GenerateScenarioTag::ScenarioTag will be set to {0}", new object[1] { text });
		return text;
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
			ULS.SendTraceTag(25294861u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Analytics: Failed to convert properties to string : {0}", new object[1] { ex.Message });
		}
		return result;
	}

	internal static void LogQosEvent(IQosEvent monitor, Dictionary<string, object> properties, bool logToUls = false)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (monitor == null)
		{
			ULS.SendTraceTag(25294862u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "LogQosEvent: Monitor object was null");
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
			ULS.SendTraceTag(25294863u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "LogQosEvent: Failed getting QoS Monitor metadata : {0}", new object[1] { ex.Message });
		}
		((IQosEvent)monitor).ErrorInfo = text;
		SPLogger.LogEvent((object)monitor, (SPLogLevel)4, "LogQosEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\Vroom\\src\\Helpers\\AnalyticsHelper.cs", 1859);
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
			ULS.SendTraceTag(25294864u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "LogQosEvent: Failed getting monitor name from QosMonitor : {0}", new object[1] { ex2.Message });
		}
		ULS.SendTraceTag(25294865u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Monitor,{0};{1}", new object[2] { text2, text });
	}

	internal static bool GetDisplayNamesOfFileViewers()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		bool result = false;
		SPReliabilityMonitor val = new SPReliabilityMonitor("VroomFileAnalytics21.GetDisplayNamesOfFileViewers", TaggingUtilities.ReserveTag(25294866u), TaggingUtilities.ReserveTag(25294867u), TaggingUtilities.ReserveTag(25294868u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
			SPAnalyticsPrivacySettingsHelper val2 = new SPAnalyticsPrivacySettingsHelper(siteSubscription);
			result = val2.DisplayNamesOfFileViewers;
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			ULS.SendTraceTag(25294869u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GetDisplayNamesOfFileViewers::Privacy Setting was set to: {0}", new object[1] { result.ToString() });
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	internal static string UpdateQueryStringWithPrivacySettings(string queryString)
	{
		try
		{
			queryString = ((!string.IsNullOrEmpty(queryString)) ? (queryString + "&") : "?");
			queryString = queryString + "DisplayNamesOfFileViewers=" + GetDisplayNamesOfFileViewers();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25294870u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Error UpdateQueryStringWithPrivacySettings: Failed updating Privacy Setting: {0}", new object[1] { ex.Message });
		}
		return queryString;
	}

	public static HttpWebRequest GenerateHttpWebRequest(string path, string queryString, string body, string scopes, string outlookTimeZone, string userAgent, string xAnchorMailbox, string batchId, HttpMethod httpMethod, ICredentials credentials, string scenarioTag, bool skipFileSecurityTrimming = false)
	{
		queryString = UpdateQueryStringWithPrivacySettings(queryString);
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = Uri.UriSchemeHttps;
		uriBuilder.Host = "substrate.office.com";
		uriBuilder.Path = path;
		uriBuilder.Query = queryString;
		UriBuilder uriBuilder2 = uriBuilder;
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uriBuilder2.Uri);
		if (!string.IsNullOrEmpty(xAnchorMailbox))
		{
			httpWebRequest.Headers.Add("X-AnchorMailbox", xAnchorMailbox);
		}
		httpWebRequest.Credentials = credentials;
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.PreAuthenticate = true;
		httpWebRequest.Method = httpMethod.ToString();
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.UserAgent = userAgent;
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		httpWebRequest.AllowAutoRedirect = false;
		httpWebRequest.Proxy = null;
		string text = "exchange.behavior=\"FilesRead,ExtensionsAsCvt,EhamJitProvisioning\"";
		if (!string.IsNullOrEmpty(outlookTimeZone))
		{
			text = text + ",outlook.timezone=\"" + outlookTimeZone + "\"";
		}
		if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.FileAnalyticsSkipFileSecurityTrimming) && skipFileSecurityTrimming)
		{
			text += ",substrate.skip-file-security-trimming";
		}
		httpWebRequest.Headers.Add("Prefer", text);
		if (!string.IsNullOrEmpty(scenarioTag))
		{
			httpWebRequest.Headers.Add("scenarioTag", scenarioTag);
		}
		httpWebRequest.Headers["client-request-id"] = ULS.CorrelationGetVisibleID().ToString();
		if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.VroomServerCertificateValidationCallback))
		{
			httpWebRequest.ServerCertificateValidationCallback = delegate
			{
				ULS.SendTraceTag(25294871u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ServerCertificateValidationCallback bypass");
				return true;
			};
		}
		if (httpMethod == HttpMethod.Post)
		{
			httpWebRequest.ContentType = "multipart/mixed; boundary=" + batchId;
			byte[] bytes = Encoding.ASCII.GetBytes(body);
			httpWebRequest.ContentLength = bytes.Length;
			using Stream stream = httpWebRequest.GetRequestStream();
			stream.Write(bytes, 0, bytes.Length);
		}
		ULS.SendTraceTag(25294872u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exchange REST Uri : {0}", new object[1] { uriBuilder2.Uri });
		return httpWebRequest;
	}

	public static void LogServicePointInfo(HttpWebRequest request)
	{
		ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042316u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, $"Uri={request.ServicePoint.Address.OriginalString} ConnectionLimit={request.ServicePoint.ConnectionLimit} CurrentConnections={request.ServicePoint.CurrentConnections} Expect100Continue={request.ServicePoint.Expect100Continue}, IdleSince={request.ServicePoint.IdleSince} MaxIdleTime={request.ServicePoint.MaxIdleTime} ConnectionLeaseTimeout={request.ServicePoint.ConnectionLeaseTimeout} UseNagleAlgorithm={request.ServicePoint.UseNagleAlgorithm}, ServicePointManager.DefaultConnectionLimit={ServicePointManager.DefaultConnectionLimit}, ServicePointManager.DnsRefreshTimeout={ServicePointManager.DnsRefreshTimeout}, ServicePointManager.EnableDnsRoundRobin={ServicePointManager.EnableDnsRoundRobin}, ServicePointManager.Expect100Continue={ServicePointManager.Expect100Continue}, ServicePointManager.MaxServicePointIdleTime={ServicePointManager.MaxServicePointIdleTime}, ServicePointManager.MaxServicePoints={ServicePointManager.MaxServicePoints}, ServicePointManager.UseNagleAlgorithm={ServicePointManager.UseNagleAlgorithm}");
	}

	public static Exception TranslateToVroomException(Exception e, ErrorType errorType = (ErrorType)1)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		if (e.Message.IndexOf("401", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return (Exception)(object)FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException(errorType, e.Message)).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(36964433u));
		}
		if (e.Message.IndexOf("403", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return (Exception)(object)FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException(errorType, e.Message)).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(36964434u));
		}
		if (e.Message.IndexOf("404", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return (Exception)(object)FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException(errorType, e.Message)).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36964435u));
		}
		if (e.Message.IndexOf("500", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return (Exception)(object)FluentExtensions.ExposeMessageToPublic<GeneralVroomException>(new GeneralVroomException(errorType, e.Message)).ID<GeneralVroomException>(TaggingUtilities.ReserveTag(36964436u));
		}
		if (e.Message.IndexOf("501", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return (Exception)(object)FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException(errorType, e.Message)).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36964437u));
		}
		if (e.Message.IndexOf("503", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return (Exception)(object)FluentExtensions.ExposeMessageToPublic<ServiceNotAvailableVroomException>(new ServiceNotAvailableVroomException(errorType, (long?)null, e.Message)).ID<ServiceNotAvailableVroomException>(TaggingUtilities.ReserveTag(36964438u));
		}
		return e;
	}

	public static void SetMonitorResult(IncomingRequestQosEvent monitor, Exception translatedException)
	{
		if (translatedException is NotSupportedVroomException && string.Equals("FileTypeNotSupported", translatedException.Message))
		{
			((QosEventBase)monitor).SetResult((QosErrorType)1, translatedException.GetType().ToString(), 0, (string)null);
		}
		else if (translatedException is NotSupportedVroomException && string.Equals(translatedException.Message, "TenantTypeNotSupported"))
		{
			((QosEventBase)monitor).SetResult((QosErrorType)1, translatedException.GetType().ToString(), 0, (string)null);
		}
		else if (translatedException is AccessDeniedVroomException && string.Equals(translatedException.Message, "UserTypeNotSupported"))
		{
			((QosEventBase)monitor).SetResult((QosErrorType)1, translatedException.GetType().ToString(), 0, (string)null);
		}
		else
		{
			((QosEventBase)monitor).SetResult((QosErrorType)2, translatedException.GetType().ToString(), 0, (string)null);
		}
	}

	public static string GetHttpWebResponse(HttpWebRequest request, string mailboxMapperCacheKey, Dictionary<string, object> properties)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.VroomFileAnalyticsConnectionGroupName))
		{
			request.ConnectionGroupName = UserAgent;
		}
		if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.VroomFileAnalyticsConnectionLeaseTimeout))
		{
			request.ServicePoint.ConnectionLeaseTimeout = 60000;
		}
		request.ServicePoint.Expect100Continue = false;
		request.ServicePoint.UseNagleAlgorithm = false;
		request.ServicePoint.SetTcpKeepAlive(enabled: true, 1000, 2000);
		request.ServicePoint.MaxIdleTime = 50000;
		int workerThreads = 0;
		int completionPortThreads = 0;
		ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
		if (completionPortThreads > 200 && workerThreads > 200)
		{
			request.ServicePoint.ConnectionLimit = 100;
		}
		LogServicePointInfo(request);
		int num = 0;
		bool flag = false;
		do
		{
			using HttpWebResponse httpWebResponse = request.GetResponse() as HttpWebResponse;
			ULS.SendTraceTag(25294875u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetHttpWebResponse : Get Response Completed");
			LogServicePointInfo(request);
			if (httpWebResponse != null && IsRedirect(httpWebResponse.StatusCode))
			{
				IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)43), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
				num++;
				if (num > 5)
				{
					((QosEventBase)val).SetResult((QosErrorType)2, "MaximumAllowedRedirectionsReached", 0, (string)null);
					throw FluentExtensions.ExposeMessageToPublic<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "MaximumAllowedRedirectionsReached")).ID<GeneralVroomException>(TaggingUtilities.ReserveTag(36964439u));
				}
				if (IsScaleOutResponse(httpWebResponse))
				{
					UpdateMailboxMapperCache(httpWebResponse, mailboxMapperCacheKey);
				}
				request = CreateHttpWebRequestCopy(new Uri(httpWebResponse.GetLocation()), request);
				((QosEventBase)val).SetResult((QosErrorType)0, request.RequestUri.ToString(), 0, (string)null);
				flag = true;
			}
			if (flag || httpWebResponse == null)
			{
				continue;
			}
			using Stream stream = httpWebResponse.GetResponseStream();
			string text = ((httpWebResponse.Headers["request-id"] == null) ? string.Empty : httpWebResponse.Headers["request-id"].ToString());
			UpdateProperties(ref properties, "request-id", text);
			string text2 = ((httpWebResponse.Headers["Preference-Applied"] == null) ? string.Empty : httpWebResponse.Headers["Preference-Applied"].ToString());
			UpdateProperties(ref properties, "Preference-Applied", text2);
			ULS.SendTraceTag(25294876u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, $"GetHttpWebResponse : Get Response Stream Completed, exo request id: {text}, Preference-Applied: {text2}");
			if (stream != null)
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					return streamReader.ReadToEnd();
				}
			}
		}
		while (flag);
		return string.Empty;
	}

	internal static Guid GetItemGuid(ResourceHandle resourceHandle, ISPWeb web, bool isSiteApi)
	{
		if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.SecurityCheckKillSwitch, "4/18/2018", "Read file item from database to ensure user has permission."))
		{
			if (isSiteApi)
			{
				return resourceHandle.ListItemKey.UniqueId;
			}
			return resourceHandle.ItemKey.ItemId;
		}
		if (isSiteApi)
		{
			ISPListItem listItem = web.GetListItem(resourceHandle.ListItemKey.UniqueId);
			return listItem.UniqueId;
		}
		ISPListItem listItem2 = resourceHandle.GetListItem((IEnumerable<string>)new string[2] { "ID", "FileRef" });
		return listItem2.UniqueId;
	}

	internal static string ExtractAndBuildActivityStatsQueryString(HttpRequestMessage request, string exofacet)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		if (string.IsNullOrEmpty(exofacet))
		{
			throw FluentExtensions.ExposeMessageToPublic<AssertionFailedVroomException>(new AssertionFailedVroomException((ErrorType)1, "Parameter 'exofacet' was not provided.")).ID<AssertionFailedVroomException>(TaggingUtilities.ReserveTag(36964440u));
		}
		string text = $"$select=ActivityStats,FileCreatedTime,{exofacet}";
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(request.RequestUri.Query);
		string text2 = nameValueCollection["$expand"];
		if (text2 != null && text2.StartsWith("Activities", StringComparison.InvariantCultureIgnoreCase))
		{
			text += "&$expand=ActivityStats";
		}
		return text;
	}

	internal static string ExtractMsTimezoneHeader(HttpRequestHeaders headers)
	{
		string result = string.Empty;
		headers.TryGetValues("Prefer", out var values);
		string text = values.First();
		if (text != null)
		{
			string[] array = text.ToString().Split(PreferHeaderDelimeter);
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (text2.StartsWith("ms.timezone="))
				{
					string[] array3 = text2.Split(KeyValueHeaderDelimeter);
					if (array3.Length == 2)
					{
						result = array3[1].Replace("\"", "");
						break;
					}
				}
			}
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
			ULS.SendTraceTag(25294877u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Analytics: Failed Updating Property for QoS: Key : {0} Value : {1) : Error : {2}", new object[3] { key, value, ex.Message });
		}
	}

	internal static double GetFileCreatedSeconds(ISPWeb spwebWrapper, SPWeb spweb, Guid listItemId, ref Dictionary<string, object> properties)
	{
		double result = double.MaxValue;
		DateTime dateTime = DateTime.MinValue;
		if (spwebWrapper != null)
		{
			ISPFile file = spwebWrapper.GetFile(listItemId);
			dateTime = file.TimeCreated.ToUniversalTime();
			result = (DateTime.UtcNow - dateTime).TotalSeconds;
		}
		else if (spweb != null)
		{
			SPFile file2 = spweb.GetFile(listItemId);
			dateTime = file2.TimeCreated.ToUniversalTime();
			result = (DateTime.UtcNow - dateTime).TotalSeconds;
		}
		UpdateProperties(ref properties, "FileCreatedTime", dateTime.ToString("u"));
		return result;
	}

	internal static string GetFileName(ISPWeb spwebWrapper, SPWeb spweb, Guid listItemId)
	{
		string result = string.Empty;
		if (spwebWrapper != null)
		{
			ISPFile file = spwebWrapper.GetFile(listItemId);
			result = file.Name;
		}
		else if (spweb != null)
		{
			SPFile file2 = spweb.GetFile(listItemId);
			result = file2.Name;
		}
		return result;
	}

	internal static string GetItemIdFromGraphId(string graphId)
	{
		try
		{
			string[] array = graphId.Split('_');
			return array[2];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25294878u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, ex.ToString());
			return null;
		}
	}

	internal static string GetGraphId(string siteId, string webId, string listId, string fileId)
	{
		string text = siteId + "," + webId + (string.IsNullOrEmpty(listId) ? "" : ",") + listId;
		string arg = SPHttpUtility.Base64UrlEncode(text);
		return $"SPO_{arg}_{fileId}";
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
				if (AnaltyicsApiFileTypeWhiteList.Contains(value))
				{
					result = true;
				}
			}
		}
		return result;
	}

	internal static byte[] ComputeHashFromSiteIdWebId(Guid siteId, Guid webId)
	{
		byte[] array = new byte[32];
		siteId.ToByteArray().CopyTo(array, 0);
		webId.ToByteArray().CopyTo(array, 16);
		uint value = ComputeHash(array);
		return BitConverter.GetBytes(value);
	}

	internal static uint ComputeHash(byte[] bytes)
	{
		uint num = 0u;
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(bytes);
		for (int i = 0; i < 4; i++)
		{
			num <<= 8;
			num |= array[i];
		}
		return num;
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

	internal static Tuple<ItemsFacet, string> ParseItemsReturnFromExo(string response, string outlookTimeZone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected O, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected O, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Expected O, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Expected O, but got Unknown
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected O, but got Unknown
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Expected O, but got Unknown
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Expected O, but got Unknown
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Expected O, but got Unknown
		ItemsFacet val = new ItemsFacet();
		JObject val2 = (JObject)JsonConvert.DeserializeObject(response);
		foreach (JToken item2 in (IEnumerable<JToken>)val2["value"])
		{
			SPReliabilityMonitor val3 = new SPReliabilityMonitor("VroomFileAnalytics21.SendHttpRequestToExo.ParseFileSystemItemsReturnFromExo", TaggingUtilities.ReserveTag(25294879u), TaggingUtilities.ReserveTag(25294880u), TaggingUtilities.ReserveTag(25294881u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				string name = ((object)item2[(object)"FileName"]).ToString();
				string graphId = ((object)item2[(object)"Id"]).ToString();
				string itemIdFromGraphId = GetItemIdFromGraphId(graphId);
				long value = ((item2[(object)"FileSize"] != null) ? Convert.ToInt64(item2[(object)"FileSize"]) : 0);
				JToken val4 = item2[(object)"SharePointItem"];
				if (val4 == null)
				{
					((SPReliabilityMonitorBase)val3).UnexpectedFailure(TaggingUtilities.ReserveTag(25294882u), "SharePoint item was null", (Dictionary<string, object>)null);
					ULS.SendTraceTag(25294883u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ParseFileSystemItemsReturnFromExo:: SharePoint item was null");
					continue;
				}
				if (val4[(object)"DefaultEncodingUrl"] == null)
				{
					_ = string.Empty;
				}
				else
				{
					((object)val4[(object)"DefaultEncodingUrl"]).ToString();
				}
				if (val4[(object)"SitePath"] == null)
				{
					_ = string.Empty;
				}
				else
				{
					((object)val4[(object)"SitePath"]).ToString();
				}
				string input = ((val4[(object)"SiteId"] != null) ? ((object)val4[(object)"SiteId"]).ToString() : string.Empty);
				string input2 = ((val4[(object)"WebId"] != null) ? ((object)val4[(object)"WebId"]).ToString() : string.Empty);
				if (val4[(object)"ListId"] == null)
				{
					_ = string.Empty;
				}
				else
				{
					((object)val4[(object)"ListId"]).ToString();
				}
				if (val4[(object)"ListItemId"] == null)
				{
					_ = string.Empty;
				}
				else
				{
					((object)val4[(object)"ListItemId"]).ToString();
				}
				string displayName = ((val4[(object)"ModifiedByDisplayName"] != null) ? ((object)val4[(object)"ModifiedByDisplayName"]).ToString() : string.Empty);
				DateTimeOffset? lastModifiedDateTime = ((item2[(object)"FileModifiedTime"] != null) ? ((DateTimeOffset?)item2[(object)"FileModifiedTime"]) : ((DateTimeOffset?)null));
				DateTimeOffset? createdDateTime = ((item2[(object)"FileCreatedTime"] != null) ? ((DateTimeOffset?)item2[(object)"FileCreatedTime"]) : ((DateTimeOffset?)null));
				JToken val5 = item2[(object)"Visualization"];
				string webUrl = string.Empty;
				if (val5 == null)
				{
					ULS.SendTraceTag(25294912u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ParseFileSystemItemsReturnFromExo:: visualization was null");
				}
				else
				{
					webUrl = ((val5[(object)"AccessUrl"] != null) ? ((object)val5[(object)"AccessUrl"]).ToString() : string.Empty);
				}
				DecodeId(itemIdFromGraphId, Guid.Parse(input), Guid.Parse(input2)).ToString();
				ItemAnalytics val6 = new ItemAnalytics();
				if (item2[(object)"AllTimeAnalyticsStats"] != null)
				{
					ItemActivityStat val7 = new ItemActivityStat();
					val7.Access = new ItemActionStatFacet();
					ItemActivityStat activityStat = val7;
					UpdateActivityStatFromAnalyticsStatsJson(item2[(object)"AllTimeAnalyticsStats"], ref activityStat, outlookTimeZone);
					val6.AllTime = activityStat;
					VroomObjectExtensions.SetExpandedOn<ItemAnalytics>(val6, new string[1] { "allTime" });
				}
				else
				{
					ULS.SendTraceTag(25294913u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ParseFileSystemItemsReturnFromExo:: AllTime analytics was null");
				}
				if (item2[(object)"LastSevenDaysAnalyticsStats"] != null)
				{
					ItemActivityStat val8 = new ItemActivityStat();
					val8.Access = new ItemActionStatFacet();
					ItemActivityStat activityStat2 = val8;
					UpdateActivityStatFromAnalyticsStatsJson(item2[(object)"LastSevenDaysAnalyticsStats"], ref activityStat2, outlookTimeZone);
					val6.LastSevenDays = activityStat2;
					VroomObjectExtensions.SetExpandedOn<ItemAnalytics>(val6, new string[1] { "lastSevenDays" });
				}
				else
				{
					ULS.SendTraceTag(25294914u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ParseFileSystemItemsReturnFromExo:: LastSevenDays analytics was null");
				}
				Item val9 = new Item();
				val9.Id = itemIdFromGraphId;
				val9.Name = name;
				val9.Size = value;
				val9.CreatedDateTime = createdDateTime;
				val9.LastModifiedDateTime = lastModifiedDateTime;
				val9.WebUrl = webUrl;
				IdentitySet val10 = new IdentitySet();
				Identity val11 = new Identity();
				val11.DisplayName = displayName;
				val10.User = val11;
				val9.LastModifiedBy = val10;
				val9.Analytics = val6;
				Item val12 = val9;
				((Collection<Item>)(object)val).Add(val12);
				((SPReliabilityMonitorBase)val3).Success((Dictionary<string, object>)null);
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val3).UnexpectedFailure(ex, (Dictionary<string, object>)null);
				ULS.SendTraceTag(25294915u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ParseFileSystemItemsReturnFromExo::Exception Parsing a single item : {0}", new object[1] { ex.ToString() });
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		VroomObjectExtensions.SetExpandedOn<ItemsFacet>(val, new string[1] { "analytics" });
		string item = string.Empty;
		try
		{
			if (val2["@odata.nextLink"] != null)
			{
				string text = ((object)val2["@odata.nextLink"]).ToString();
				if (!string.IsNullOrEmpty(text))
				{
					Uri uri = new Uri(text);
					item = ExtractQuerystringParameterFromUri(uri, "$skiptoken");
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25294916u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ParseFileSystemItemsReturnFromExo::Exception Parsing NextLink From Exo", new object[1] { ex2.ToString() });
		}
		return new Tuple<ItemsFacet, string>(val, item);
	}

	internal static bool IsRedirect(HttpStatusCode statusCode)
	{
		if (statusCode >= HttpStatusCode.MultipleChoices)
		{
			return statusCode <= (HttpStatusCode)399;
		}
		return false;
	}

	internal static bool IsScaleOutResponse(HttpWebResponse response)
	{
		string[] values = response.Headers.GetValues("IsScaleOutResponse");
		if (values != null)
		{
			return values.Length > 0;
		}
		return false;
	}

	private static bool HasPermission(ISPWeb web, Guid listItemUniqueId)
	{
		bool result = false;
		if (Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.SecurityCheckKillSwitch, "4/18/2018", "Read file item from database to ensure user has permission."))
		{
			return true;
		}
		try
		{
			ISPListItem listItem = web.GetListItem(listItemUniqueId);
			if (listItem != null && !string.IsNullOrWhiteSpace(listItem.Name))
			{
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	private static bool ContainsScaleOutMappingData(HttpWebResponse response)
	{
		string[] values = response.Headers.GetValues("MappingAlgorithm");
		if (values != null)
		{
			return values.Length > 0;
		}
		return false;
	}

	private static MappingDataResponse ReadFromHttpResponse(HttpWebResponse response)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		string value = response.Headers["MappingAlgorithm"];
		string s = response.Headers["MappingAlgorithmVersion"];
		string s2 = response.Headers["MappingGeneration"];
		byte[] array = Convert.FromBase64String(response.Headers["MappingData"]);
		AlgorithmType val = (AlgorithmType)Enum.Parse(typeof(AlgorithmType), value);
		int num = int.Parse(s);
		int num2 = int.Parse(s2);
		return new MappingDataResponse(val, num, num2, array);
	}

	internal static void UpdateMailboxMapperCache(HttpWebResponse response, string mailboxMapperCacheKey)
	{
		if (ContainsScaleOutMappingData(response))
		{
			MappingDataResponse val = ReadFromHttpResponse(response);
			IMailboxMapper spoolsFolderMapper = MailboxMapperFactory.GetSpoolsFolderMapper(val);
			MapperStorageWithInMemoryCache.SetMailboxMapper(mailboxMapperCacheKey, spoolsFolderMapper);
			if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.FileAnalyticsUseDistributedCache))
			{
				MapperStorageWithDistributedCache.SetMailboxMapper(mailboxMapperCacheKey, spoolsFolderMapper);
			}
		}
		else
		{
			MapperStorageWithInMemoryCache.ResetMailboxMapper(mailboxMapperCacheKey);
			if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.FileAnalyticsUseDistributedCache))
			{
				MapperStorageWithDistributedCache.ResetMailboxMapper(mailboxMapperCacheKey);
			}
		}
	}

	internal static HttpWebRequest CreateHttpWebRequestCopy(Uri uri, HttpWebRequest requestToCopy)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
		httpWebRequest.Method = requestToCopy.Method;
		httpWebRequest.Headers["Authorization"] = requestToCopy.Headers["Authorization"];
		httpWebRequest.Headers["scenarioTag"] = requestToCopy.Headers["scenarioTag"];
		httpWebRequest.Headers["XAnchorMailbox"] = requestToCopy.Headers["XAnchorMailbox"];
		httpWebRequest.Headers["Prefer"] = requestToCopy.Headers["Prefer"];
		httpWebRequest.Headers["Client-request-id"] = requestToCopy.Headers["Client-request-id"];
		httpWebRequest.UserAgent = requestToCopy.UserAgent;
		httpWebRequest.Timeout = requestToCopy.Timeout;
		httpWebRequest.Accept = requestToCopy.Accept;
		httpWebRequest.ContentType = requestToCopy.ContentType;
		httpWebRequest.AllowAutoRedirect = requestToCopy.AllowAutoRedirect;
		return httpWebRequest;
	}

	internal static string GetLocation(this HttpWebResponse response)
	{
		return response.Headers["Location"];
	}

	internal static string GetMailboxId(string mailboxMapperCacheKey, string updatedFileID, Guid tenantId, Guid siteId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		IMailboxMapper val = default(IMailboxMapper);
		if (MapperStorageWithInMemoryCache != null && MapperStorageWithInMemoryCache.TryGetMailboxMapper(mailboxMapperCacheKey, ref val))
		{
			Guid mailboxGuid = val.GetMailbox(updatedFileID).MailboxGuid;
			return new MappingMailboxIdentifier(mailboxGuid).GetResourceId(tenantId);
		}
		if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.FileAnalyticsUseDistributedCache) && MapperStorageWithDistributedCache != null && MapperStorageWithDistributedCache.TryGetMailboxMapper(mailboxMapperCacheKey, ref val))
		{
			Guid mailboxGuid2 = val.GetMailbox(updatedFileID).MailboxGuid;
			return new MappingMailboxIdentifier(mailboxGuid2).GetResourceId(tenantId);
		}
		return string.Format(MailboxIdTemplate, siteId.ToString(), tenantId.ToString());
	}

	private static Tuple<Guid, Guid> ExtractListIdAndListItemUniqueId(string item)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		string[] array = Regex.Split(item, " and ", RegexOptions.IgnoreCase);
		string text = string.Empty;
		Guid result = Guid.Empty;
		string text2 = string.Empty;
		Guid result2 = Guid.Empty;
		if (array.Length > 2)
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Only sharepointIds/listId and sharepointIds/listItemUniqueId are allowed in the filter.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964441u));
		}
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			if (text3.Contains("sharepointIds/listItemUniqueId eq "))
			{
				text = text3.Replace("sharepointIds/listItemUniqueId eq ", "").Replace("'", "");
				continue;
			}
			if (text3.Contains("sharepointIds/listId eq "))
			{
				text2 = text3.Replace("sharepointIds/listId eq ", "").Replace("'", "");
				continue;
			}
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Only sharepointIds/listId and sharepointIds/listItemUniqueId are allowed in the filter.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36964442u));
		}
		if (!string.IsNullOrWhiteSpace(text2))
		{
			Guid.TryParse(text2, out result2);
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			Guid.TryParse(text, out result);
		}
		return new Tuple<Guid, Guid>(result2, result);
	}

	private static string ParseBatchRequestResult(string batchResponse)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		JArray val = new JArray();
		string[] array = Regex.Split(batchResponse, "--batchresponse_");
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Contains("{\"@odata.context"))
			{
				string text2 = text.Substring(text.IndexOf("{\"@odata.context"));
				JObject val2 = (JObject)JsonConvert.DeserializeObject(text2);
				val.Add((JToken)(object)val2);
			}
		}
		JObject val3 = new JObject();
		val3.Add("value", (JToken)(object)val);
		return JsonConvert.SerializeObject((object)val3);
	}

	internal static string GetCallerId(HttpRequestMessage request)
	{
		request.Headers.TryGetValues("CallerId", out var values);
		string result = string.Empty;
		if (values != null)
		{
			result = values.First();
		}
		return result;
	}
}
