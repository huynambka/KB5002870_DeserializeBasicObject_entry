using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData.Batch;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter.Deserialization;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;
using Microsoft.OData.UriParser.Aggregation;

namespace System.Web.OData.Formatter;

public class ODataMediaTypeFormatter : MediaTypeFormatter
{
	private readonly ODataVersion _version;

	private readonly IEnumerable<ODataPayloadKind> _payloadKinds;

	private readonly ODataDeserializerProvider _deserializerProvider;

	private readonly ODataSerializerProvider _serializerProvider;

	private HttpRequestMessage _request;

	public ODataSerializerProvider SerializerProvider => _serializerProvider;

	public ODataDeserializerProvider DeserializerProvider => _deserializerProvider;

	public Func<HttpRequestMessage, Uri> BaseAddressFactory { get; set; }

	public HttpRequestMessage Request
	{
		get
		{
			return _request;
		}
		set
		{
			EnsureRequestContainer(value);
			_request = value;
		}
	}

	public ODataMediaTypeFormatter(IEnumerable<ODataPayloadKind> payloadKinds)
		: this(ODataDeserializerProviderProxy.Instance, ODataSerializerProviderProxy.Instance, payloadKinds)
	{
	}

	public ODataMediaTypeFormatter(ODataDeserializerProvider deserializerProvider, ODataSerializerProvider serializerProvider, IEnumerable<ODataPayloadKind> payloadKinds)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (deserializerProvider == null)
		{
			throw Error.ArgumentNull("deserializerProvider");
		}
		if (serializerProvider == null)
		{
			throw Error.ArgumentNull("serializerProvider");
		}
		if (payloadKinds == null)
		{
			throw Error.ArgumentNull("payloadKinds");
		}
		_deserializerProvider = deserializerProvider;
		_serializerProvider = serializerProvider;
		_payloadKinds = payloadKinds;
		_version = (ODataVersion)0;
	}

	internal ODataMediaTypeFormatter(ODataMediaTypeFormatter formatter, ODataVersion version, HttpRequestMessage request)
		: base((MediaTypeFormatter)(object)formatter)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		_serializerProvider = formatter._serializerProvider;
		_deserializerProvider = formatter._deserializerProvider;
		_payloadKinds = formatter._payloadKinds;
		_version = version;
		Request = request;
		if (_serializerProvider.GetType() == typeof(ODataSerializerProviderProxy))
		{
			_serializerProvider = new ODataSerializerProviderProxy
			{
				RequestContainer = request.GetRequestContainer()
			};
		}
		if (_deserializerProvider.GetType() == typeof(ODataDeserializerProviderProxy))
		{
			_deserializerProvider = new ODataDeserializerProviderProxy
			{
				RequestContainer = request.GetRequestContainer()
			};
		}
	}

	public override MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		((MediaTypeFormatter)this).GetPerRequestFormatterInstance(type, request, mediaType);
		if (Request != null && Request == request)
		{
			return (MediaTypeFormatter)(object)this;
		}
		ODataVersion oDataResponseVersion = GetODataResponseVersion(request);
		return (MediaTypeFormatter)(object)new ODataMediaTypeFormatter(this, oDataResponseVersion, request);
	}

	public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (headers == null)
		{
			throw Error.ArgumentNull("headers");
		}
		if (mediaType != null)
		{
			if (mediaType.MediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase) && !mediaType.Parameters.Any((NameValueHeaderValue p) => p.Name.Equals("odata.metadata", StringComparison.OrdinalIgnoreCase)))
			{
				mediaType.Parameters.Add(new NameValueHeaderValue("odata.metadata", "minimal"));
			}
			headers.ContentType = (MediaTypeHeaderValue)((ICloneable)mediaType).Clone();
		}
		else
		{
			((MediaTypeFormatter)this).SetDefaultContentHeaders(type, headers, mediaType);
		}
		if (headers.ContentType != null && !Request.Headers.AcceptCharset.Any((StringWithQualityHeaderValue cs) => cs.Value.Equals(headers.ContentType.CharSet, StringComparison.OrdinalIgnoreCase)))
		{
			headers.ContentType.CharSet = string.Empty;
		}
		headers.TryAddWithoutValidation("OData-Version", ODataUtils.ODataVersionToString(_version));
	}

	public override bool CanReadType(Type type)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (Request != null)
		{
			IEdmModel model = Request.GetModel();
			IEdmTypeReference expectedPayloadType;
			ODataDeserializer deserializer = GetDeserializer(type, Request.ODataProperties().Path, model, _deserializerProvider, out expectedPayloadType);
			if (deserializer != null)
			{
				return _payloadKinds.Contains(deserializer.ODataPayloadKind);
			}
		}
		return false;
	}

	public override bool CanWriteType(Type type)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (Request != null)
		{
			Type elementType;
			ODataPayloadKind? val = ((!typeof(IEdmObject).IsAssignableFrom(type) && (!type.IsCollection(out elementType) || !typeof(IEdmObject).IsAssignableFrom(elementType))) ? GetClrObjectResponsePayloadKind(type) : GetEdmObjectPayloadKind(type));
			if (val.HasValue)
			{
				return _payloadKinds.Contains(val.Value);
			}
			return false;
		}
		return false;
	}

	public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (readStream == null)
		{
			throw Error.ArgumentNull("readStream");
		}
		if (Request == null)
		{
			throw Error.InvalidOperation(SRResources.ReadFromStreamAsyncMustHaveRequest);
		}
		try
		{
			return Task.FromResult(ReadFromStream(type, readStream, content, formatterLogger));
		}
		catch (Exception exception)
		{
			return TaskHelpers.FromError<object>(exception);
		}
	}

	private ODataPayloadKind? GetClrObjectResponsePayloadKind(Type type)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(SingleResult<>))
		{
			type = type.GetGenericArguments()[0];
		}
		return _serializerProvider.GetODataPayloadSerializer(type, Request)?.ODataPayloadKind;
	}

	private object ReadFromStream(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		HttpContentHeaders httpContentHeaders = content?.Headers;
		if (httpContentHeaders == null || httpContentHeaders.ContentLength == 0)
		{
			return MediaTypeFormatter.GetDefaultValueForType(type);
		}
		IEdmModel model = Request.GetModel();
		IEdmTypeReference expectedPayloadType;
		ODataDeserializer deserializer = GetDeserializer(type, Request.ODataProperties().Path, model, _deserializerProvider, out expectedPayloadType);
		if (deserializer == null)
		{
			throw Error.Argument("type", SRResources.FormatterReadIsNotSupportedForType, type.FullName, ((object)this).GetType().FullName);
		}
		try
		{
			ODataMessageReaderSettings readerSettings = Request.GetReaderSettings();
			readerSettings.BaseUri = GetBaseAddressInternal(Request);
			readerSettings.Validations = (ValidationKinds)(readerSettings.Validations & -3);
			ODataMessageWrapper oDataMessageWrapper = new ODataMessageWrapper(readStream, httpContentHeaders, Request.GetODataContentIdMapping());
			oDataMessageWrapper.Container = Request.GetRequestContainer();
			IODataRequestMessage val = (IODataRequestMessage)(object)oDataMessageWrapper;
			ODataMessageReader val2 = new ODataMessageReader(val, readerSettings, model);
			HttpRequestMessageExtensions.RegisterForDispose(Request, (IDisposable)val2);
			ODataPath path = Request.ODataProperties().Path;
			ODataDeserializerContext oDataDeserializerContext = new ODataDeserializerContext();
			oDataDeserializerContext.Path = path;
			oDataDeserializerContext.Model = model;
			oDataDeserializerContext.Request = Request;
			oDataDeserializerContext.ResourceType = type;
			oDataDeserializerContext.ResourceEdmType = expectedPayloadType;
			oDataDeserializerContext.RequestContext = HttpRequestMessageExtensions.GetRequestContext(Request);
			ODataDeserializerContext readContext = oDataDeserializerContext;
			return deserializer.Read(val2, type, readContext);
		}
		catch (Exception ex)
		{
			if (formatterLogger == null)
			{
				throw;
			}
			formatterLogger.LogError(string.Empty, ex);
			return MediaTypeFormatter.GetDefaultValueForType(type);
		}
	}

	public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext, CancellationToken cancellationToken)
	{
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (writeStream == null)
		{
			throw Error.ArgumentNull("writeStream");
		}
		if (Request == null)
		{
			throw Error.InvalidOperation(SRResources.WriteToStreamAsyncMustHaveRequest);
		}
		if (cancellationToken.IsCancellationRequested)
		{
			return TaskHelpers.Canceled();
		}
		HttpContentHeaders contentHeaders = content?.Headers;
		try
		{
			WriteToStream(type, value, writeStream, content, contentHeaders);
			return TaskHelpers.Completed();
		}
		catch (Exception exception)
		{
			return TaskHelpers.FromError(exception);
		}
	}

	private void WriteToStream(Type type, object value, Stream writeStream, HttpContent content, HttpContentHeaders contentHeaders)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected O, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Invalid comparison between Unknown and I4
		IEdmModel model = Request.GetModel();
		if (model == null)
		{
			throw Error.InvalidOperation(SRResources.RequestMustHaveModel);
		}
		ODataSerializer serializer = GetSerializer(type, value, _serializerProvider);
		UrlHelper val = (UrlHelper)(((object)HttpRequestMessageExtensions.GetUrlHelper(Request)) ?? ((object)new UrlHelper(Request)));
		ODataPath path = Request.ODataProperties().Path;
		IEdmNavigationSource navigationSource = path?.NavigationSource;
		HttpConfiguration configuration = HttpRequestMessageExtensions.GetConfiguration(Request);
		if (configuration == null)
		{
			throw Error.InvalidOperation(SRResources.RequestMustContainConfiguration);
		}
		string requestPreferHeader = RequestPreferenceHelpers.GetRequestPreferHeader(Request);
		string text = null;
		if (!string.IsNullOrEmpty(requestPreferHeader))
		{
			ODataMessageWrapper oDataMessageWrapper = new ODataMessageWrapper(writeStream, content.Headers);
			oDataMessageWrapper.SetHeader("Prefer", requestPreferHeader);
			text = ODataMessageExtensions.PreferHeader((IODataRequestMessage)(object)oDataMessageWrapper).AnnotationFilter;
		}
		ODataMessageWrapper oDataMessageWrapper2 = new ODataMessageWrapper(writeStream, content.Headers);
		oDataMessageWrapper2.Container = Request.GetRequestContainer();
		ODataMessageWrapper oDataMessageWrapper3 = oDataMessageWrapper2;
		IODataResponseMessage val2 = (IODataResponseMessage)(object)oDataMessageWrapper3;
		if (text != null)
		{
			ODataMessageExtensions.PreferenceAppliedHeader(val2).AnnotationFilter = text;
		}
		Uri baseAddressInternal = GetBaseAddressInternal(Request);
		ODataMessageWriterSettings writerSettings = Request.GetWriterSettings();
		writerSettings.BaseUri = baseAddressInternal;
		writerSettings.Version = _version;
		writerSettings.Validations = (ValidationKinds)(writerSettings.Validations & -3);
		string text2 = val.CreateODataLink((ODataPathSegment)MetadataSegment.Instance);
		if (text2 == null)
		{
			throw new SerializationException(SRResources.UnableToDetermineMetadataUrl);
		}
		ODataUri val3 = new ODataUri();
		val3.ServiceRoot = baseAddressInternal;
		val3.SelectAndExpand = Request.ODataProperties().SelectExpandClause;
		val3.Apply = Request.ODataProperties().ApplyClause;
		val3.Path = ((path == null || IsOperationPath(path)) ? null : path.ODLPath);
		writerSettings.ODataUri = val3;
		MediaTypeHeaderValue contentType = null;
		if (contentHeaders != null && contentHeaders.ContentType != null)
		{
			contentType = contentHeaders.ContentType;
		}
		ODataMessageWriter val4 = new ODataMessageWriter(val2, writerSettings, model);
		try
		{
			ODataSerializerContext oDataSerializerContext = new ODataSerializerContext();
			oDataSerializerContext.Request = Request;
			oDataSerializerContext.RequestContext = HttpRequestMessageExtensions.GetRequestContext(Request);
			oDataSerializerContext.Url = val;
			oDataSerializerContext.NavigationSource = navigationSource;
			oDataSerializerContext.Model = model;
			oDataSerializerContext.RootElementName = GetRootElementName(path) ?? "root";
			oDataSerializerContext.SkipExpensiveAvailabilityChecks = (int)serializer.ODataPayloadKind == 0;
			oDataSerializerContext.Path = path;
			oDataSerializerContext.MetadataLevel = ODataMediaTypes.GetMetadataLevel(contentType);
			oDataSerializerContext.SelectExpandClause = Request.ODataProperties().SelectExpandClause;
			ODataSerializerContext writeContext = oDataSerializerContext;
			serializer.WriteObject(value, type, val4, writeContext);
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
	}

	private ODataPayloadKind? GetEdmObjectPayloadKind(Type type)
	{
		if (ODataCountMediaTypeMapping.IsCountRequest(Request))
		{
			return (ODataPayloadKind)5;
		}
		if (type.IsCollection(out var elementType))
		{
			if (typeof(IEdmComplexObject).IsAssignableFrom(elementType) || typeof(IEdmEnumObject).IsAssignableFrom(elementType))
			{
				return (ODataPayloadKind)7;
			}
			if (typeof(IEdmEntityObject).IsAssignableFrom(elementType))
			{
				return (ODataPayloadKind)0;
			}
			if (typeof(IEdmChangedObject).IsAssignableFrom(elementType))
			{
				return (ODataPayloadKind)14;
			}
		}
		else
		{
			if (typeof(IEdmComplexObject).IsAssignableFrom(elementType) || typeof(IEdmEnumObject).IsAssignableFrom(elementType))
			{
				return (ODataPayloadKind)2;
			}
			if (typeof(IEdmEntityObject).IsAssignableFrom(elementType))
			{
				return (ODataPayloadKind)1;
			}
		}
		return null;
	}

	private ODataDeserializer GetDeserializer(Type type, ODataPath path, IEdmModel model, ODataDeserializerProvider deserializerProvider, out IEdmTypeReference expectedPayloadType)
	{
		expectedPayloadType = GetExpectedPayloadType(type, path, model);
		ODataDeserializer oDataDeserializer = deserializerProvider.GetODataDeserializer(type, Request);
		if (oDataDeserializer == null && expectedPayloadType != null)
		{
			oDataDeserializer = deserializerProvider.GetEdmTypeDeserializer(expectedPayloadType);
		}
		return oDataDeserializer;
	}

	private ODataSerializer GetSerializer(Type type, object value, ODataSerializerProvider serializerProvider)
	{
		ODataSerializer oDataSerializer;
		if (value is IEdmObject edmObject)
		{
			IEdmTypeReference edmType = edmObject.GetEdmType();
			if (edmType == null)
			{
				throw new SerializationException(Error.Format(SRResources.EdmTypeCannotBeNull, edmObject.GetType().FullName, typeof(IEdmObject).Name));
			}
			oDataSerializer = serializerProvider.GetEdmTypeSerializer(edmType);
			if (oDataSerializer == null)
			{
				string message = Error.Format(SRResources.TypeCannotBeSerialized, ToTraceStringExtensionMethods.ToTraceString(edmType), typeof(ODataMediaTypeFormatter).Name);
				throw new SerializationException(message);
			}
		}
		else
		{
			ApplyClause applyClause = Request.ODataProperties().ApplyClause;
			if (applyClause == null)
			{
				type = ((value == null) ? type : value.GetType());
			}
			oDataSerializer = serializerProvider.GetODataPayloadSerializer(type, Request);
			if (oDataSerializer == null)
			{
				string message2 = Error.Format(SRResources.TypeCannotBeSerialized, type.Name, typeof(ODataMediaTypeFormatter).Name);
				throw new SerializationException(message2);
			}
		}
		return oDataSerializer;
	}

	private static string GetRootElementName(ODataPath path)
	{
		if (path != null)
		{
			ODataPathSegment val = path.Segments.LastOrDefault();
			if (val != null)
			{
				OperationSegment val2 = (OperationSegment)(object)((val is OperationSegment) ? val : null);
				if (val2 != null)
				{
					IEdmOperation obj = val2.Operations.Single();
					IEdmAction val3 = (IEdmAction)(object)((obj is IEdmAction) ? obj : null);
					if (val3 != null)
					{
						return ((IEdmNamedElement)val3).Name;
					}
				}
				PropertySegment val4 = (PropertySegment)(object)((val is PropertySegment) ? val : null);
				if (val4 != null)
				{
					return ((IEdmNamedElement)val4.Property).Name;
				}
			}
		}
		return null;
	}

	internal static bool TryGetInnerTypeForDelta(ref Type type)
	{
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Delta<>))
		{
			type = type.GetGenericArguments()[0];
			return true;
		}
		return false;
	}

	internal static IEdmTypeReference GetExpectedPayloadType(Type type, ODataPath path, IEdmModel model)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		IEdmTypeReference val = null;
		if (typeof(IEdmObject).IsAssignableFrom(type))
		{
			IEdmType edmType = path.EdmType;
			if (edmType != null)
			{
				val = edmType.ToEdmTypeReference(isNullable: false);
				if ((int)ExtensionMethods.TypeKind(val) == 4)
				{
					IEdmTypeReference val2 = ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(val));
					if (EdmTypeSemantics.IsEntity(val2))
					{
						val = val2;
					}
				}
			}
		}
		else
		{
			TryGetInnerTypeForDelta(ref type);
			val = model.GetEdmTypeReference(type);
		}
		return val;
	}

	private Uri GetBaseAddressInternal(HttpRequestMessage request)
	{
		if (BaseAddressFactory != null)
		{
			return BaseAddressFactory(request);
		}
		return GetDefaultBaseAddress(request);
	}

	public static Uri GetDefaultBaseAddress(HttpRequestMessage request)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		UrlHelper urlHelper = (UrlHelper)(((object)HttpRequestMessageExtensions.GetUrlHelper(request)) ?? ((object)new UrlHelper(request)));
		string text = urlHelper.CreateODataLink();
		if (text == null)
		{
			throw new SerializationException(SRResources.UnableToDetermineBaseUrl);
		}
		if (text[text.Length - 1] == '/')
		{
			return new Uri(text);
		}
		return new Uri(text + '/');
	}

	internal static ODataVersion GetODataResponseVersion(HttpRequestMessage request)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		HttpRequestMessageProperties httpRequestMessageProperties = request.ODataProperties();
		return (ODataVersion)(((_003F?)httpRequestMessageProperties.ODataMaxServiceVersion) ?? ((_003F?)httpRequestMessageProperties.ODataServiceVersion) ?? 0);
	}

	private static bool IsOperationPath(ODataPath path)
	{
		if (path == null)
		{
			return false;
		}
		foreach (ODataPathSegment segment in path.Segments)
		{
			if (segment is OperationSegment || segment is OperationImportSegment)
			{
				return true;
			}
		}
		return false;
	}

	private void EnsureRequestContainer(HttpRequestMessage request)
	{
		if (_serializerProvider is ODataSerializerProviderProxy { RequestContainer: null } oDataSerializerProviderProxy)
		{
			oDataSerializerProviderProxy.RequestContainer = request.GetRequestContainer();
		}
		if (_deserializerProvider is ODataDeserializerProviderProxy { RequestContainer: null } oDataDeserializerProviderProxy)
		{
			oDataDeserializerProviderProxy.RequestContainer = request.GetRequestContainer();
		}
	}
}
