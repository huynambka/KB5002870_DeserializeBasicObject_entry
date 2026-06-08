using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.RequestParser;

namespace Microsoft.Office.Web.Common.WebService;

public class RemoteUls : IHttpHandler
{
	private class MissingParameterException : Exception
	{
		public string ParameterName { get; private set; }

		public MissingParameterException(string name)
		{
			ParameterName = name;
		}
	}

	private const string UploadIdHeaderName = "X-UploadId";

	private const string InvalidUlsJsonHeaderName = "X-InvalidUlsJson";

	private const string BrowserUlsIsEnabledSettingName = "BrowserUlsIsEnabled";

	private const string AccessControlExposeHeaders = "X-EndSession, X-CorrelationId, X-OfficeFE, X-NewKey";

	public const string BrowserUlsBeaconHeaderName = "X-BrowserUlsBeacon";

	public static IBrowserLogProcessorFactory BrowserLogProcessorFactory = new DefaultBrowserLogProcessorFactory();

	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		HttpRequest request = context.Request;
		HttpResponse response = context.Response;
		if (Config.GetValue("AllowCrossDomainUlsUpload", defaultValue: false) && request.Headers["Origin"] != null)
		{
			response.AddHeader("Access-Control-Allow-Origin", request.Headers["Origin"]);
			response.AddHeader("Access-Control-Expose-Headers", "X-EndSession, X-CorrelationId, X-OfficeFE, X-NewKey");
		}
		if (request.HttpMethod.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
		{
			response.AddHeader("Access-Control-Allow-Methods", "POST, OPTIONS");
			response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Origin");
			return;
		}
		try
		{
			int value = Config.GetValue("BulsUploadMaxSize", 262144);
			if (!Config.GetValue("BrowserUlsIsEnabled", defaultValue: false))
			{
				Log.TraceTag(3536722u, (LogCategory)375, Log.Level.Info, "Rejecting bULS Upload Request since bULS is disabled");
				context.Response.StatusCode = 503;
			}
			else if (request.ContentLength > value)
			{
				Log.TraceTag(3536724u, (LogCategory)375, Log.Level.Warning, "bULS Upload Request too large! {{{0}}}", FormatKvpForJson("ContentLength", request.ContentLength));
				response.StatusCode = 413;
			}
			else if (request.Headers["X-BrowserUlsBeacon"] != null)
			{
				response.StatusCode = (int)ProcessBeacon(request);
			}
			else
			{
				using (Stream stream = context.Request.InputStream)
				{
					WireDeserializer.Deserialize<BrowserUlsLogBatch>(stream, out var objectToDeserialize);
					if (!int.TryParse(request.Headers["X-UploadId"], out var result))
					{
						if (!objectToDeserialize.UploadId.HasValue)
						{
							throw new MissingParameterException("UploadId");
						}
						result = objectToDeserialize.UploadId.Value;
					}
					string text = request.Headers["X-UserSessionId"] ?? objectToDeserialize.UserSessionId;
					if (text == null)
					{
						Log.TraceTag(3981645u, (LogCategory)375, Log.Level.Info, "Received a BrowserUlsLogBatch that didn't have a UserSessionId (neither in the headers nor body)");
					}
					else
					{
						Log.CorrelationAdd("UserSessionId", text);
					}
					Log.TraceTag(3536725u, (LogCategory)375, (objectToDeserialize.LogRecords.Count <= 10) ? Log.Level.Verbose : Log.Level.Info, "Processing bULS logs {{{0},{1}}}", FormatKvpForJson("UploadId", result), FormatKvpForJson("Count", objectToDeserialize.LogRecords.Count));
					ProcessLogBatch(objectToDeserialize, context);
				}
				response.StatusCode = 200;
			}
		}
		catch (MissingParameterException ex)
		{
			Log.TraceTag(3981646u, (LogCategory)375, Log.Level.Info, "No {0} was provided in the request", ex.ParameterName);
			response.StatusCode = 400;
		}
		catch (InvalidSerializationException ex2)
		{
			Log.TraceTag(3981522u, (LogCategory)375, Log.Level.Warning, "InvalidSerializationException thrown in RemoteUls.ashx: {0}", FormatKvpNonJson("Exception", ex2.ToString()));
			response.StatusCode = 500;
			response.AddHeader("X-InvalidUlsJson", "");
		}
		catch (Exception ex3)
		{
			if (ex3.IsFatal())
			{
				throw;
			}
			Log.TraceTag(3981523u, (LogCategory)375, Log.Level.Warning, "Non-fatal exception thrown in RemoteUls.ashx: {0}", FormatKvpNonJson("Exception", ex3.ToString()));
			response.StatusCode = 500;
		}
		MsoSpHttpUtility.AddCommonContentHeaders(response);
		response.AddHeader("Content-Type", "text/plain");
	}

	private HttpStatusCode ProcessBeacon(HttpRequest request)
	{
		string text = request.Headers["X-UserSessionId"];
		if (text == null)
		{
			Log.TraceTag(7444634u, (LogCategory)371, Log.Level.Info, "Received a BrowserUls beacon that didn't have a UserSessionId in the headers");
		}
		else
		{
			Log.CorrelationAdd("UserSessionId", text);
		}
		string text2 = request.Headers["X-BrowserUlsBeacon"];
		Log.TraceTag(7444635u, (LogCategory)371, Log.Level.Info, "Received BrowserUls Beacon: {0}", text2);
		if (Config.GetValue("ResourceDownloadFailureLoggingIsEnabled", defaultValue: false))
		{
			LogResourceDownloadFailure(text2);
		}
		return HttpStatusCode.OK;
	}

	internal static void LogResourceDownloadFailure(string beaconMessage)
	{
		foreach (Beacon item in from x in BeaconParser.ParseBeacons(beaconMessage)
			where x.Type.Equals("ResourceDownloadFailure")
			select x)
		{
			Log.TraceTag(19243470u, (LogCategory)371, Log.Level.Error, "Received a ResourceDownloadFailure beacon with value: {0}", item.Value);
		}
	}

	private static void ProcessLogBatch(BrowserUlsLogBatch batch, HttpContext context)
	{
		batch.LogRecords.ForEach(delegate(BrowserUlsLogRecord record)
		{
			PreprocessLogRecord(record, batch);
		});
		using IBrowserLogProcessor browserLogProcessor = BrowserLogProcessorFactory.CreateInstance(batch, context);
		browserLogProcessor.ProcessLogRecords(batch.LogRecords);
	}

	private static void PreprocessLogRecord(BrowserUlsLogRecord record, BrowserUlsLogBatch batch)
	{
		record.TimestampBase = batch.TimestampBase;
		if (record.Tag == 3704927 && Regex.IsMatch(record.Message, "ImmediateUpdateData.*InstantaneousValue", RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant))
		{
			record.Message = "*** SCRUBED **";
		}
	}

	internal static string FormatKvpNonJson(string key, string value)
	{
		return string.Format(CultureInfo.InvariantCulture, "[\"{0}\"=\"{1}\"]", new object[2] { key, value });
	}

	internal static string FormatKvpForJson(string key, int value)
	{
		return string.Format(CultureInfo.InvariantCulture, "\"{0}\":{1}", new object[2] { key, value });
	}
}
