using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Web;
using Microsoft.Office.Web.Common.Async;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class TemplateUploader : ITemplateUploader
{
	public enum UploadResult
	{
		Success,
		TemplateFetchFailure,
		HostRequestFailure,
		NotNecessary
	}

	private readonly Func<HttpContextBase, BaseTemplateServiceRequestor> _requestorFromContextFactoryMethod;

	private readonly Func<bool, string, BaseTemplateServiceRequestor> _requestorFromRequestInfoFactoryMethod;

	private readonly ITemplateServiceUtils _templateServiceUtils;

	private static readonly Lazy<ITemplateUploader> _instance = new Lazy<ITemplateUploader>(() => new TemplateUploader());

	public static ITemplateUploader Instance => _instance.Value;

	public TemplateUploader()
		: this((HttpContextBase context) => new TemplateServiceHttpRequestor(context), (bool enableRequestLogging, string sessionId) => new TemplateServiceHttpRequestor(enableRequestLogging, sessionId), new TemplateServiceUtils())
	{
	}

	public TemplateUploader(Func<HttpContextBase, BaseTemplateServiceRequestor> requestorFromContextFactory, Func<bool, string, BaseTemplateServiceRequestor> requestorFromRequestInfoFactoryMethod, ITemplateServiceUtils templateServiceUtils)
	{
		_requestorFromContextFactoryMethod = requestorFromContextFactory;
		_requestorFromRequestInfoFactoryMethod = requestorFromRequestInfoFactoryMethod;
		_templateServiceUtils = templateServiceUtils;
	}

	public UploadResult UploadTemplate(BaseDocument baseDocument, int lcid, HttpContextBase context)
	{
		string templateNameFromContext = GetTemplateNameFromContext(context);
		BaseTemplateServiceRequestor requestor = _requestorFromContextFactoryMethod(context);
		string valueFromContext = GetValueFromContext(context, "wdcampaignid");
		string valueFromContext2 = GetValueFromContext(context, "wdomextemplateclient");
		string valueFromContext3 = GetValueFromContext(context, "wdomexsessionid");
		return UploadTemplateInternal(baseDocument, requestor, templateNameFromContext, lcid, valueFromContext2, valueFromContext, valueFromContext3);
	}

	public UploadResult UploadTemplate(BaseDocument baseDocument, string templateName, int lcid, bool enableRequestLogging, string sessionId, string omexClient = null, string omexCampaign = null, string omexSession = null)
	{
		BaseTemplateServiceRequestor requestor = _requestorFromRequestInfoFactoryMethod(enableRequestLogging, sessionId);
		return UploadTemplateInternal(baseDocument, requestor, templateName, lcid, omexClient, omexCampaign, omexSession);
	}

	internal UploadResult UploadTemplateInternal(BaseDocument baseDocument, BaseTemplateServiceRequestor requestor, string template, int lcid, string omexClient = null, string omexCampaign = null, string omexSession = null)
	{
		if (lcid == 0)
		{
			lcid = 1033;
		}
		using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)241, isSuccessfulDefault: false);
		using MemoryStream memoryStream = GetTemplateStreamInternal(baseDocument.FileExtension, requestor, template, lcid, null, omexClient, omexCampaign, omexSession);
		if (memoryStream == null)
		{
			Log.TraceTag(7114904u, (LogCategory)874, Log.Level.Error, DataMiningLoggingUtils.FormatValues("Template stream is null", new Dictionary<string, object>
			{
				{ "Template", template },
				{
					"OmexSessionPresent",
					(!string.IsNullOrWhiteSpace(omexSession)).ToString()
				},
				{
					"OmexClient",
					omexClient ?? ""
				},
				{
					"OmexCampaign",
					omexCampaign ?? ""
				},
				{ "lcid", lcid }
			}));
			return UploadResult.TemplateFetchFailure;
		}
		if (!PutContent(baseDocument, memoryStream))
		{
			return UploadResult.HostRequestFailure;
		}
		baseDocument.UpdateFileInfoAfterTemplateUpload(memoryStream);
		perfMeasurementScoper.SetLogInfo(isSuccessful: true, memoryStream.Length);
		return UploadResult.Success;
	}

	public virtual string GetTemplateNameFromContext(HttpContextBase context)
	{
		NameValueCollection queryString = context.Request.QueryString;
		return GetTemplateNameFromQueryParamCollection(queryString);
	}

	public virtual string GetValueFromContext(HttpContextBase context, string omexValue)
	{
		return context.Request?.QueryString[omexValue];
	}

	public virtual string GetTemplateNameFromQuerySignature(string querySignature)
	{
		Uri result;
		NameValueCollection queryParams = ((!Uri.TryCreate(querySignature, UriKind.Absolute, out result)) ? HttpUtility.ParseQueryString(querySignature) : HttpUtility.ParseQueryString(result.Query));
		return GetTemplateNameFromQueryParamCollection(queryParams);
	}

	public virtual string GetValueFromQuerySignature(string querySignature, string omexValue)
	{
		Uri result;
		NameValueCollection nameValueCollection = ((!Uri.TryCreate(querySignature, UriKind.Absolute, out result)) ? HttpUtility.ParseQueryString(querySignature) : HttpUtility.ParseQueryString(result.Query));
		return nameValueCollection[omexValue];
	}

	public virtual int GetTemplateLcid(BaseUser user, string querySignature)
	{
		if (!string.IsNullOrEmpty(querySignature) && Uri.TryCreate(querySignature, UriKind.Absolute, out var result))
		{
			string text = HttpUtility.ParseQueryString(result.Query)["wdLcid"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result2))
			{
				return result2;
			}
		}
		return user.RegionalSettings.UICulture.LCID;
	}

	private string GetTemplateNameFromQueryParamCollection(NameValueCollection queryParams)
	{
		string text = queryParams["wdTpl"];
		if (string.IsNullOrEmpty(text))
		{
			text = queryParams["newTpl"];
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "blank";
		}
		return text;
	}

	public virtual MemoryStream GetTemplateStream(string extension, string templateName, int lcid, bool enableRequestLogging, string sessionId, string templateUrl = null, string omexClient = null, string omexCampaign = null, string omexSession = null)
	{
		BaseTemplateServiceRequestor requestor = _requestorFromRequestInfoFactoryMethod(enableRequestLogging, sessionId);
		return GetTemplateStreamInternal(extension, requestor, templateName, lcid, templateUrl, omexClient, omexCampaign, omexSession);
	}

	protected internal virtual MemoryStream GetTemplateStreamInternal(string extension, BaseTemplateServiceRequestor requestor, string templateName, int lcid, string templateUrl = null, string omexClient = null, string omexCampaign = null, string omexSession = null)
	{
		using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)242, isSuccessfulDefault: false);
		string text = DataMiningLoggingUtils.FormatValues("Retrieving template as part of CreateNew flow", new Dictionary<string, object>
		{
			{ "Template", templateName },
			{ "Extension", extension },
			{
				"OmexSessionPresent",
				(!string.IsNullOrWhiteSpace(omexSession)).ToString()
			},
			{
				"OmexClient",
				omexClient ?? ""
			},
			{
				"OmexCampaign",
				omexCampaign ?? ""
			}
		});
		Log.TraceTag(7114905u, (LogCategory)874, Log.Level.Info, text);
		Guid correlation = Log.CorrelationGet();
		MemoryStream memoryStream = new MemoryStream();
		using (MemoryStream memoryStream2 = AsyncCorrelationHelper.RunInBackground(() => _templateServiceUtils.OpenTemplateStreamAsync(requestor, templateName, extension, lcid, correlation, templateUrl, omexClient, omexCampaign, omexSession)).Result)
		{
			memoryStream2.CopyTo(memoryStream);
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		string extraInfo = text.Substring(text.IndexOf("{"));
		perfMeasurementScoper.SetLogInfo(isSuccessful: true, memoryStream.Length, extraInfo);
		return memoryStream;
	}

	protected internal virtual bool PutContent(BaseDocument baseDocument, Stream contentStream)
	{
		try
		{
			Log.TraceTag(7114906u, (LogCategory)874, Log.Level.Info, "Executing Put request as part of CreateNew flow.");
			IAsyncResult asyncResult = baseDocument.BeginWrite(contentStream, "", null, null, null);
			baseDocument.EndWrite(asyncResult);
			return true;
		}
		catch (IStorageException exception)
		{
			ExceptionReporting.ReportExceptionTag(7114907u, (LogCategory)874, exception, "Exception when executing Put request as part of CreateNew flow.");
			return false;
		}
	}
}
