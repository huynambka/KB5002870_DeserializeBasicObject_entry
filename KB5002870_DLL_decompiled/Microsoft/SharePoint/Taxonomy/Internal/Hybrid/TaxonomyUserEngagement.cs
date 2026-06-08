using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Taxonomy.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

internal static class TaxonomyUserEngagement
{
	private const int MaxJsonCharLength = 3072;

	private const string RequestIdHeaderName = "request-id";

	[ThreadStatic]
	private static ManagedWsaClient client;

	[ThreadStatic]
	private static SPServiceContext serviceContext;

	internal static ManagedWsaClient Client
	{
		private get
		{
			if (client == null)
			{
				SPFarm local = SPFarm.Local;
				CommonUtilities.ConfirmNotNull(local, "farm");
				TaxonomyGroupsReplicationTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions).GetValue<TaxonomyGroupsReplicationTimerJobDefinition>("Taxonomy Groups Replication");
				CommonUtilities.ConfirmNotNull(value, "job");
				Uri remoteSiteUrl = value.RemoteSiteUrl;
				CommonUtilities.ConfirmNotNull(remoteSiteUrl, "remoteSiteUrl");
				CommonUtilities.ConfirmNotNullOrEmpty(remoteSiteUrl.AbsoluteUri, "remoteSiteUrl.AbsoluteUri");
				Uri endPointUrl = new Uri(remoteSiteUrl, "/_layouts/15/WsaUpload.ashx");
				client = new ManagedWsaClient(endPointUrl);
			}
			return client;
		}
		set
		{
			client = value;
		}
	}

	public static SPServiceContext ServiceContext
	{
		get
		{
			return serviceContext;
		}
		set
		{
			serviceContext = value;
		}
	}

	public static void WriteLog(string engagementName, Dictionary<string, object> properties = null, double durationMs = double.NaN)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			long? num = null;
			Serializer val = new Serializer();
			string serialized = ((properties == null) ? string.Empty : val.SerializeToJson((object)properties));
			dictionary["EngagementName"] = engagementName;
			dictionary["Properties"] = GetLengthCompliantJsonString(serialized, 3072);
			if (!double.IsNaN(durationMs))
			{
				try
				{
					num = checked((long)durationMs);
				}
				catch (OverflowException)
				{
				}
			}
			if (num.HasValue)
			{
				dictionary["Duration"] = num.Value;
			}
			dictionary["LogType"] = 0u;
			dictionary["ClientTime"] = Ticks.GetUnixTimestampInMs();
			dictionary["Source"] = "SharePointHybridTaxonomyUserEngagement";
			Client.WriteLog("UserEngagement", dictionary);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19179609u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error in TaxonomyUserEngagement.WriteLog({0}, {1}, {2}) Error message: {3}", engagementName, properties, durationMs, ex2);
		}
	}

	public static void WriteException(string engagementName, Exception exception, Dictionary<string, object> properties = null, double durationMs = double.NaN)
	{
		try
		{
			if (properties == null)
			{
				properties = new Dictionary<string, object>();
			}
			properties["ExceptionFullTypeName"] = exception.GetType().ToString();
			properties["ExceptionTargetSite"] = exception.TargetSite.ToString();
			AddMoreInfoForException(exception, ref properties);
			if (exception.InnerException != null)
			{
				properties["InnerExceptionFullTypeName"] = exception.InnerException.GetType().ToString();
				properties["InnerExceptionTargetSite"] = exception.InnerException.TargetSite.ToString();
				AddMoreInfoForException(exception.InnerException, ref properties, "Inner");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19256349u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error in TaxonomyUserEngagement.WriteException({0}, {1}, {2}, {3}) Error message: {4}", engagementName, exception, properties, durationMs, ex);
		}
		WriteLog(engagementName, properties, durationMs);
	}

	internal static void Flush()
	{
		try
		{
			Client.SendLogs();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19179610u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error in TaxonomyUserEngagement.Flush. Error message: {0}", ex);
		}
	}

	private static string GetLengthCompliantJsonString(string serialized, int maxLength)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int length = serialized.Length;
		if (length <= maxLength)
		{
			return serialized;
		}
		string value = string.Format(CultureInfo.InvariantCulture, "Size of custom properties is {0} and exceeds {1} characters", new object[2] { length, maxLength });
		serialized = new Serializer().SerializeToJson((object)new Dictionary<string, object>
		{
			{ "ERROR", value },
			{
				"TruncatedData",
				serialized.Substring(0, maxLength)
			}
		});
		return serialized;
	}

	private static void AddMoreInfoForException(Exception exception, ref Dictionary<string, object> properties, string propertiesPrefix = "")
	{
		properties[propertiesPrefix + "ExceptionHResult"] = exception.HResult;
		if (exception is WebException { Response: HttpWebResponse response } ex)
		{
			string text = null;
			if (response.Headers != null)
			{
				text = ex.Response.Headers.Get("request-id");
			}
			if (!string.IsNullOrEmpty(text))
			{
				properties[propertiesPrefix + "WebExceptionRequestId"] = text;
			}
			properties[propertiesPrefix + "WebExceptionStatusCode"] = response.StatusCode;
			ULS.SendTraceTag(19728328u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy UserEngagment: found request-id in response headers: {0}, http status code: {1}", (text == null) ? "<null>" : text, response.StatusCode);
		}
		ServerException ex2 = (ServerException)(object)((exception is ServerException) ? exception : null);
		if (ex2 != null)
		{
			properties[propertiesPrefix + "ServerExceptionErrorCode"] = ex2.ServerErrorCode;
			properties[propertiesPrefix + "ServerExceptionTypeName"] = ex2.ServerErrorTypeName;
		}
	}
}
