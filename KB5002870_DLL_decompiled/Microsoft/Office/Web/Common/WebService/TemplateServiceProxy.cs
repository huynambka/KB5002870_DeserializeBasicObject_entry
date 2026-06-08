using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public sealed class TemplateServiceProxy : HttpTaskAsyncHandler
{
	private const string AppCodeParameter = "apps";

	private const string TemplateCountParameter = "show";

	private const string LCIDParameter = "lcid";

	private readonly ITemplateServiceUtils templateServiceUtils;

	public override bool IsReusable => false;

	public TemplateServiceProxy(ITemplateServiceUtils templateServiceUtils)
	{
		if (templateServiceUtils == null)
		{
			throw new ArgumentNullException("templateServiceUtils");
		}
		this.templateServiceUtils = templateServiceUtils;
	}

	public override async Task ProcessRequestAsync(HttpContext httpContext)
	{
		HttpContextBase context = new HttpContextWrapper(httpContext);
		string referer = context.Request.Headers["Referer"] ?? string.Empty;
		DateTime startTime = DateTime.UtcNow;
		Stopwatch sw = Stopwatch.StartNew();
		int responseSize = 0;
		try
		{
			using CorrelationStarter correlationStarter = new CorrelationStarter();
			Log.TraceTag(3974082u, (LogCategory)438, Log.Level.Info, "TemplateServiceProxy.ProcessRequestAsync: Request received [StartTime: {0}, Referer: {1}]", startTime, referer);
			if (!TryParseQueryParameters(context.Request, out var appCode, out var templateCount, out var lcid))
			{
				context.Response.StatusCode = 400;
				context.Response.End();
				return;
			}
			Log.TraceTag(3974083u, (LogCategory)438, Log.Level.Info, "TemplateServiceProxy.ProcessRequestAsync: Query parameters parsed [AppCode: {0}, TemplateCount: {1}, Lcid: {2}]", appCode, templateCount.ToString(CultureInfo.InvariantCulture), lcid.ToString(CultureInfo.InvariantCulture));
			TemplateServiceHttpRequestor requestor = new TemplateServiceHttpRequestor(context);
			string text = await templateServiceUtils.GetTemplateListJsonAsync(requestor, appCode, templateCount, lcid, correlationStarter.CorrelationGuid);
			if (appCode != null && appCode.Equals("visiowac", StringComparison.OrdinalIgnoreCase) && Config.GetValue("UseVisioTemplateService", defaultValue: false))
			{
				string queryParameter = MsoSpHttpUtility.GetQueryParameter(context.Request, "org", required: false);
				text = VisioTemplateServiceUtils.FilterUnsupportedTemplates(text, queryParameter);
			}
			responseSize = text.Length;
			Log.TraceTag(4028382u, (LogCategory)438, Log.Level.Info, "TemplateServiceProxy.ProcessRequestAsync: Request succeeded. Writing JSON to response.");
			MsoSpHttpUtility.AddCommonContentHeaders(context.ApplicationInstance.Context.Response);
			ConfigureResponseCaching(context.Response);
			context.Response.ContentType = "application/json";
			context.Response.Output.Write(text);
			context.Response.End();
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(3974084u, (LogCategory)438, Log.Level.Error, "TemplateServiceProxy.ProcessRequestAsync: Failed with exception [Exception: {0}]", ex.ToString());
			context.Response.StatusCode = 500;
			context.Response.End();
		}
		finally
		{
			PerfLogger.TraceOperation(Log.Level.Info, "TemplateServiceProxy.ashx", context.Response.StatusCode == 200, null, startTime, sw.ElapsedMilliseconds, responseSize, string.Format(CultureInfo.InvariantCulture, "StatusCode: {0}, Referer: {1}", new object[2]
			{
				context.Response.StatusCode,
				referer
			}));
		}
	}

	private static bool TryParseQueryParameters(HttpRequestBase request, out string appCode, out int templateCount, out int lcid)
	{
		appCode = null;
		templateCount = 0;
		lcid = 0;
		try
		{
			appCode = MsoSpHttpUtility.GetQueryParameter(request, "apps", required: false);
			string queryParameter = MsoSpHttpUtility.GetQueryParameter(request, "show", required: false);
			templateCount = ((!string.IsNullOrEmpty(queryParameter)) ? int.Parse(queryParameter, CultureInfo.InvariantCulture) : 0);
			string queryParameter2 = MsoSpHttpUtility.GetQueryParameter(request, "lcid", required: true);
			lcid = ((!string.IsNullOrEmpty(queryParameter2)) ? int.Parse(queryParameter2, CultureInfo.InvariantCulture) : 0);
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(3974085u, (LogCategory)438, Log.Level.Error, "TemplateServiceProxy.TryParseQueryParameters: Failed with exception [Exception: {0}]", ex.ToString());
			return false;
		}
		return true;
	}

	private static void ConfigureResponseCaching(HttpResponseBase response)
	{
		Log.TraceTag(4028383u, (LogCategory)438, Log.Level.Info, "TemplateServiceProxy.ConfigureResponseCaching: Setting response cache parameters [CacheDurationInMinutes: {0}]", TemplateServiceCache.CacheDuration);
		response.Cache.SetCacheability(HttpCacheability.Public);
		response.Cache.SetExpires(DateTime.Now.Add(TemplateServiceCache.CacheDuration));
		response.Cache.SetMaxAge(TemplateServiceCache.CacheDuration);
		response.Cache.SetValidUntilExpires(validUntilExpires: true);
		response.Cache.VaryByParams["apps"] = true;
		response.Cache.VaryByParams["show"] = true;
		response.Cache.VaryByParams["lcid"] = true;
	}
}
