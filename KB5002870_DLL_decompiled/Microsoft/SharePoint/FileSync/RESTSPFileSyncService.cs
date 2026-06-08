using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Web;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class RESTSPFileSyncService : IRESTfulRequestHandler
{
	private static Guid s_DisableOfficeMain3417224Fix = new Guid("6D13F04B-F2CF-44D7-A595-799C775F1A2B");

	private static bool DisableOfficeMain3417224Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3417224Fix, "03/23/2018", "DisableOfficeMain3417224Fix");

	public Stream ProcessRequest(string path, Stream input)
	{
		SyncApiTelemetry syncApiTelemetry = new SyncApiTelemetry();
		try
		{
			using ThreadTracer threadTracer = PerformanceTracing.CreateThreadTracerFromRequestHeaders(HttpContext.Current.Request.Headers);
			using (ComponentTracer.Create(ComponentId.SharePointFileSyncService, "ProcessRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\SkySync\\RestRouting\\SyncNamespace.cs", 51))
			{
				Killswitch.Global.Test();
				Dictionary<UriParameterType, string> uriParameters;
				IEndpoint endpoint = Endpoint.GetEndpoint(out uriParameters);
				SyncRequestContext syncRequestContext = new SyncRequestContext(uriParameters, input, (SPContext.Current != null) ? SPContext.Current.Web : null, threadTracer);
				syncRequestContext.ApiTelemetry = syncApiTelemetry;
				syncRequestContext.ApiTelemetry.AddRequestInfo(endpoint.EndpointType, syncRequestContext);
				return endpoint.ProcessRequest(syncRequestContext);
			}
		}
		catch (ClientSyncNotImplementedException ex)
		{
			ULS.SendTraceTag(4031388u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotImplemented, ex.GetType().Name, ex, ex.SyncError);
		}
		catch (ClientSyncResoureNotFoundException ex2)
		{
			ULS.SendTraceTag(4031389u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex2);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotFound, ex2.GetType().Name, ex2, ex2.SyncError);
		}
		catch (ClientSyncMethodNotAllowedException ex3)
		{
			ULS.SendTraceTag(4985608u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex3);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.MethodNotAllowed, ex3.GetType().Name, ex3, ex3.SyncError);
		}
		catch (ClientSyncNotAcceptableException ex4)
		{
			ULS.SendTraceTag(4485519u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex4);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotAcceptable, ex4.GetType().Name, ex4, ex4.SyncError);
		}
		catch (ClientSyncBadRequestException ex5)
		{
			ULS.SendTraceTag(4317632u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex5);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex5.GetType().Name, ex5, ex5.SyncError);
		}
		catch (SyncResourceNotFoundException ex6)
		{
			ULS.SendTraceTag(4985609u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex6);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotFound, ex6.GetType().Name, ex6, ex6.SyncError);
		}
		catch (SyncNotSupportedException ex7)
		{
			ULS.SendTraceTag(4985610u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex7);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex7.GetType().Name, ex7, ex7.SyncError);
		}
		catch (SyncNotConfiguredException ex8)
		{
			ULS.SendTraceTag(5269276u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex8);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotImplemented, ex8.GetType().Name, ex8, ex8.SyncError);
		}
		catch (SyncInvalidResourceTypeException ex9)
		{
			ULS.SendTraceTag(4985612u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex9);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex9.GetType().Name, ex9, ex9.SyncError);
		}
		catch (SyncBadRequestException ex10)
		{
			ULS.SendTraceTag(4985613u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex10);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex10.GetType().Name, ex10, ex10.SyncError);
		}
		catch (SyncResourceAlreadyExistsException ex11)
		{
			ULS.SendTraceTag(4985614u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex11);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.Conflict, ex11.GetType().Name, ex11, ex11.SyncError);
		}
		catch (SyncDriveNotAvailableException ex12)
		{
			ULS.SendTraceTag(4031390u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex12);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotFound, ex12.GetType().Name, ex12, ex12.SyncError);
		}
		catch (SyncPreconditionFailedException ex13)
		{
			ULS.SendTraceTag(6431233u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex13);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.PreconditionFailed, ex13.GetType().Name, ex13, ex13.SyncError);
		}
		catch (SyncUnableToProcessQueryResultsException ex14)
		{
			ULS.SendTraceTag(5608785u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex14);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex14.GetType().Name, ex14, ex14.SyncError);
		}
		catch (ScopeDoesNotExistException ex15)
		{
			ULS.SendTraceTag(20833817u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex15);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotFound, ex15.GetType().Name, ex15, ex15.SyncError);
		}
		catch (ServiceUnavailableException ex16)
		{
			ULS.SendTraceTag(36491875u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex16);
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("Retry-After", "60");
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.ServiceUnavailable, ex16.GetType().Name, ex16, ex16.SyncError, nameValueCollection);
		}
		catch (SyncServerException ex17)
		{
			int syncError = ex17.SyncError;
			ULSTraceLevel level = ((syncError != 3026 && syncError != 3029) ? ULSTraceLevel.Unexpected : ULSTraceLevel.Monitorable);
			ULS.SendTraceTag(6054360u, ULSCat.msoulscat_WSS_SkySync, level, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex17);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.InternalServerError, ex17.GetType().Name, ex17, ex17.SyncError);
		}
		catch (SyncException ex18)
		{
			ULS.SendTraceTag(4031392u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex18);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.InternalServerError, ex18.GetType().Name, ex18, ex18.SyncError);
		}
		catch (SqlException ex19)
		{
			ULS.SendTraceTag(6150175u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex19);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.InternalServerError, ex19.GetType().Name, ex19, 3029);
		}
		catch (UnauthorizedAccessException ex20)
		{
			HttpStatusCode statusCode = (DisableOfficeMain3417224Fix ? HttpStatusCode.InternalServerError : HttpStatusCode.Unauthorized);
			ULS.SendTraceTag(36717260u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex20);
			return ProcessRequestException(syncApiTelemetry, statusCode, ex20.GetType().Name, ex20);
		}
		catch (Exception ex21)
		{
			ULS.SendTraceTag(4031393u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", ex21);
			return ProcessRequestException(syncApiTelemetry, HttpStatusCode.InternalServerError, ex21.GetType().Name, ex21);
		}
		finally
		{
			if (syncApiTelemetry != null)
			{
				syncApiTelemetry.WriteDataPointToLog();
				if (!SPUtility.DisableRequestUsageFileSyncLog)
				{
					syncApiTelemetry.WriteDataPointToHttpContext();
				}
			}
		}
	}

	private static Stream ProcessRequestException(SyncApiTelemetry ApiTelemetry, HttpStatusCode statusCode, string ExceptionName = null, Exception exception = null, int syncError = 0, NameValueCollection responseHeaders = null)
	{
		ApiTelemetry.AddException(ExceptionName, syncError, statusCode);
		if (syncError != 0)
		{
			if (responseHeaders == null)
			{
				responseHeaders = new NameValueCollection();
			}
			responseHeaders.Add("X-SyncError", SyncUtils.ToString(syncError));
			AddXClientErrorCode(syncError, responseHeaders);
		}
		RequestProcessor requestProcessor = new RequestProcessor(statusCode, responseHeaders, null);
		SyncResponseContext syncResponseContext = requestProcessor.ProcessRequest(null);
		ApiTelemetry.AddResponseInfo(syncResponseContext);
		syncResponseContext.ApiTelemetry = ApiTelemetry;
		return OutgoingResponseHandler.HandleOutgoingResponse(syncResponseContext);
	}

	private static void AddXClientErrorCode(int syncError, NameValueCollection headers)
	{
		if (headers != null)
		{
			string xClientErrorCode = SyncErrorCodeToXClientErrorCodeMapping.GetXClientErrorCode(syncError);
			if (!string.IsNullOrEmpty(xClientErrorCode))
			{
				headers.Add("X-ClientErrorCode", xClientErrorCode);
			}
		}
	}
}
