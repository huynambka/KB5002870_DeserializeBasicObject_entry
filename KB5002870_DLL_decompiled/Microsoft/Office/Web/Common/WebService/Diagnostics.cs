using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public class Diagnostics : IHttpHandler
{
	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		Log.TraceTag(6050130u, (LogCategory)385, Log.Level.Info, "Diagnostics request received.");
		MsoSpHttpUtility.AddCommonContentHeaders(context.Response);
		if (Config.GetValue("AllowCrossDomainDiagnostics", defaultValue: false))
		{
			string text = context.Request.Headers["Origin"];
			if (text != null)
			{
				context.Response.AddHeader("Access-Control-Allow-Origin", text);
			}
			if (context.Request.HttpMethod.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
			{
				context.Response.AddHeader("Access-Control-Allow-Methods", "POST, OPTIONS");
				context.Response.AddHeader("Access-Control-Allow-Headers", "content-type, x-usersessionid, x-officeversion");
				return;
			}
		}
		DiagnosticsRequest diagnosticsRequest = null;
		try
		{
			string serialization;
			using (StreamReader streamReader = new StreamReader(context.Request.InputStream))
			{
				serialization = streamReader.ReadToEnd();
			}
			diagnosticsRequest = DiagnosticsRequest.Deserialize(serialization);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (Config.GetValue("JavaScriptCrashJsonTagEnabled", defaultValue: false))
			{
				ExtractSessionDataFromRequest(diagnosticsRequest, dictionary);
			}
			WacExceptionReporting.ReportClientException(string.Empty, diagnosticsRequest.Message, diagnosticsRequest.File, diagnosticsRequest.Line, diagnosticsRequest.Column, string.Empty, diagnosticsRequest.Stack, diagnosticsRequest.ClientAppVersion, diagnosticsRequest.AppType, diagnosticsRequest.AppMode, diagnosticsRequest.DeobfuscateWithSourceMaps, dictionary);
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(6050131u, (LogCategory)385, Log.Level.Error, "Exception while reporting a client exception [ServerException: {0}] Client exception details: [Message: {1}] [File: {2}] [Line: {3}] [Column: {4}] [Stack: {5}]", ex, (diagnosticsRequest != null) ? diagnosticsRequest.Message : "N/A", (diagnosticsRequest != null) ? diagnosticsRequest.File : "N/A", (diagnosticsRequest != null) ? diagnosticsRequest.Line.ToString(CultureInfo.InvariantCulture) : "N/A", (diagnosticsRequest != null) ? diagnosticsRequest.Column.ToString(CultureInfo.InvariantCulture) : "N/A", (diagnosticsRequest != null) ? diagnosticsRequest.Stack : "N/A");
			context.Response.StatusCode = 500;
		}
	}

	private static void ExtractSessionDataFromRequest(DiagnosticsRequest request, Dictionary<string, object> loggingData)
	{
		Dictionary<string, object> dictionary = DataMiningLoggingUtils.ReadJsonString<object>(request.SessionStartInfoJson);
		if (dictionary != null)
		{
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(loggingData, item.Key, item.Value);
			}
		}
		if (Config.GetValue("DataPlumberInfoInBexqvEnabled", defaultValue: false))
		{
			Dictionary<string, string> dictionary2 = DataMiningLoggingUtils.ReadJsonString<string>(request.DataPlumber);
			if (dictionary2 != null)
			{
				foreach (KeyValuePair<string, string> item2 in dictionary2)
				{
					DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(loggingData, item2.Key, item2.Value);
				}
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(loggingData, "IsShuttingDown", request.IsShuttingDown.ToString());
			}
		}
		if (!string.IsNullOrEmpty(request.Flight))
		{
			List<string> value = new List<string>(request.Flight.Split(';'));
			DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(loggingData, "Flights", value);
		}
	}
}
