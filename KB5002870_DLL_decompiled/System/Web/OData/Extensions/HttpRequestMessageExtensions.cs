using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Deserialization;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using System.Web.OData.Routing.Conventions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Extensions;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HttpRequestMessageExtensions
{
	private const string PropertiesKey = "System.Web.OData.Properties";

	private const string RequestContainerKey = "System.Web.OData.RequestContainer";

	private const string RequestScopeKey = "System.Web.OData.RequestScope";

	public static HttpRequestMessageProperties ODataProperties(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		HttpRequestMessageProperties httpRequestMessageProperties;
		if (request.Properties.TryGetValue("System.Web.OData.Properties", out var value))
		{
			httpRequestMessageProperties = value as HttpRequestMessageProperties;
		}
		else
		{
			httpRequestMessageProperties = new HttpRequestMessageProperties(request);
			request.Properties["System.Web.OData.Properties"] = httpRequestMessageProperties;
		}
		return httpRequestMessageProperties;
	}

	public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, ODataError oDataError)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (HttpRequestMessageExtensions.ShouldIncludeErrorDetail(request))
		{
			return HttpRequestMessageExtensions.CreateResponse<ODataError>(request, statusCode, oDataError);
		}
		ODataError val = new ODataError();
		val.ErrorCode = oDataError.ErrorCode;
		val.Message = oDataError.Message;
		return HttpRequestMessageExtensions.CreateResponse<ODataError>(request, statusCode, val);
	}

	public static ETag GetETag(this HttpRequestMessage request, EntityTagHeaderValue entityTagHeaderValue)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (entityTagHeaderValue != null)
		{
			if (entityTagHeaderValue.Equals(EntityTagHeaderValue.Any))
			{
				ETag eTag = new ETag();
				eTag.IsAny = true;
				return eTag;
			}
			HttpConfiguration configuration = HttpRequestMessageExtensions.GetConfiguration(request);
			if (configuration == null)
			{
				throw Error.InvalidOperation(SRResources.RequestMustContainConfiguration);
			}
			IDictionary<string, object> source = configuration.GetETagHandler().ParseETag(entityTagHeaderValue) ?? new Dictionary<string, object>();
			IList<object> list = source.Select((KeyValuePair<string, object> property) => property.Value).AsList();
			ODataPath path = request.ODataProperties().Path;
			IEdmModel model = request.GetModel();
			IEdmNavigationSource navigationSource = path.NavigationSource;
			IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
			if (model != null && val != null)
			{
				IList<IEdmStructuralProperty> source2 = model.GetConcurrencyProperties(val).ToList();
				IList<string> list2 = (from c in source2
					orderby ((IEdmNamedElement)c).Name
					select ((IEdmNamedElement)c).Name).AsList();
				ETag eTag2 = new ETag();
				if (list.Count != list2.Count)
				{
					eTag2.IsWellFormed = false;
				}
				IEnumerable<KeyValuePair<string, object>> enumerable = list2.Zip(list, (string name, object value2) => new KeyValuePair<string, object>(name, value2));
				{
					foreach (KeyValuePair<string, object> nameValue in enumerable)
					{
						Func<IEdmStructuralProperty, bool> predicate = delegate(IEdmStructuralProperty e)
						{
							string name = ((IEdmNamedElement)e).Name;
							KeyValuePair<string, object> keyValuePair8 = nameValue;
							return name == keyValuePair8.Key;
						};
						Type clrType = EdmLibHelpers.GetClrType(((IEdmProperty)source2.SingleOrDefault(predicate)).Type, model);
						KeyValuePair<string, object> keyValuePair = nameValue;
						if (keyValuePair.Value != null)
						{
							KeyValuePair<string, object> keyValuePair2 = nameValue;
							Type type = keyValuePair2.Value.GetType();
							KeyValuePair<string, object> keyValuePair3 = nameValue;
							string key = keyValuePair3.Key;
							object value;
							if (!(type != clrType))
							{
								KeyValuePair<string, object> keyValuePair4 = nameValue;
								value = keyValuePair4.Value;
							}
							else
							{
								KeyValuePair<string, object> keyValuePair5 = nameValue;
								value = Convert.ChangeType(keyValuePair5.Value, clrType, CultureInfo.InvariantCulture);
							}
							eTag2[key] = value;
						}
						else
						{
							KeyValuePair<string, object> keyValuePair6 = nameValue;
							string key2 = keyValuePair6.Key;
							KeyValuePair<string, object> keyValuePair7 = nameValue;
							eTag2[key2] = keyValuePair7.Value;
						}
					}
					return eTag2;
				}
			}
		}
		return null;
	}

	public static ETag<TEntity> GetETag<TEntity>(this HttpRequestMessage request, EntityTagHeaderValue entityTagHeaderValue)
	{
		ETag eTag = request.GetETag(entityTagHeaderValue);
		if (eTag == null)
		{
			return null;
		}
		ETag<TEntity> eTag2 = new ETag<TEntity>();
		eTag2.ConcurrencyProperties = eTag.ConcurrencyProperties;
		eTag2.IsWellFormed = eTag.IsWellFormed;
		eTag2.IsAny = eTag.IsAny;
		return eTag2;
	}

	public static Uri GetNextPageLink(this HttpRequestMessage request, int pageSize)
	{
		if (request == null || request.RequestUri == null)
		{
			throw Error.ArgumentNull("request");
		}
		Uri requestUri = request.RequestUri;
		if (!requestUri.IsAbsoluteUri)
		{
			throw Error.ArgumentUriNotAbsolute("request", requestUri);
		}
		return GetNextPageLink(requestUri, HttpRequestMessageExtensions.GetQueryNameValuePairs(request), pageSize);
	}

	public static IServiceProvider GetRequestContainer(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (request.Properties.TryGetValue("System.Web.OData.RequestContainer", out var value))
		{
			return (IServiceProvider)value;
		}
		return request.CreateRequestContainer(null);
	}

	public static IServiceProvider CreateRequestContainer(this HttpRequestMessage request, string routeName)
	{
		if (request.Properties.ContainsKey("System.Web.OData.RequestContainer"))
		{
			throw Error.InvalidOperation(SRResources.RequestContainerAlreadyExists);
		}
		IServiceScope val = request.CreateRequestScope(routeName);
		IServiceProvider serviceProvider = val.ServiceProvider;
		request.Properties["System.Web.OData.RequestScope"] = val;
		request.Properties["System.Web.OData.RequestContainer"] = serviceProvider;
		return serviceProvider;
	}

	public static void DeleteRequestContainer(this HttpRequestMessage request, bool dispose)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		if (request.Properties.TryGetValue("System.Web.OData.RequestScope", out var value))
		{
			IServiceScope val = (IServiceScope)value;
			request.Properties.Remove("System.Web.OData.RequestScope");
			request.Properties.Remove("System.Web.OData.RequestContainer");
			if (dispose)
			{
				((IDisposable)val).Dispose();
			}
		}
	}

	public static IEdmModel GetModel(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return ServiceProviderServiceExtensions.GetRequiredService<IEdmModel>(request.GetRequestContainer());
	}

	public static ODataMessageWriterSettings GetWriterSettings(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return ServiceProviderServiceExtensions.GetRequiredService<ODataMessageWriterSettings>(request.GetRequestContainer());
	}

	public static ODataMessageReaderSettings GetReaderSettings(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return ServiceProviderServiceExtensions.GetRequiredService<ODataMessageReaderSettings>(request.GetRequestContainer());
	}

	public static IODataPathHandler GetPathHandler(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return ServiceProviderServiceExtensions.GetRequiredService<IODataPathHandler>(request.GetRequestContainer());
	}

	public static ODataSerializerProvider GetSerializerProvider(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return ServiceProviderServiceExtensions.GetRequiredService<ODataSerializerProvider>(request.GetRequestContainer());
	}

	public static ODataDeserializerProvider GetDeserializerProvider(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return ServiceProviderServiceExtensions.GetRequiredService<ODataDeserializerProvider>(request.GetRequestContainer());
	}

	public static IEnumerable<IODataRoutingConvention> GetRoutingConventions(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return ServiceProviderServiceExtensions.GetServices<IODataRoutingConvention>(request.GetRequestContainer());
	}

	internal static Uri GetNextPageLink(Uri requestUri, int pageSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		return GetNextPageLink(requestUri, (IEnumerable<KeyValuePair<string, string>>)new FormDataCollection(requestUri), pageSize);
	}

	internal static Uri GetNextPageLink(Uri requestUri, IEnumerable<KeyValuePair<string, string>> queryParameters, int pageSize)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = pageSize;
		foreach (KeyValuePair<string, string> queryParameter in queryParameters)
		{
			string key = queryParameter.Key;
			string text = queryParameter.Value;
			switch (key)
			{
			case "$top":
			{
				if (int.TryParse(text, out var result2))
				{
					text = (result2 - pageSize).ToString(CultureInfo.InvariantCulture);
				}
				break;
			}
			case "$skip":
			{
				if (int.TryParse(text, out var result))
				{
					num += result;
				}
				continue;
			}
			}
			key = ((key.Length <= 0 || key[0] != '$') ? Uri.EscapeDataString(key) : ('$' + Uri.EscapeDataString(key.Substring(1))));
			text = Uri.EscapeDataString(text);
			stringBuilder.Append(key);
			stringBuilder.Append('=');
			stringBuilder.Append(text);
			stringBuilder.Append('&');
		}
		stringBuilder.AppendFormat("$skip={0}", num);
		UriBuilder uriBuilder = new UriBuilder(requestUri);
		uriBuilder.Query = stringBuilder.ToString();
		UriBuilder uriBuilder2 = uriBuilder;
		return uriBuilder2.Uri;
	}

	private static IServiceProvider GetRootContainer(this HttpRequestMessage request, string routeName)
	{
		HttpConfiguration configuration = HttpRequestMessageExtensions.GetConfiguration(request);
		if (configuration == null)
		{
			throw Error.Argument("request", SRResources.RequestMustContainConfiguration);
		}
		if (routeName == null)
		{
			return configuration.GetNonODataRootContainer();
		}
		return configuration.GetODataRootContainer(routeName);
	}

	private static IServiceScope CreateRequestScope(this HttpRequestMessage request, string routeName)
	{
		return ServiceProviderServiceExtensions.GetRequiredService<IServiceScopeFactory>(request.GetRootContainer(routeName)).CreateScope();
	}
}
