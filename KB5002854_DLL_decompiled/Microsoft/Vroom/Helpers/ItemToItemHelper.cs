using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal static class ItemToItemHelper
{
	private const string PromotedStateFieldName = "PromotedState";

	private static string UserAgent = "SPO VroomItemToItem 21";

	internal static async Task<string> SendHttpRequestToExo(string requestMethod, string requestBody, string requestContentType, string path, string queryString, ICredentials credentials, string outlookTimeZone, string xAnchorMailbox, string preferHeaderValue, string mailboxMapperCacheKey, NullableEnum parentOperation, Dictionary<string, object> properties, TaskManagerErrorData errorData)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		string responseString = string.Empty;
		HttpWebRequest request = null;
		Stopwatch sw = new Stopwatch();
		OutgoingRequestQosEvent monitor = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)48), NullableEnum.op_Implicit((Enum)(object)(SPScenarioId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), parentOperation, NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		OutgoingRequestQosEvent authMonitor = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)34), NullableEnum.op_Implicit((Enum)(object)(SPScenarioId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), parentOperation, NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
		AnalyticsHelper.UpdateProperties(ref properties, "RequestMethod", requestMethod);
		AnalyticsHelper.UpdateProperties(ref properties, "RequestContentType", requestContentType);
		AnalyticsHelper.UpdateProperties(ref properties, "Path", path);
		AnalyticsHelper.UpdateProperties(ref properties, "Query", queryString);
		AnalyticsHelper.UpdateProperties(ref properties, "timezone", outlookTimeZone);
		AnalyticsHelper.UpdateProperties(ref properties, "PreferHeaderValue", preferHeaderValue);
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				if (credentials == null)
				{
					((QosEventBase)monitor).SetResult((QosErrorType)2, "NullCredentials", 0, (string)null);
					ULS.SendTraceTag(36573330u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Credentials were null.");
					return responseString;
				}
				string scenariotag = AnalyticsHelper.GenerateScenarioTag(parentOperation);
				AnalyticsHelper.UpdateProperties(ref properties, "scenarioTag", scenariotag);
				if (!Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.XAnchorMailboxKillSwitch, "12/7/2017", "Set xAnchorMailbox to be empty if kill switch is off."))
				{
					xAnchorMailbox = string.Empty;
				}
				AnalyticsHelper.UpdateProperties(ref properties, "XAnchorMailbox", xAnchorMailbox);
				request = GenerateHttpWebRequest(requestMethod, requestBody, requestContentType, path, queryString, outlookTimeZone, UserAgent, xAnchorMailbox, credentials, preferHeaderValue, scenariotag);
				sw.Start();
				responseString = await GetHttpWebResponse(request, mailboxMapperCacheKey, properties);
				sw.Stop();
				if (string.IsNullOrEmpty(responseString))
				{
					ULS.SendTraceTag(36573331u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Response String was empty");
					((QosEventBase)monitor).SetResult((QosErrorType)2, "ResponseStringEmpty", 0, (string)null);
				}
				else
				{
					((QosEventBase)monitor).SetResult((QosErrorType)0, HttpStatusCode.OK.ToString(), 0, (string)null);
				}
			}
			catch (WebException ex)
			{
				sw.Stop();
				string text = string.Empty;
				if (ex.Response != null && ex.Response.Headers.AllKeys.Contains("request-id"))
				{
					text = ex.Response.Headers["request-id"];
					AnalyticsHelper.UpdateProperties(ref properties, "request-id", text);
				}
				ULS.SendTraceTag(36573332u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::WebException : {0} : request-id {1}", new object[2]
				{
					ex.ToString(),
					text
				});
				if (ex.Status == WebExceptionStatus.ProtocolError)
				{
					if (ex.Response is HttpWebResponse httpWebResponse)
					{
						errorData.ErrorCode = string.Concat(ex.GetType(), "_", httpWebResponse.StatusCode);
						((QosEventBase)monitor).SetResult((QosErrorType)2, httpWebResponse.StatusCode.ToString(), 0, (string)null);
					}
					else
					{
						errorData.ErrorCode = string.Concat(ex.GetType(), "_", ex.Status);
						((QosEventBase)monitor).SetResult((QosErrorType)2, "ProtocolError", 0, (string)null);
					}
				}
				else if (ex.Status == WebExceptionStatus.Timeout)
				{
					errorData.ErrorCode = string.Concat(ex.GetType(), "_Timeout");
					((QosEventBase)monitor).SetResult((QosErrorType)2, "Timeout", 0, (string)null);
				}
				else
				{
					errorData.ErrorCode = string.Concat(ex.GetType(), "_", ex.Status);
					((QosEventBase)monitor).SetResult((QosErrorType)2, "WebException", 0, (string)null);
					ULS.SendTraceTag(36573333u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::WebException : {0}, exo request id : {1}", new object[2]
					{
						ex.ToString(),
						text
					});
				}
				throw;
			}
			catch (Exception ex2)
			{
				sw.Stop();
				AnalyticsHelper.UpdateProperties(ref properties, "Exception", ex2.ToString());
				((QosEventBase)monitor).SetResult((QosErrorType)2, "GeneralException", 0, (string)null);
				ULS.SendTraceTag(36573334u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SendHttpRequestToExo::Exception getting HttpWebResponse : {0}", new object[1] { ex2.ToString() });
				throw;
			}
		}
		finally
		{
			int num2 = (int)sw.ElapsedMilliseconds;
			int result = 0;
			bool flag = false;
			if (!Selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.ExtractAuthHeaderFromRequestKillSwitch, "9/26/2017", "Extract Latency headers for Auth from Request"))
			{
				if (request != null)
				{
					if (request.Headers.AllKeys.Contains("Auth-Token-Time") && request.Headers["Auth-Token-Time"] != null)
					{
						if (int.TryParse(request.Headers["Auth-Token-Time"], out result))
						{
							if (result < 0)
							{
								AnalyticsHelper.UpdateProperties(ref properties, "NegativeLatencyRetrieved", result.ToString());
								((QosEventBase)authMonitor).SetResult((QosErrorType)2, "NegativeLatencyRetrieved", 0, (string)null);
								flag = true;
								result = 0;
							}
						}
						else
						{
							((QosEventBase)authMonitor).SetResult((QosErrorType)2, "FailedLatencyRetrieve", 0, (string)null);
						}
					}
					else
					{
						((QosEventBase)authMonitor).SetResult((QosErrorType)2, "MissingHeader", 0, (string)null);
					}
				}
				else
				{
					((QosEventBase)authMonitor).SetResult((QosErrorType)2, "NullHttpRequest", 0, (string)null);
				}
			}
			else
			{
				((QosEventBase)authMonitor).SetResult((QosErrorType)1, "KillSwitchActivated", 0, (string)null);
			}
			((QosEventBase)authMonitor).LatencyMs = result;
			int num3 = num2 - result;
			if (num3 >= 0)
			{
				if (!flag)
				{
					((QosEventBase)authMonitor).SetResult((QosErrorType)0, "Success", 0, (string)null);
				}
				((QosEventBase)monitor).LatencyMs = num3;
			}
			else
			{
				AnalyticsHelper.UpdateProperties(ref properties, "NegativeAdjustedLatency", num3.ToString());
				((QosEventBase)authMonitor).SetResult((QosErrorType)2, "NegativeAdjustedLatency", 0, (string)null);
				((QosEventBase)monitor).LatencyMs = num2;
			}
			AnalyticsHelper.LogQosEvent((IQosEvent)(object)monitor, properties);
			AnalyticsHelper.LogQosEvent((IQosEvent)(object)authMonitor, properties);
		}
		return responseString;
	}

	internal static HttpWebRequest GenerateHttpWebRequest(string requestMethod, string requestBody, string requestContentType, string path, string queryString, string outlookTimeZone, string userAgent, string xAnchorMailbox, ICredentials credentials, string preferHeaderValue, string scenarioTag)
	{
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
		httpWebRequest.Method = requestMethod;
		httpWebRequest.ContentType = requestContentType;
		httpWebRequest.UserAgent = userAgent;
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		httpWebRequest.AllowAutoRedirect = false;
		httpWebRequest.Proxy = null;
		if (!string.IsNullOrEmpty(outlookTimeZone))
		{
			preferHeaderValue = preferHeaderValue + ",outlook.timezone=\"" + outlookTimeZone + "\"";
		}
		httpWebRequest.Headers.Add("Prefer", preferHeaderValue);
		if (!string.IsNullOrEmpty(scenarioTag))
		{
			httpWebRequest.Headers.Add("scenarioTag", scenarioTag);
		}
		httpWebRequest.Headers["client-request-id"] = ULS.CorrelationGetVisibleID().ToString();
		if (Selma.Get<IFeatureHelper>().IsEnabled(ExpFeatureId.VroomServerCertificateValidationCallback))
		{
			httpWebRequest.ServerCertificateValidationCallback = delegate
			{
				ULS.SendTraceTag(36573335u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "ServerCertificateValidationCallback bypass");
				return true;
			};
		}
		ULS.SendTraceTag(36573336u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exchange REST Uri : {0}", new object[1] { uriBuilder2.Uri });
		if (requestBody != null)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(requestBody);
			httpWebRequest.ContentLength = bytes.Length;
			Stream requestStream = httpWebRequest.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Close();
		}
		return httpWebRequest;
	}

	public static async Task<string> GetHttpWebResponse(HttpWebRequest request, string mailboxMapperCacheKey, Dictionary<string, object> properties)
	{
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
		int availableWorkerThreads = 0;
		int completionPortThreads = 0;
		ThreadPool.GetAvailableThreads(out availableWorkerThreads, out completionPortThreads);
		if (completionPortThreads > 200 && availableWorkerThreads > 200)
		{
			request.ServicePoint.ConnectionLimit = 100;
		}
		AnalyticsHelper.LogServicePointInfo(request);
		int requestRedirectsPerformed = 0;
		bool isRedirectRequired = false;
		do
		{
			HttpWebResponse httpWebResponse = (await request.GetResponseAsync()) as HttpWebResponse;
			using HttpWebResponse response = httpWebResponse;
			ULS.SendTraceTag(36573337u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetHttpWebResponse : Get Response Completed");
			AnalyticsHelper.LogServicePointInfo(request);
			if (response != null && AnalyticsHelper.IsRedirect(response.StatusCode))
			{
				IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)43), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)3), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)4), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), ULS.CorrelationGetVisibleID());
				requestRedirectsPerformed++;
				if (requestRedirectsPerformed > 5)
				{
					((QosEventBase)val).SetResult((QosErrorType)2, "MaximumAllowedRedirectionsReached", 0, (string)null);
					throw FluentExtensions.ExposeMessageToPublic<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "MaximumAllowedRedirectionsReached"));
				}
				if (AnalyticsHelper.IsScaleOutResponse(response))
				{
					AnalyticsHelper.UpdateMailboxMapperCache(response, mailboxMapperCacheKey);
				}
				request = AnalyticsHelper.CreateHttpWebRequestCopy(new Uri(response.GetLocation()), request);
				((QosEventBase)val).SetResult((QosErrorType)0, request.RequestUri.ToString(), 0, (string)null);
				isRedirectRequired = true;
			}
			if (isRedirectRequired || response == null)
			{
				continue;
			}
			using Stream stream = response.GetResponseStream();
			string text = ((response.Headers["request-id"] == null) ? string.Empty : response.Headers["request-id"].ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "request-id", text);
			string text2 = ((response.Headers["Preference-Applied"] == null) ? string.Empty : response.Headers["Preference-Applied"].ToString());
			AnalyticsHelper.UpdateProperties(ref properties, "Preference-Applied", text2);
			ULS.SendTraceTag(36573338u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, $"GetHttpWebResponse : Get Response Stream Completed, exo request id: {text}, Preference-Applied: {text2}");
			if (stream != null)
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					return streamReader.ReadToEnd();
				}
			}
		}
		while (isRedirectRequired);
		return string.Empty;
	}

	internal static string GetFileExtension(string fileName)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			return string.Empty;
		}
		string extension = Path.GetExtension(fileName);
		if (extension.Length > 0)
		{
			return extension.Substring(1, extension.Length - 1).ToLowerInvariant();
		}
		return string.Empty;
	}

	internal static int GetPromotedState(ISPListItem listItem)
	{
		int result = 0;
		if (listItem != null)
		{
			try
			{
				if (listItem["PromotedState"] != null)
				{
					int.TryParse(listItem["PromotedState"].ToString(), out result);
				}
			}
			catch (ArgumentException)
			{
			}
		}
		return result;
	}

	internal static string GetSpoDriveIdFromGraphId(string graphId, TaskManagerErrorData errorData)
	{
		if (graphId == null)
		{
			return null;
		}
		try
		{
			string[] array = graphId.Split('_');
			if (array.Length == 3)
			{
				string text = array[1];
				string text2 = SPHttpUtility.Base64UrlDecode(text);
				string[] array2 = text2.Split(',');
				if (array2.Length == 3 && Guid.TryParse(array2[0], out var result) && Guid.TryParse(array2[1], out var result2) && Guid.TryParse(array2[2], out var result3))
				{
					return DriveIdHelper.Encode(result, result2, result3);
				}
			}
		}
		catch (Exception ex)
		{
			string input = $"Exception while converting GraphId to SPO DriveId: {ex.ToString()}";
			errorData.AppendToErrorInfo(input);
		}
		return null;
	}

	internal static string GetDriveType(string contentClass)
	{
		switch (contentClass)
		{
		case "STS_ListItem_MySiteDocumentLibrary":
		case "STS_ListItem_DocumentLibrary":
			return "documentLibrary";
		case "STS_ListItem_WebPageLibrary":
			return "webPageLibrary";
		default:
			return null;
		}
	}

	public static Exception TranslateExceptionToVroomException(Exception e, ErrorType errorType = (ErrorType)1)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		Dictionary<string, object> properties = new Dictionary<string, object>();
		if (AnalyticsHelper.IsGuestUser(ref properties))
		{
			return (Exception)(object)FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, "UserTypeNotSupported")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(36964449u));
		}
		return AnalyticsHelper.TranslateToVroomException(e, errorType);
	}

	internal static void LogQosEvent(IncomingRequestQosEvent monitor, QosErrorType qosErrorType, string errorCode, string errorInfo = null)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (monitor != null)
		{
			try
			{
				((QosEventBase)monitor).SetResult(qosErrorType, errorCode, 0, errorInfo);
				SPLogger.LogEvent((object)monitor, (SPLogLevel)4, "LogQosEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\Vroom\\src\\Helpers\\ItemToItem\\ItemToItemHelper.cs", 625);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36778392u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, ex.Message);
				return;
			}
		}
		ULS.SendTraceTag(36778393u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "monitor is null, skipping logging");
	}
}
