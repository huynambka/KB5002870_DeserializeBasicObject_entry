using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.ApplicationServer.Caching;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class StsPropertiesRequestProcessor : RequestExecutor
{
	private SPFile m_spFile;

	public SPFile SpFile
	{
		get
		{
			return m_spFile;
		}
		set
		{
			m_spFile = value;
		}
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.Properties;
	}

	protected override void OnExecuteRequest(Request request)
	{
		try
		{
			if (request is PropertyGetRequest)
			{
				HandleGetRequest((PropertyGetRequest)request);
				return;
			}
			if (request is PropertyEnumerateRequest)
			{
				HandleEnumerateRequest((PropertyEnumerateRequest)request);
				return;
			}
			if (request is GetPriorPerformanceTraceRequest)
			{
				HandleGetPriorPerformanceTraceRequest((GetPriorPerformanceTraceRequest)request);
				return;
			}
			throw new ErrorException(new Error(ErrorValue.RequestNotSupported));
		}
		catch (SPException ex)
		{
			throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex.ErrorCode, ex.Message));
		}
		catch (Exception ex2)
		{
			throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex2.HResult, ex2.Message));
		}
	}

	private void HandleGetRequest(PropertyGetRequest getRequest)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleGetRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\PropertiesRequestProcessor.cs", 63))
		{
			using (new SPMonitoredScope("StsPropertiesRequestProcessor: HandleGetRequest", 15000u, new SPSqlQueryCounter()))
			{
				getRequest.Output = new PropertyGetRequest.OutputType
				{
					Values = new Dictionary<string, string>()
				};
				long accessTokenTtl = 0L;
				string querySignature = null;
				foreach (string propertyId in getRequest.Input.PropertyIds)
				{
					if (SPGlobal.IsSPO || SPFarm.CheckFlag((ServerDebugFlags)25037))
					{
						switch (propertyId)
						{
						case "RealtimeTypingEndpointUrl":
							getRequest.Output.Values[propertyId] = GetRealtimeChannelUrl();
							break;
						case "DocumentAccessToken":
							if (querySignature == null)
							{
								GetQuerySignature(out querySignature, out accessTokenTtl);
							}
							getRequest.Output.Values[propertyId] = querySignature;
							break;
						case "DocumentAccessTokenTtl":
							if (querySignature == null)
							{
								GetQuerySignature(out querySignature, out accessTokenTtl);
							}
							getRequest.Output.Values[propertyId] = accessTokenTtl.ToString(CultureInfo.InvariantCulture);
							break;
						case "DocumentChatEndpointUrl":
							getRequest.Output.Values[propertyId] = GetDocumentChatUrl();
							break;
						}
					}
					if (SPGlobal.IsSPO || SPFarm.CheckFlag((ServerDebugFlags)25073))
					{
						switch (propertyId)
						{
						case "OfficeCollaborationServiceEndpointUrl":
							getRequest.Output.Values[propertyId] = GetOfficeCollaborationServiceUrl();
							break;
						case "WopiSrc":
							getRequest.Output.Values[propertyId] = GetWopiSrc();
							break;
						case "WopiAccessToken":
							getRequest.Output.Values[propertyId] = GetAccessToken();
							break;
						}
					}
				}
				getRequest.SetCompletedSuccessfully();
			}
		}
	}

	private void HandleGetPriorPerformanceTraceRequest(GetPriorPerformanceTraceRequest request)
	{
		using (new SPMonitoredScope("StsPropertiesRequestProcessor: HandleGetPriorPerformanceTraceRequest", 15000u, new SPSqlQueryCounter()))
		{
			PerformanceTrace performanceTrace = null;
			Error error;
			try
			{
				CobaltVelocityCaches.PerformanceTraceCache performanceTraceCache = CobaltVelocityCaches.PerformanceTraceCache.Create();
				performanceTrace = performanceTraceCache.Get(request.Input.Key, out error);
			}
			catch (Exception ex)
			{
				if (!(ex is SPDistributedCacheException) && !(ex is DataCacheException))
				{
					throw;
				}
				error = new Error(ErrorValue.HostCacheFailure, $"{ex.GetType()}: {ex.Message}");
			}
			if (performanceTrace == null)
			{
				request.SetCompletedWithError(error);
				return;
			}
			request.EnsureOutputObject();
			request.Output.PerformanceTrace = performanceTrace;
			request.SetCompletedSuccessfully();
		}
	}

	private string GetRealtimeChannelUrl()
	{
		string extension = Path.GetExtension(m_spFile.Name);
		WopiAction wopiAction = SPWOPIHost.GetWopiAction(extension, string.Empty, SPWOPIAction.RealTimeService);
		if (wopiAction == WopiAction.View)
		{
			ULS.SendTraceTag(17364485u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No WOPI action found for RTC");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
		ActionEntry actionEntry = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindUniqueActionEntry(SPWOPIHost.GetWOPIZone(), wopiAction, extension, ""));
		if (actionEntry == null)
		{
			ULS.SendTraceTag(17364486u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No action entry found for RTC");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
		return actionEntry.UrlSrc;
	}

	private string GetOfficeCollaborationServiceUrl()
	{
		string extension = Path.GetExtension(m_spFile.Name);
		WopiAction wopiAction = SPWOPIHost.GetWopiAction(extension, string.Empty, SPWOPIAction.Collab);
		if (wopiAction == WopiAction.View)
		{
			ULS.SendTraceTag(19736785u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No WOPI action found for OCS");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
		ActionEntry actionEntry = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindUniqueActionEntry(SPWOPIHost.GetWOPIZone(), wopiAction, extension, ""));
		if (actionEntry == null)
		{
			ULS.SendTraceTag(19736786u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No action entry found for OCS");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
		return actionEntry.UrlSrc;
	}

	private string GetDocumentChatUrl()
	{
		string extension = Path.GetExtension(m_spFile.Name);
		WopiAction wopiAction = SPWOPIHost.GetWopiAction(extension, string.Empty, SPWOPIAction.DocumentChat);
		if (wopiAction == WopiAction.View)
		{
			ULS.SendTraceTag(20228052u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No WOPI action found for DocumentChat");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
		ActionEntry actionEntry = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindUniqueActionEntry(SPWOPIHost.GetWOPIZone(), wopiAction, extension, ""));
		if (actionEntry == null)
		{
			ULS.SendTraceTag(20228053u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "No action entry found for RTC");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
		return actionEntry.UrlSrc;
	}

	private string GetWopiSrc()
	{
		try
		{
			return SPWOPIHost.GetWopiSrc(m_spFile);
		}
		catch (NotSupportedException)
		{
			ULS.SendTraceTag(19961420u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Failed to get wopi source");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
	}

	private string GetAccessToken()
	{
		try
		{
			return SPWOPIHost.GetAccessToken(m_spFile);
		}
		catch (NotSupportedException)
		{
			ULS.SendTraceTag(19961421u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Failed to get access token");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
	}

	private void GetQuerySignature(out string querySignature, out long accessTokenTtl)
	{
		try
		{
			SPWOPIHost.GetQuerySignature(m_spFile, out querySignature, out accessTokenTtl);
		}
		catch (NotSupportedException)
		{
			ULS.SendTraceTag(17364487u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Failed to generate QuerySignature");
			throw new ErrorException(ErrorValue.PropertyNotFound);
		}
	}

	private void HandleEnumerateRequest(PropertyEnumerateRequest enumerateRequest)
	{
		throw new ErrorException(new Error(ErrorValue.RequestNotSupported));
	}
}
