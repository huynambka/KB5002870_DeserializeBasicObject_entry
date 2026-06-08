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

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033EA RID: 13290
	internal class RESTSPFileSyncService : IRESTfulRequestHandler
	{
		// Token: 0x0601F0C0 RID: 127168 RVA: 0x00AB0670 File Offset: 0x00AAE870
		public Stream ProcessRequest(string path, Stream input)
		{
			SyncApiTelemetry syncApiTelemetry = new SyncApiTelemetry();
			Stream stream2;
			try
			{
				using (ThreadTracer threadTracer = PerformanceTracing.CreateThreadTracerFromRequestHeaders(HttpContext.Current.Request.Headers))
				{
					using (ComponentTracer.Create(ComponentId.SharePointFileSyncService, "ProcessRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\SkySync\\RestRouting\\SyncNamespace.cs", 51))
					{
						Killswitch.Global.Test();
						Dictionary<UriParameterType, string> dictionary;
						IEndpoint endpoint = Endpoint.GetEndpoint(out dictionary);
						SyncRequestContext syncRequestContext = new SyncRequestContext(dictionary, input, (SPContext.Current != null) ? SPContext.Current.Web : null, threadTracer);
						syncRequestContext.ApiTelemetry = syncApiTelemetry;
						syncRequestContext.ApiTelemetry.AddRequestInfo(endpoint.EndpointType, syncRequestContext);
						Stream stream = endpoint.ProcessRequest(syncRequestContext);
						stream2 = stream;
					}
				}
			}
			catch (ClientSyncNotImplementedException ex)
			{
				ULS.SendTraceTag(4031388U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotImplemented, ex.GetType().Name, ex, ex.SyncError, null);
			}
			catch (ClientSyncResoureNotFoundException ex2)
			{
				ULS.SendTraceTag(4031389U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex2 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotFound, ex2.GetType().Name, ex2, ex2.SyncError, null);
			}
			catch (ClientSyncMethodNotAllowedException ex3)
			{
				ULS.SendTraceTag(4985608U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex3 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.MethodNotAllowed, ex3.GetType().Name, ex3, ex3.SyncError, null);
			}
			catch (ClientSyncNotAcceptableException ex4)
			{
				ULS.SendTraceTag(4485519U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex4 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotAcceptable, ex4.GetType().Name, ex4, ex4.SyncError, null);
			}
			catch (ClientSyncBadRequestException ex5)
			{
				ULS.SendTraceTag(4317632U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex5 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex5.GetType().Name, ex5, ex5.SyncError, null);
			}
			catch (SyncResourceNotFoundException ex6)
			{
				ULS.SendTraceTag(4985609U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex6 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotFound, ex6.GetType().Name, ex6, ex6.SyncError, null);
			}
			catch (SyncNotSupportedException ex7)
			{
				ULS.SendTraceTag(4985610U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex7 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex7.GetType().Name, ex7, ex7.SyncError, null);
			}
			catch (SyncNotConfiguredException ex8)
			{
				ULS.SendTraceTag(5269276U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex8 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotImplemented, ex8.GetType().Name, ex8, ex8.SyncError, null);
			}
			catch (SyncInvalidResourceTypeException ex9)
			{
				ULS.SendTraceTag(4985612U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex9 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex9.GetType().Name, ex9, ex9.SyncError, null);
			}
			catch (SyncBadRequestException ex10)
			{
				ULS.SendTraceTag(4985613U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex10 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex10.GetType().Name, ex10, ex10.SyncError, null);
			}
			catch (SyncResourceAlreadyExistsException ex11)
			{
				ULS.SendTraceTag(4985614U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex11 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.Conflict, ex11.GetType().Name, ex11, ex11.SyncError, null);
			}
			catch (SyncDriveNotAvailableException ex12)
			{
				ULS.SendTraceTag(4031390U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex12 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotFound, ex12.GetType().Name, ex12, ex12.SyncError, null);
			}
			catch (SyncPreconditionFailedException ex13)
			{
				ULS.SendTraceTag(6431233U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex13 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.PreconditionFailed, ex13.GetType().Name, ex13, ex13.SyncError, null);
			}
			catch (SyncUnableToProcessQueryResultsException ex14)
			{
				ULS.SendTraceTag(5608785U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex14 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.BadRequest, ex14.GetType().Name, ex14, ex14.SyncError, null);
			}
			catch (ScopeDoesNotExistException ex15)
			{
				ULS.SendTraceTag(20833817U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex15 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.NotFound, ex15.GetType().Name, ex15, ex15.SyncError, null);
			}
			catch (ServiceUnavailableException ex16)
			{
				ULS.SendTraceTag(36491875U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex16 });
				NameValueCollection nameValueCollection = new NameValueCollection();
				nameValueCollection.Add("Retry-After", "60");
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.ServiceUnavailable, ex16.GetType().Name, ex16, ex16.SyncError, nameValueCollection);
			}
			catch (SyncServerException ex17)
			{
				int syncError = ex17.SyncError;
				ULSTraceLevel ulstraceLevel;
				if (syncError == 3026 || syncError == 3029)
				{
					ulstraceLevel = ULSTraceLevel.Monitorable;
				}
				else
				{
					ulstraceLevel = ULSTraceLevel.Unexpected;
				}
				ULS.SendTraceTag(6054360U, ULSCat.msoulscat_WSS_SkySync, ulstraceLevel, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex17 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.InternalServerError, ex17.GetType().Name, ex17, ex17.SyncError, null);
			}
			catch (SyncException ex18)
			{
				ULS.SendTraceTag(4031392U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex18 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.InternalServerError, ex18.GetType().Name, ex18, ex18.SyncError, null);
			}
			catch (SqlException ex19)
			{
				ULS.SendTraceTag(6150175U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex19 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.InternalServerError, ex19.GetType().Name, ex19, 3029, null);
			}
			catch (UnauthorizedAccessException ex20)
			{
				HttpStatusCode httpStatusCode = (RESTSPFileSyncService.DisableOfficeMain3417224Fix ? HttpStatusCode.InternalServerError : HttpStatusCode.Unauthorized);
				ULS.SendTraceTag(36717260U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex20 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, httpStatusCode, ex20.GetType().Name, ex20, 0, null);
			}
			catch (Exception ex21)
			{
				ULS.SendTraceTag(4031393U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "RESTSPFileSyncService.ProcessRequest: Exception happened {0}.", new object[] { ex21 });
				stream2 = RESTSPFileSyncService.ProcessRequestException(syncApiTelemetry, HttpStatusCode.InternalServerError, ex21.GetType().Name, ex21, 0, null);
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
			return stream2;
		}

		// Token: 0x1700A014 RID: 40980
		// (get) Token: 0x0601F0C1 RID: 127169 RVA: 0x00AB1050 File Offset: 0x00AAF250
		private static bool DisableOfficeMain3417224Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(RESTSPFileSyncService.s_DisableOfficeMain3417224Fix, "03/23/2018", "DisableOfficeMain3417224Fix");
			}
		}

		// Token: 0x0601F0C2 RID: 127170 RVA: 0x00AB1068 File Offset: 0x00AAF268
		private static Stream ProcessRequestException(SyncApiTelemetry ApiTelemetry, HttpStatusCode statusCode, string ExceptionName = null, Exception exception = null, int syncError = 0, NameValueCollection responseHeaders = null)
		{
			ApiTelemetry.AddException(ExceptionName, syncError, statusCode);
			if (syncError != 0)
			{
				if (responseHeaders == null)
				{
					responseHeaders = new NameValueCollection();
				}
				responseHeaders.Add("X-SyncError", SyncUtils.ToString(syncError, "D"));
				RESTSPFileSyncService.AddXClientErrorCode(syncError, responseHeaders);
			}
			Microsoft.SharePoint.FileSync.RequestProcessor requestProcessor = new Microsoft.SharePoint.FileSync.RequestProcessor(statusCode, responseHeaders, null);
			SyncResponseContext syncResponseContext = requestProcessor.ProcessRequest(null);
			ApiTelemetry.AddResponseInfo(syncResponseContext);
			syncResponseContext.ApiTelemetry = ApiTelemetry;
			return OutgoingResponseHandler.HandleOutgoingResponse(syncResponseContext);
		}

		// Token: 0x0601F0C3 RID: 127171 RVA: 0x00AB10D8 File Offset: 0x00AAF2D8
		private static void AddXClientErrorCode(int syncError, NameValueCollection headers)
		{
			if (headers != null)
			{
				string xclientErrorCode = SyncErrorCodeToXClientErrorCodeMapping.GetXClientErrorCode(syncError);
				if (!string.IsNullOrEmpty(xclientErrorCode))
				{
					headers.Add("X-ClientErrorCode", xclientErrorCode);
				}
			}
		}

		// Token: 0x040199B2 RID: 104882
		private static Guid s_DisableOfficeMain3417224Fix = new Guid("6D13F04B-F2CF-44D7-A595-799C775F1A2B");
	}
}
