using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.Hosting;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Web.Http.Results;
using System.Web.Http.Routing;

namespace System.Net.Http;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HttpRequestMessageExtensions
{
	public static HttpConfiguration GetConfiguration(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		HttpRequestContext requestContext = request.GetRequestContext();
		if (requestContext != null)
		{
			return requestContext.Configuration;
		}
		return request.LegacyGetConfiguration();
	}

	internal static HttpConfiguration LegacyGetConfiguration(this HttpRequestMessage request)
	{
		return request.GetProperty<HttpConfiguration>(HttpPropertyKeys.HttpConfigurationKey);
	}

	public static void SetConfiguration(this HttpRequestMessage request, HttpConfiguration configuration)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		HttpRequestContext requestContext = request.GetRequestContext();
		if (requestContext != null)
		{
			requestContext.Configuration = configuration;
		}
		request.Properties[HttpPropertyKeys.HttpConfigurationKey] = configuration;
	}

	public static IDependencyScope GetDependencyScope(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (!request.Properties.TryGetValue<IDependencyScope>(HttpPropertyKeys.DependencyScope, out var value))
		{
			IDependencyResolver dependencyResolver = request.GetConfiguration().DependencyResolver;
			value = dependencyResolver.BeginScope();
			if (value == null)
			{
				throw Error.InvalidOperation(SRResources.DependencyResolver_BeginScopeReturnsNull, dependencyResolver.GetType().Name);
			}
			request.Properties[HttpPropertyKeys.DependencyScope] = value;
			request.RegisterForDispose(value);
		}
		return value;
	}

	public static HttpRequestContext GetRequestContext(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.GetProperty<HttpRequestContext>(HttpPropertyKeys.RequestContextKey);
	}

	public static void SetRequestContext(this HttpRequestMessage request, HttpRequestContext context)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (context == null)
		{
			throw Error.ArgumentNull("context");
		}
		request.Properties[HttpPropertyKeys.RequestContextKey] = context;
	}

	public static SynchronizationContext GetSynchronizationContext(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.GetProperty<SynchronizationContext>(HttpPropertyKeys.SynchronizationContextKey);
	}

	internal static void SetSynchronizationContext(this HttpRequestMessage request, SynchronizationContext synchronizationContext)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		request.Properties[HttpPropertyKeys.SynchronizationContextKey] = synchronizationContext;
	}

	public static X509Certificate2 GetClientCertificate(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		HttpRequestContext requestContext = request.GetRequestContext();
		if (requestContext != null)
		{
			return requestContext.ClientCertificate;
		}
		return request.LegacyGetClientCertificate();
	}

	internal static X509Certificate2 LegacyGetClientCertificate(this HttpRequestMessage request)
	{
		X509Certificate2 value = null;
		if (!request.Properties.TryGetValue<X509Certificate2>(HttpPropertyKeys.ClientCertificateKey, out value) && request.Properties.TryGetValue<Func<HttpRequestMessage, X509Certificate2>>(HttpPropertyKeys.RetrieveClientCertificateDelegateKey, out var value2))
		{
			value = value2(request);
			if (value != null)
			{
				request.Properties.Add(HttpPropertyKeys.ClientCertificateKey, value);
			}
		}
		return value;
	}

	public static IHttpRouteData GetRouteData(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		HttpRequestContext requestContext = request.GetRequestContext();
		if (requestContext != null)
		{
			return requestContext.RouteData;
		}
		return request.LegacyGetRouteData();
	}

	internal static IHttpRouteData LegacyGetRouteData(this HttpRequestMessage request)
	{
		return request.GetProperty<IHttpRouteData>(HttpPropertyKeys.HttpRouteDataKey);
	}

	public static void SetRouteData(this HttpRequestMessage request, IHttpRouteData routeData)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (routeData == null)
		{
			throw Error.ArgumentNull("routeData");
		}
		HttpRequestContext requestContext = request.GetRequestContext();
		if (requestContext != null)
		{
			requestContext.RouteData = routeData;
		}
		request.Properties[HttpPropertyKeys.HttpRouteDataKey] = routeData;
	}

	public static HttpActionDescriptor GetActionDescriptor(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.GetProperty<HttpActionDescriptor>(HttpPropertyKeys.HttpActionDescriptorKey);
	}

	internal static void SetActionDescriptor(this HttpRequestMessage request, HttpActionDescriptor actionDescriptor)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		request.Properties[HttpPropertyKeys.HttpActionDescriptorKey] = actionDescriptor;
	}

	private static T GetProperty<T>(this HttpRequestMessage request, string key)
	{
		request.Properties.TryGetValue<T>(key, out var value);
		return value;
	}

	public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, InvalidByteRangeException invalidByteRangeException)
	{
		if (invalidByteRangeException == null)
		{
			throw Error.ArgumentNull("invalidByteRangeException");
		}
		HttpResponseMessage httpResponseMessage = request.CreateErrorResponse(HttpStatusCode.RequestedRangeNotSatisfiable, (Exception)(object)invalidByteRangeException);
		httpResponseMessage.Content.Headers.ContentRange = invalidByteRangeException.ContentRange;
		return httpResponseMessage;
	}

	public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, string message)
	{
		return request.CreateErrorResponse(statusCode, new HttpError(message));
	}

	internal static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, string message, string messageDetail)
	{
		return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => (!includeErrorDetail) ? new HttpError(message) : new HttpError(message, messageDetail));
	}

	public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, string message, Exception exception)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => new HttpError(exception, includeErrorDetail)
		{
			Message = message
		});
	}

	public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, Exception exception)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => new HttpError(exception, includeErrorDetail));
	}

	public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, ModelStateDictionary modelState)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => new HttpError(modelState, includeErrorDetail));
	}

	public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, HttpError error)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => error);
	}

	private static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, Func<bool, HttpError> errorCreator)
	{
		HttpConfiguration configuration = request.GetConfiguration();
		HttpError value = errorCreator(request.ShouldIncludeErrorDetail());
		if (configuration == null)
		{
			using (HttpConfiguration configuration2 = new HttpConfiguration())
			{
				return request.CreateResponse(statusCode, value, configuration2);
			}
		}
		return request.CreateResponse(statusCode, value, configuration);
	}

	public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, T value)
	{
		return request.CreateResponse(HttpStatusCode.OK, value, (HttpConfiguration)null);
	}

	public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value)
	{
		return request.CreateResponse(statusCode, value, (HttpConfiguration)null);
	}

	public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, HttpConfiguration configuration)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		configuration = configuration ?? request.GetConfiguration();
		if (configuration == null)
		{
			throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoConfiguration);
		}
		IContentNegotiator contentNegotiator = configuration.Services.GetContentNegotiator();
		if (contentNegotiator == null)
		{
			throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoContentNegotiator, typeof(IContentNegotiator).FullName);
		}
		IEnumerable<MediaTypeFormatter> formatters = (IEnumerable<MediaTypeFormatter>)configuration.Formatters;
		return NegotiatedContentResult<T>.Execute(statusCode, value, contentNegotiator, request, formatters);
	}

	public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, string mediaType)
	{
		return request.CreateResponse(statusCode, value, new MediaTypeHeaderValue(mediaType));
	}

	public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, MediaTypeHeaderValue mediaType)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (mediaType == null)
		{
			throw Error.ArgumentNull("mediaType");
		}
		HttpConfiguration configuration = request.GetConfiguration();
		if (configuration == null)
		{
			throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoConfiguration);
		}
		MediaTypeFormatter val = configuration.Formatters.FindWriter(typeof(T), mediaType);
		if (val == null)
		{
			throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoMatchingFormatter, mediaType, typeof(T).Name);
		}
		return request.CreateResponse(statusCode, value, val, mediaType);
	}

	public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, MediaTypeFormatter formatter)
	{
		return request.CreateResponse(statusCode, value, formatter, (MediaTypeHeaderValue)null);
	}

	public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, MediaTypeFormatter formatter, string mediaType)
	{
		MediaTypeHeaderValue mediaType2 = ((mediaType != null) ? new MediaTypeHeaderValue(mediaType) : null);
		return request.CreateResponse(statusCode, value, formatter, mediaType2);
	}

	public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (formatter == null)
		{
			throw Error.ArgumentNull("formatter");
		}
		return FormattedContentResult<T>.Execute(statusCode, value, formatter, mediaType, request);
	}

	public static void RegisterForDispose(this HttpRequestMessage request, IDisposable resource)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (resource != null)
		{
			List<IDisposable> registeredResourcesForDispose = GetRegisteredResourcesForDispose(request);
			registeredResourcesForDispose.Add(resource);
		}
	}

	public static void RegisterForDispose(this HttpRequestMessage request, IEnumerable<IDisposable> resources)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (resources == null)
		{
			throw Error.ArgumentNull("resources");
		}
		List<IDisposable> registeredResourcesForDispose = GetRegisteredResourcesForDispose(request);
		foreach (IDisposable resource in resources)
		{
			if (resource != null)
			{
				registeredResourcesForDispose.Add(resource);
			}
		}
	}

	public static void DisposeRequestResources(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (!request.Properties.TryGetValue<List<IDisposable>>(HttpPropertyKeys.DisposableRequestResourcesKey, out var value))
		{
			return;
		}
		foreach (IDisposable item in value)
		{
			try
			{
				item.Dispose();
			}
			catch
			{
			}
		}
		value.Clear();
	}

	public static Guid GetCorrelationId(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (!request.Properties.TryGetValue<Guid>(HttpPropertyKeys.RequestCorrelationKey, out var value))
		{
			value = Trace.CorrelationManager.ActivityId;
			if (value == Guid.Empty)
			{
				value = Guid.NewGuid();
			}
			request.Properties.Add(HttpPropertyKeys.RequestCorrelationKey, value);
		}
		return value;
	}

	public static IEnumerable<KeyValuePair<string, string>> GetQueryNameValuePairs(this HttpRequestMessage request)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		Uri requestUri = request.RequestUri;
		if (requestUri == null || string.IsNullOrEmpty(requestUri.Query))
		{
			return Enumerable.Empty<KeyValuePair<string, string>>();
		}
		request.Properties.TryGetValue<IEnumerable<KeyValuePair<string, string>>>(HttpPropertyKeys.RequestQueryNameValuePairsKey, out var value);
		request.Properties.TryGetValue<string>(HttpPropertyKeys.CachedRequestQueryKey, out var value2);
		if (value == null || (value2 != null && !object.ReferenceEquals(value2, requestUri.Query ?? string.Empty)))
		{
			FormDataCollection formData = new FormDataCollection(requestUri);
			value = formData.GetJQueryNameValuePairs().ToArray();
			request.Properties[HttpPropertyKeys.RequestQueryNameValuePairsKey] = value;
			request.Properties[HttpPropertyKeys.CachedRequestQueryKey] = requestUri.Query ?? string.Empty;
		}
		return value;
	}

	public static UrlHelper GetUrlHelper(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		HttpRequestContext requestContext = request.GetRequestContext();
		if (requestContext != null)
		{
			return requestContext.Url;
		}
		return new UrlHelper(request);
	}

	public static bool IsLocal(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.GetRequestContext()?.IsLocal ?? request.LegacyIsLocal();
	}

	internal static bool LegacyIsLocal(this HttpRequestMessage request)
	{
		return request.GetProperty<Lazy<bool>>(HttpPropertyKeys.IsLocalKey)?.Value ?? false;
	}

	public static bool IsBatchRequest(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.GetProperty<bool>(HttpPropertyKeys.IsBatchRequest);
	}

	public static bool ShouldIncludeErrorDetail(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return request.GetRequestContext()?.IncludeErrorDetail ?? request.LegacyShouldIncludeErrorDetail();
	}

	internal static bool LegacyShouldIncludeErrorDetail(this HttpRequestMessage request)
	{
		HttpConfiguration configuration = request.GetConfiguration();
		IncludeErrorDetailPolicy includeErrorDetailPolicy = IncludeErrorDetailPolicy.Default;
		if (configuration != null)
		{
			includeErrorDetailPolicy = configuration.IncludeErrorDetailPolicy;
		}
		switch (includeErrorDetailPolicy)
		{
		case IncludeErrorDetailPolicy.Default:
		{
			Lazy<bool> property = request.GetProperty<Lazy<bool>>(HttpPropertyKeys.IncludeErrorDetailKey);
			if (property != null)
			{
				return property.Value;
			}
			goto case IncludeErrorDetailPolicy.LocalOnly;
		}
		case IncludeErrorDetailPolicy.LocalOnly:
			return request.IsLocal();
		case IncludeErrorDetailPolicy.Always:
			return true;
		default:
			return false;
		}
	}

	public static IEnumerable<IDisposable> GetResourcesForDisposal(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return GetRegisteredResourcesForDispose(request);
	}

	private static List<IDisposable> GetRegisteredResourcesForDispose(HttpRequestMessage request)
	{
		if (!request.Properties.TryGetValue<List<IDisposable>>(HttpPropertyKeys.DisposableRequestResourcesKey, out var value))
		{
			value = new List<IDisposable>();
			request.Properties[HttpPropertyKeys.DisposableRequestResourcesKey] = value;
		}
		return value;
	}
}
