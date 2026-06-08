using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public class ReportCSP : IHttpHandler
{
	[DataContract]
	private class CspReportWrapper
	{
		[DataMember(Name = "csp-report")]
		public CspReport Data { get; private set; }
	}

	[DataContract]
	private class CspReport
	{
		[DataMember(Name = "blocked-uri")]
		public string BlockedUri { get; private set; }

		[DataMember(Name = "document-uri")]
		public string DocumentUri { get; private set; }

		[DataMember(Name = "effective-directive")]
		public string EffectiveDirective { get; private set; }

		[DataMember(Name = "original-policy")]
		public string OriginalPolicy { get; private set; }

		[DataMember(Name = "referrer")]
		public string Referrer { get; private set; }

		[DataMember(Name = "status-code")]
		public string StatusCode { get; private set; }

		[DataMember(Name = "violated-directive")]
		public string ViolatedDirective { get; private set; }

		[DataMember(Name = "source-file")]
		public string SourceFile { get; private set; }

		[DataMember(Name = "line-number")]
		public string LineNumber { get; private set; }

		[DataMember(Name = "column-number")]
		public string ColumnNumber { get; private set; }

		public void RemoveQuerystrings()
		{
			int num = -1;
			if (!string.IsNullOrWhiteSpace(BlockedUri) && -1 != (num = BlockedUri.IndexOf("?")))
			{
				BlockedUri = BlockedUri.Substring(0, num);
			}
			if (!string.IsNullOrWhiteSpace(DocumentUri) && -1 != (num = DocumentUri.IndexOf("?")))
			{
				DocumentUri = DocumentUri.Substring(0, num);
			}
			if (!string.IsNullOrWhiteSpace(Referrer) && -1 != (num = Referrer.IndexOf("?")))
			{
				Referrer = Referrer.Substring(0, num);
			}
			if (!string.IsNullOrWhiteSpace(SourceFile) && -1 != (num = SourceFile.IndexOf("?")))
			{
				SourceFile = SourceFile.Substring(0, num);
			}
		}
	}

	private const int MaxRequestBodySize = 262144;

	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		MsoSpHttpUtility.AddCommonContentHeaders(context.Response);
		context.Response.ContentType = "text/plain";
		if (!Config.GetValue("CSPLogViolations", defaultValue: false))
		{
			Log.TraceTag(19523465u, (LogCategory)686, Log.Level.Info, "Rejecting CSP violation report because CSPLogViolations is false");
			context.Response.StatusCode = 503;
			return;
		}
		if (context.Request.HttpMethod != "POST")
		{
			Log.TraceTag(19523466u, (LogCategory)686, Log.Level.Warning, "Rejecting CSP violation report because it was not a POST.");
			context.Response.StatusCode = 400;
			return;
		}
		if (context.Request.ContentLength > 262144)
		{
			Log.TraceTag(19523467u, (LogCategory)686, Log.Level.Warning, "Rejecting CSP violation report because report is too large: {0}", context.Request.ContentLength);
			context.Response.StatusCode = 413;
			return;
		}
		try
		{
			CspReportWrapper cspReportWrapper = (CspReportWrapper)new DataContractJsonSerializer(typeof(CspReportWrapper)).ReadObject(context.Request.InputStream);
			if (cspReportWrapper == null || cspReportWrapper.Data == null)
			{
				string rawReport = GetRawReport(context.Request);
				Log.TraceTag(19523468u, (LogCategory)686, Log.Level.Error, "Browser sent report in unrecognized format.  Report started with: {0}", rawReport);
				return;
			}
			cspReportWrapper.Data.RemoveQuerystrings();
			UserAgentInfo userAgentInfo = new UserAgentInfo(context.Request.UserAgent);
			Log.TraceTag(19523469u, (LogCategory)686, Log.Level.Info, DataMiningLoggingUtils.FormatValuesWithoutFriendlyText(new Dictionary<string, object>
			{
				{
					"BlockedUri",
					cspReportWrapper.Data.BlockedUri ?? ""
				},
				{
					"DocumentUri",
					cspReportWrapper.Data.DocumentUri ?? ""
				},
				{
					"EffectiveDirective",
					cspReportWrapper.Data.EffectiveDirective ?? ""
				},
				{
					"OriginalPolicy",
					cspReportWrapper.Data.OriginalPolicy ?? ""
				},
				{
					"Referrer",
					cspReportWrapper.Data.Referrer ?? ""
				},
				{
					"StatusCode",
					cspReportWrapper.Data.StatusCode ?? ""
				},
				{
					"ViolatedDirective",
					cspReportWrapper.Data.ViolatedDirective ?? ""
				},
				{
					"SourceFile",
					cspReportWrapper.Data.SourceFile ?? ""
				},
				{
					"LineNumber",
					cspReportWrapper.Data.LineNumber ?? ""
				},
				{
					"ColumnNumber",
					cspReportWrapper.Data.ColumnNumber ?? ""
				},
				{
					"UserAgent",
					userAgentInfo.BrowserNameAndVersion ?? "unknown"
				}
			}));
			context.Response.StatusCode = 200;
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			string rawReport2 = GetRawReport(context.Request);
			Log.TraceTag(19523470u, (LogCategory)686, Log.Level.Error, "Exception thrown in reportcsp.ashx: {0}.  Report started with: {1}", ex, rawReport2);
			context.Response.StatusCode = 500;
		}
	}

	private string GetRawReport(HttpRequest request)
	{
		string result = "[none]";
		try
		{
			if (request.InputStream.CanSeek)
			{
				request.InputStream.Seek(0L, SeekOrigin.Begin);
				using StreamReader streamReader = new StreamReader(request.InputStream);
				char[] array = new char[1024];
				streamReader.Read(array, 0, 1024);
				result = new string(array);
			}
			else
			{
				result = "cannot seek";
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(19523471u, (LogCategory)686, Log.Level.Error, "Exception thrown in reportcsp.ashx while trying to read the raw report after we already failed to deserialize it: {0}", ex);
			result = "cannot read";
		}
		return result;
	}
}
