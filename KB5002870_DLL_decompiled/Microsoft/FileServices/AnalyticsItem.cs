using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Web;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "analytics", RequiredRight = ResourceRight.None, ServerTypeId = "B310140E-6987-48C7-82F6-A03F05249D9D", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class AnalyticsItem
{
	private const string LastSevenDaysAnalyticsStats = "LastSevenDaysAnalyticsStats";

	private const string AllTimeAnalyticsStats = "AllTimeAnalyticsStats";

	private ActivityStat allTime;

	private ActivityStat lastSevenDays;

	internal static string ExchangeActivityStatsRequestTemplate = "/api/beta/Users('{0}')/Files('{1}')";

	internal static string ExchangeActivityStatsRequestTemplateForGroup = "/api/beta/Groups('{0}')/Files('{1}')";

	internal static string ArbitrationMailboxIdTemplate = "SPO_{0}@SPO_{1}";

	private string driveId;

	private string siteId;

	private string webId;

	private string listId;

	private string tenantId;

	private string ownerEmail;

	private string encodedItemId;

	private string fileName;

	private bool isSiteApi;

	private int templateId;

	private DateTime fileCreatedTime;

	private Guid groupId;

	private Dictionary<string, object> properties;

	[ClientCallableProperty(Name = "allTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public ActivityStat AllTime
	{
		get
		{
			if (allTime == null)
			{
				allTime = RetrieveActivityStats("AllTimeAnalyticsStats");
			}
			return allTime;
		}
		set
		{
			allTime = value;
		}
	}

	[ClientCallableProperty(Name = "lastSevenDays", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public ActivityStat LastSevenDays
	{
		get
		{
			if (lastSevenDays == null)
			{
				lastSevenDays = RetrieveActivityStats("LastSevenDaysAnalyticsStats");
			}
			return lastSevenDays;
		}
		set
		{
			lastSevenDays = value;
		}
	}

	internal AnalyticsItem()
	{
	}

	public AnalyticsItem(string driveId, string siteId, string webId, string listId, string encodedItemId, string ownerEmail, string tenantId, string fileName, bool isSiteApi, int templateId, Dictionary<string, object> properties, DateTime fileCreatedTime, Guid groupId)
	{
		this.driveId = driveId;
		this.siteId = siteId;
		this.webId = webId;
		this.listId = listId;
		this.tenantId = tenantId;
		this.encodedItemId = encodedItemId;
		this.ownerEmail = ownerEmail;
		this.fileName = fileName;
		this.isSiteApi = isSiteApi;
		this.templateId = templateId;
		this.properties = properties;
		this.fileCreatedTime = fileCreatedTime;
		this.groupId = groupId;
	}

	private ActivityStat RetrieveActivityStats(string exofacet)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalytics))
		{
			ULS.SendTraceTag(22620124u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "RetrieveActivityStats::VroomFileAnalytics Flight not enabled");
			return null;
		}
		ActivityStat activityStat = null;
		SPOperationId val = (SPOperationId)(isSiteApi ? 44 : 45);
		string text = string.Empty;
		if (HttpContext.Current.Request.Headers["CallerId"] != null)
		{
			text = HttpContext.Current.Request.Headers["CallerId"];
		}
		IncomingRequestQosEvent val2 = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)val), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)3), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, text, default(Guid), ULS.CorrelationGetVisibleID());
		try
		{
			if (!AnalyticsHelper.IsFileTypeSupported(fileName, isSiteApi))
			{
				throw new InvalidRequestFileServiceException(MonitoringDataProvider.RetrieveActivityStatsGetData, exposeMessageToClient: true, isExpected: true, null, "FileTypeNotSupported");
			}
			if (!AnalyticsHelper.IsTenantTypeSupported(HttpContext.Current.Request.Url.Host))
			{
				throw new InvalidRequestFileServiceException(MonitoringDataProvider.RetrieveActivityStatsGetData, exposeMessageToClient: true, isExpected: true, null, "TenantTypeNotSupported");
			}
			string graphId = AnalyticsHelper.GetGraphId(siteId, webId, listId, encodedItemId);
			AnalyticsHelper.UpdateProperties(ref properties, "GroupId", groupId.ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "WebTemplateId", templateId.ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "GraphId", graphId);
			string empty = string.Empty;
			string arg = string.Format(ArbitrationMailboxIdTemplate, siteId, tenantId);
			string path;
			if (isSiteApi)
			{
				path = (FeatureHelper.Instance.IsKilled(FileServiceConstants.ExchangePathToGroupSites, "8/1/2017", "Group site path.") ? string.Format(ExchangeActivityStatsRequestTemplate, arg, graphId) : ((!AnalyticsHelper.IsGroup(templateId, groupId)) ? string.Format(ExchangeActivityStatsRequestTemplate, arg, graphId) : string.Format(ExchangeActivityStatsRequestTemplateForGroup, arg, graphId)));
			}
			else if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseSiteIdTenantIdForMailboxPath, "1/29/2018", "Use SiteId and TenantId for mailbox path."))
			{
				path = ((!AnalyticsHelper.IsGroup(templateId, groupId)) ? string.Format(ExchangeActivityStatsRequestTemplate, arg, graphId) : string.Format(ExchangeActivityStatsRequestTemplateForGroup, arg, graphId));
			}
			else
			{
				path = string.Format(ExchangeActivityStatsRequestTemplate, ownerEmail, graphId);
				empty = ownerEmail;
			}
			string outlookTimeZone = AnalyticsHelper.ExtractMsTimezoneHeader(HttpContext.Current.Request.Headers);
			string queryString = AnalyticsHelper.ExtractAndBuildActivityStatsQueryString(HttpContext.Current.Request, exofacet);
			string responseString = string.Empty;
			bool flag = false;
			try
			{
				responseString = ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.AnalyticsPermissionScope, "7/6/2017", "Analytics permission scope.")) ? AnalyticsHelper.SendHttpRequestToExo(path, queryString, AnalyticsHelper.IsGroup(templateId, groupId) ? "Group.Read.Shared Files.Read.All Group.ReadWrite.All" : "Files.Read.All", outlookTimeZone, empty, NullableEnum.op_Implicit((Enum)(object)val), properties, skipFileSecurityTrimming: true) : AnalyticsHelper.SendHttpRequestToExo(path, queryString, isSiteApi ? "Sites.Read.All" : "Files.Read.All", outlookTimeZone, empty, NullableEnum.op_Implicit((Enum)(object)val), properties, skipFileSecurityTrimming: true));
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
								string text2 = streamReader.ReadToEnd();
								AnalyticsHelper.UpdateProperties(ref properties, "ErrorResponseString", text2);
								if (text2.Contains("RESTAPINotEnabledForBusiness"))
								{
									path = string.Format(ExchangeActivityStatsRequestTemplate, arg, graphId);
									flag2 = true;
								}
								else if (text2.Contains("RESTAPINotEnabledForGroup"))
								{
									path = string.Format(ExchangeActivityStatsRequestTemplateForGroup, arg, graphId);
									flag2 = true;
								}
								if (flag2)
								{
									try
									{
										responseString = AnalyticsHelper.SendHttpRequestToExo(path, queryString, "Group.Read.Shared Files.Read.All Group.ReadWrite.All", outlookTimeZone, empty, NullableEnum.op_Implicit((Enum)(object)val), properties, skipFileSecurityTrimming: true);
										flag3 = true;
									}
									catch (Exception ex2)
									{
										AnalyticsHelper.UpdateProperties(ref properties, "RetryException", ex2.ToString());
										if (timeSpan.TotalSeconds <= 3600.0)
										{
											flag = true;
										}
										if (!flag)
										{
											AnalyticsHelper.UpdateProperties(ref properties, "ResultsPending", flag.ToString());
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
								AnalyticsHelper.UpdateProperties(ref properties, "401_GuestUser", bool.TrueString);
								throw new AccessDeniedFileServiceException(MonitoringDataProvider.RetrieveActivityStatsGetData, exposeMessageToClient: true, isExpected: true, null, "UserTypeNotSupported");
							}
							AnalyticsHelper.UpdateProperties(ref properties, "401_GuestUser", bool.FalseString);
						}
						else if (httpWebResponse.StatusCode == HttpStatusCode.InternalServerError)
						{
							if (FileServiceHelper.IsGuestUser())
							{
								AnalyticsHelper.UpdateProperties(ref properties, "500_GuestUser", bool.TrueString);
								throw new AccessDeniedFileServiceException(MonitoringDataProvider.RetrieveActivityStatsGetData, exposeMessageToClient: true, isExpected: true, null, "UserTypeNotSupported");
							}
							AnalyticsHelper.UpdateProperties(ref properties, "500_GuestUser", bool.FalseString);
						}
					}
					httpWebResponse.Dispose();
				}
				AnalyticsHelper.UpdateProperties(ref properties, "ResultsPending", flag.ToString());
				if (!flag3 && !flag)
				{
					throw;
				}
			}
			if (flag)
			{
				ActivityStat activityStat2 = new ActivityStat();
				activityStat2.IncompleteData = new IncompleteData
				{
					ResultsPending = true
				};
				activityStat = activityStat2;
				ULS.SendTraceTag(35131904u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Analytics : File was just created, analytics data is pending.");
			}
			else
			{
				activityStat = AnalyticsHelper.ParseAnalyticsReturnFromExo(responseString, exofacet);
				AnalyticsHelper.UpdateProperties(ref properties, "ViewCount", activityStat.ViewCount.ToString());
				AnalyticsHelper.UpdateProperties(ref properties, "ViewerCount", activityStat.ViewerCount.ToString());
			}
			((QosEventBase)val2).SetResult((QosErrorType)0, "Success", 0, (string)null);
			return activityStat;
		}
		catch (Exception ex3)
		{
			Exception ex4 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.RetrieveActivityStatsGetData, ex3);
			if (ex4 != null)
			{
				AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex4.ToString());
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
				AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex3.ToString());
				((QosEventBase)val2).SetResult((QosErrorType)2, ex3.GetType().ToString(), 0, (string)null);
			}
			throw;
		}
		finally
		{
			AnalyticsHelper.LogQosEvent((IQosEvent)(object)val2, properties, logToUls: true);
		}
	}
}
