using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Filters;
using System.Web.Http.Hosting;
using System.Web.Http.Routing;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebServices;

public sealed class DelveApiService : HttpTaskAsyncHandler
{
	private const string MethodOverrideHeader = "X-HTTP-Method-Override";

	private static HttpConfiguration httpConfiguration;

	private static readonly object httpConfigurationLocker = new object();

	private static readonly Task CompletedTask = Task.FromResult(0);

	private readonly string[] overridableMethods = new string[2] { "DELETE", "PUT" };

	public override bool IsReusable => true;

	private static void CustomInitializerWithoutXmlFormatter(HttpConfiguration config)
	{
		((MediaTypeFormatter)config.Formatters.XmlFormatter).SupportedMediaTypes.Clear();
	}

	public override async Task ProcessRequestAsync(HttpContext context)
	{
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_FlightAndAuthCheck", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ThrowIfNotFlighted();
			ThrowIfNotAuthorized();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Exception requestException = null;
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveApi-RequestAsync", TaggingUtilities.ReserveTag(17107023u), TaggingUtilities.ReserveTag(17107024u), TaggingUtilities.ReserveTag(17107025u), (SPLogType)0);
		try
		{
			if (httpConfiguration == null)
			{
				SPMonitoredScope val2 = new SPMonitoredScope("DelveApi_InitializeHttpConfig", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					lock (httpConfigurationLocker)
					{
						if (httpConfiguration == null)
						{
							HttpConfiguration val3 = new HttpConfiguration();
							IFilter val4 = (IFilter)(object)new DelveApiExceptionFilterAttribute();
							if (!val3.Filters.Contains(val4))
							{
								val3.Filters.Add(val4);
							}
							val3.Services.Replace(typeof(IHttpControllerSelector), (object)new DelveApiControllerSelector(val3));
							val3.Initializer = CustomInitializerWithoutXmlFormatter;
							HttpConfigurationExtensions.MapHttpAttributeRoutes(val3);
							val3.EnsureInitialized();
							httpConfiguration = val3;
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			SPMonitoredScope val5 = new SPMonitoredScope("DelveApi_ProcessRequest", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				await ProcessRequestCoreAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
			monitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7123478u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "DelveApi unexpected exception {0}", Logs.ExceptionInfo(ex));
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18620572u), $"DelveApi unexpected exception:{Logs.ExceptionInfo(ex)}");
			requestException = ex;
		}
		if (requestException != null)
		{
			try
			{
				HttpContextBase contextBase = new HttpContextWrapper(context);
				HttpRequestMessage message = ConvertRequest(contextBase);
				await CreateErrorResponseAsync(contextBase, null, message, requestException).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17107026u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "Failed to create error response from unexpected exception {0}.", ex2);
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18620573u), $"Failed to create error response from unexpected exception:{ex2.Message}, stacktrace:{ex2.StackTrace} .");
				throw requestException;
			}
		}
	}

	private async Task ProcessRequestCoreAsync(HttpContext context)
	{
		Exception exception = null;
		HttpResponseMessage response = null;
		HttpContextBase contextBase = new HttpContextWrapper(context);
		HttpRequestMessage message = ConvertRequest(contextBase);
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("DelveApi_ExecutePre", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			DelveApiController controller;
			HttpControllerContext controllerContext;
			try
			{
				HttpRequestMessageExtensions.SetConfiguration(message, httpConfiguration);
				SetRequestMethodOverride(message);
				IHttpRouteData routeData = httpConfiguration.Routes.GetRouteData(message);
				HttpRequestMessageExtensions.SetRouteData(message, routeData);
				HttpControllerDescriptor val2 = new DelveApiControllerSelector(httpConfiguration).SelectController(message);
				controller = (DelveApiController)(object)val2.CreateController(message);
				controller.DataAccessFactory = new DataAccessFactory(context);
				HttpControllerContext val3 = new HttpControllerContext(httpConfiguration, routeData, message);
				val3.ControllerDescriptor = val2;
				HttpRequestContext val4 = new HttpRequestContext();
				val4.Configuration = httpConfiguration;
				val3.RequestContext = val4;
				val3.Controller = (IHttpController)(object)controller;
				val3.RouteData = routeData;
				val3.Configuration = httpConfiguration;
				controllerContext = val3;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			SPMonitoredScope val5 = new SPMonitoredScope("DelveApi_Execute", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				response = await ((ApiController)controller).ExecuteAsync(controllerContext, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
			SPMonitoredScope val6 = new SPMonitoredScope("DelveApi_ExecutePost", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				await WriteResponseContentAsync(contextBase, response, message).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				((IDisposable)val6)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			exception = ((ex is AggregateException && ex.InnerException != null) ? ex.InnerException : ex);
			if (!(exception is HttpResponseException))
			{
				ULS.SendTraceTag(7123480u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "DelveApi exception {0}.", Logs.ExceptionInfo(exception));
			}
		}
		if (exception != null)
		{
			await CreateErrorResponseAsync(contextBase, response?.Content, message, exception).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal static HttpRequestMessage ConvertRequest(HttpContextBase httpContextBase)
	{
		HttpRequestBase requestBase = httpContextBase.Request;
		HttpMethod method = new HttpMethod(httpContextBase.Request.HttpMethod);
		Uri url = requestBase.Url;
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, url);
		Stream inputStream = requestBase.InputStream;
		httpRequestMessage.Content = new StreamContent(inputStream);
		foreach (string header in requestBase.Headers)
		{
			string[] values = requestBase.Headers.GetValues(header);
			AddHeaderToHttpRequestMessage(httpRequestMessage, header, values);
		}
		httpRequestMessage.Properties.Add("MS_HttpContext", httpContextBase);
		httpRequestMessage.Properties.Add(HttpPropertyKeys.IsLocalKey, new Lazy<bool>(() => requestBase.IsLocal));
		httpRequestMessage.Properties.Add(HttpPropertyKeys.IncludeErrorDetailKey, new Lazy<bool>(() => !httpContextBase.IsCustomErrorEnabled));
		return httpRequestMessage;
	}

	private static Task WriteResponseContentAsync(HttpContextBase httpContextBase, HttpResponseMessage response, HttpRequestMessage request)
	{
		HttpResponseBase response2 = httpContextBase.Response;
		HttpContent content = response.Content;
		CopyHeaders(response.Headers, httpContextBase);
		httpContextBase.Response.StatusCode = (int)response.StatusCode;
		httpContextBase.Response.StatusDescription = response.ReasonPhrase;
		if (content != null)
		{
			_ = response.Content.Headers.ContentLength;
			CopyHeaders(response.Content.Headers, httpContextBase);
			response2.BufferOutput = true;
			return WriteBufferedResponseContentAsync(httpContextBase, content, request);
		}
		httpContextBase.Response.Write(string.Empty);
		return CompletedTask;
	}

	private static void AddHeaderToHttpRequestMessage(HttpRequestMessage httpRequestMessage, string headerName, string[] headerValues)
	{
		if (!httpRequestMessage.Headers.TryAddWithoutValidation(headerName, headerValues))
		{
			httpRequestMessage.Content.Headers.TryAddWithoutValidation(headerName, headerValues);
		}
	}

	private static void CopyHeaders(HttpHeaders from, HttpContextBase to)
	{
		foreach (KeyValuePair<string, IEnumerable<string>> item in from)
		{
			string key = item.Key;
			foreach (string item2 in item.Value)
			{
				to.Response.AppendHeader(key, item2);
			}
		}
	}

	internal static async Task WriteBufferedResponseContentAsync(HttpContextBase httpContextBase, HttpContent responseContent, HttpRequestMessage request)
	{
		HttpResponseBase httpResponseBase = httpContextBase.Response;
		Exception exception = null;
		try
		{
			await responseContent.CopyToAsync(httpResponseBase.OutputStream).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			exception = ex;
		}
		if (exception != null)
		{
			await CreateErrorResponseAsync(httpContextBase, responseContent, request, exception).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal static Task CreateErrorResponseAsync(HttpContextBase httpContextBase, HttpContent responseContent, HttpRequestMessage request, Exception exception)
	{
		HttpResponseBase response = httpContextBase.Response;
		HttpResponseException ex = (HttpResponseException)(object)((exception is HttpResponseException) ? exception : null);
		ClearContentAndHeaders(response);
		HttpResponseMessage httpResponseMessage;
		if (ex != null)
		{
			httpResponseMessage = ex.Response;
		}
		else
		{
			try
			{
				MediaTypeHeaderValue mediaTypeHeaderValue = null;
				if (responseContent != null && responseContent.Headers != null)
				{
					mediaTypeHeaderValue = responseContent.Headers.ContentType;
				}
				string message = ((mediaTypeHeaderValue != null) ? string.Format(CultureInfo.CurrentCulture, "The '{0}' type failed to serialize the response body for content type '{1}'.", new object[2]
				{
					responseContent.GetType().Name,
					mediaTypeHeaderValue
				}) : ((responseContent == null) ? "Internal error." : string.Format(CultureInfo.CurrentCulture, "The '{0}' type failed to serialize the response body.", new object[1] { responseContent.GetType().Name })));
				httpResponseMessage = HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.InternalServerError, (Exception)new InvalidOperationException(message, exception));
				httpResponseMessage.StatusCode = HttpStatusCode.InternalServerError;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(7123481u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed creating an HttpResponseMessage for the error response: {0}. Original exception was: {1}", Logs.ExceptionInfo(ex2), Logs.ExceptionInfo(exception));
				CreateEmptyErrorResponse(response);
				return CompletedTask;
			}
		}
		CopyResponseStatusAndHeaders(httpContextBase, httpResponseMessage);
		if (httpResponseMessage.Content == null)
		{
			httpResponseMessage.Dispose();
			return CompletedTask;
		}
		_ = httpResponseMessage.Content.Headers.ContentLength;
		CopyHeaders(httpResponseMessage.Content.Headers, httpContextBase);
		return CreateErrorResponseAsyncCore(httpResponseMessage, response);
	}

	private static async Task CreateErrorResponseAsyncCore(HttpResponseMessage errorResponse, HttpResponseBase httpResponseBase)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			_ = num;
			_ = 0;
			try
			{
				await errorResponse.Content.CopyToAsync(httpResponseBase.OutputStream).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				CreateEmptyErrorResponse(httpResponseBase);
			}
		}
		finally
		{
			errorResponse.Dispose();
		}
	}

	private static void CreateEmptyErrorResponse(HttpResponseBase httpResponseBase)
	{
		ClearContentAndHeaders(httpResponseBase);
		httpResponseBase.StatusCode = 500;
		httpResponseBase.SuppressContent = true;
	}

	private static void ClearContentAndHeaders(HttpResponseBase httpResponseBase)
	{
		httpResponseBase.Clear();
		httpResponseBase.ClearHeaders();
	}

	private static void CopyResponseStatusAndHeaders(HttpContextBase httpContextBase, HttpResponseMessage response)
	{
		HttpResponseBase response2 = httpContextBase.Response;
		response2.StatusCode = (int)response.StatusCode;
		response2.StatusDescription = response.ReasonPhrase;
		response2.TrySkipIisCustomErrors = true;
		CopyHeaders(response.Headers, httpContextBase);
	}

	private void ThrowIfNotFlighted()
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new NullReferenceException("spContext");
		}
		if (!SearchAdminUtils.IsSpo() || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveMiddleTier))
		{
			throw new NotImplementedException();
		}
	}

	private static void ThrowIfNotAuthorized()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Dependency-Authentication", TaggingUtilities.ReserveTag(17904851u), TaggingUtilities.ReserveTag(17904852u), TaggingUtilities.ReserveTag(17904853u), (SPLogType)0);
		SPContext current = SPContext.Current;
		if (current == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17904854u), "SPContext is null");
			throw new NullReferenceException("spContext");
		}
		if (current.Web.CurrentUser == null)
		{
			string text = "Access denied calling DelveApi";
			ULS.SendTraceTag(7123482u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, text);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17904855u), text);
			throw new UnauthorizedAccessException();
		}
		sPReliabilityMonitor.Success();
	}

	private void SetRequestMethodOverride(HttpRequestMessage request)
	{
		ULS.SendTraceTag(16848987u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "DelveApiService:SetRequestMethodOverride Setting method override.");
		if (request.Method == HttpMethod.Post && request.Headers.Contains("X-HTTP-Method-Override"))
		{
			string text = request.Headers.GetValues("X-HTTP-Method-Override").FirstOrDefault();
			ULS.SendTraceTag(16848988u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "DelveApiService:SetRequestMethodOverride override method:[{0}].", text);
			if (text != null && overridableMethods.Contains(text, StringComparer.InvariantCultureIgnoreCase))
			{
				request.Method = new HttpMethod(text);
			}
		}
	}
}
