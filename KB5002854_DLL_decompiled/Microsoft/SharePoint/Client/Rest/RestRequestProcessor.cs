using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Csdl;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Client.ServerRuntime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client.Rest;

internal class RestRequestProcessor : RestRequestProcessorBase, IRestRequestProcessor
{
	private class ObjectWithPathName
	{
		public object Value;

		public string PathName;

		public bool PureValue;

		public Type OfTypeFilter;

		public ObjectResultType ResultType;

		public bool IsVoid;
	}

	internal enum ObjectResultType
	{
		BuiltIn,
		Costructor,
		Property,
		FunctionMethod,
		ActionMethod,
		Resource
	}

	private class RequestODataObject
	{
		private string m_typeName;

		private IDictionary<string, ClientValue> m_clientValueProperties;

		public string TypeName => m_typeName;

		public IDictionary<string, ClientValue> ClientValueProperties => m_clientValueProperties;

		public RequestODataObject(string typeName, IDictionary<string, ClientValue> clientValueProperties)
		{
			m_typeName = typeName;
			m_clientValueProperties = clientValueProperties;
		}
	}

	private class RequestODataEntry : RequestODataObject
	{
		public RequestODataEntry(ODataEntry entry, IDictionary<string, ClientValue> clientValueProperties)
			: base(entry.TypeName, clientValueProperties)
		{
		}
	}

	private abstract class ODataItemBase
	{
		private ODataItem _item;

		public ODataItem Item => _item;

		protected ODataItemBase(ODataItem item)
		{
			_item = item;
		}
	}

	private sealed class ODataFeedWithEntries : ODataItemBase
	{
		public ODataFeed Feed
		{
			get
			{
				ODataItem item = base.Item;
				return (ODataFeed)(object)((item is ODataFeed) ? item : null);
			}
		}

		public IList<ODataEntryWithNavigationLinks> Entries { get; private set; }

		public ODataFeedWithEntries(ODataFeed item)
			: base((ODataItem)(object)item)
		{
			Entries = new List<ODataEntryWithNavigationLinks>();
		}
	}

	private sealed class ODataNavigationLinkWithItems : ODataItemBase
	{
		public ODataNavigationLink NavigationLink
		{
			get
			{
				ODataItem item = base.Item;
				return (ODataNavigationLink)(object)((item is ODataNavigationLink) ? item : null);
			}
		}

		public IList<ODataItemBase> NestedItems { get; private set; }

		public ODataNavigationLinkWithItems(ODataNavigationLink item)
			: base((ODataItem)(object)item)
		{
			NestedItems = new List<ODataItemBase>();
		}
	}

	private sealed class ODataEntryWithNavigationLinks : ODataItemBase
	{
		public ODataEntry Entry
		{
			get
			{
				ODataItem item = base.Item;
				return (ODataEntry)(object)((item is ODataEntry) ? item : null);
			}
		}

		public IList<ODataNavigationLinkWithItems> NavigationLinks { get; private set; }

		public ODataEntryWithNavigationLinks(ODataEntry item)
			: base((ODataItem)(object)item)
		{
			NavigationLinks = new List<ODataNavigationLinkWithItems>();
		}
	}

	private readonly string m_etagIfMatch;

	private readonly string m_etagIfNoneMatch;

	private readonly string m_originalPath;

	private Stream m_inputStream;

	private ClientServiceHost m_host;

	private string m_path;

	private NameValueCollection m_queryStrings;

	private ChunkStreamBuilder m_sb;

	private Stream m_outputStream;

	private string m_acceptHeaderValue;

	private string m_httpMethod;

	private IList<IDisposable> m_pendingDisposableQueue;

	private IDictionary<string, string> m_headers;

	private bool m_enforceDataValidation;

	private bool m_suppressEntityBody;

	private object m_resultEntity;

	private NamedClientValueCollection m_requestValues;

	private RESTfulQuery m_query;

	private RequestODataObject m_requestODataObject;

	private bool m_inputStreamAlreadyRead;

	private bool m_disposed;

	public string HttpMethod => m_httpMethod;

	public bool HasPostBody
	{
		get
		{
			if (!(m_httpMethod == "POST") && !(m_httpMethod == "PUT"))
			{
				return m_httpMethod == "PATCH";
			}
			return true;
		}
	}

	public NameValueCollection QueryStrings => m_queryStrings;

	public IDictionary<string, string> Headers => m_headers;

	public string OriginalPath => m_originalPath;

	internal RESTfulCreateOperationContext CreateOperationContext { get; private set; }

	internal RESTfulUpdateOperationContext UpdateOperationContext { get; private set; }

	internal override RESTfulCreateOperationContext RESTfulCreateOperationContext => CreateOperationContext;

	internal override RESTfulUpdateOperationContext RESTfulUpdateOperationContext => UpdateOperationContext;

	internal override bool EnforceDataValidation => m_enforceDataValidation;

	internal override NamedClientValueCollection RequestValues
	{
		get
		{
			if (m_requestValues == null)
			{
				base.ServiceHost.SendTraceTag(5805400u, TraceLevel.Error, "Invalid Request Values");
				throw new InvalidOperationException(Resources.GetString("InvalidRequestValue"));
			}
			return m_requestValues;
		}
	}

	internal override string RequestPath => OriginalPath;

	internal override NameValueCollection RequestQueryStrings => QueryStrings;

	internal object ResultEntity => m_resultEntity;

	public override bool StrongTypedExpandoField => false;

	public override bool CaseInsensitiveMemberName => true;

	public RestRequestProcessor(Stream inputStream, ClientServiceHost host, ProxyContext proxyContext, string httpMethod, string accept, string path, NameValueCollection queryStrings, string etagIfMatch, string etagIfNoneMatch, IDictionary<string, string> headers, IList<IDisposable> pendingDisposableQueue)
		: base(host, proxyContext)
	{
		if (host == null)
		{
			throw new ArgumentNullException("host");
		}
		if (string.IsNullOrEmpty(httpMethod))
		{
			throw new ArgumentNullException("httpMethod");
		}
		if (pendingDisposableQueue == null)
		{
			throw new ArgumentNullException("pendingDisposableQueue");
		}
		RESTfulRequestInfo originalRequest = new RESTfulRequestInfo(httpMethod, path, queryStrings, headers, inputStream);
		foreach (ClientServiceProcessingHandler requestHandler in host.RequestHandlers)
		{
			if (requestHandler.TryNormalizeRESTfulRequest(originalRequest, out var normalizedRequest))
			{
				base.ServiceHost.SendTraceTag(6612425u, TraceLevel.Info, "Handler {0} normalized request", requestHandler.GetType().FullName);
				httpMethod = normalizedRequest.Method;
				path = normalizedRequest.Path;
				queryStrings = normalizedRequest.QueryString;
				headers = normalizedRequest.Headers;
				inputStream = normalizedRequest.Body;
				break;
			}
		}
		httpMethod = httpMethod.ToUpperInvariant();
		if (httpMethod == "MERGE")
		{
			httpMethod = "PATCH";
		}
		if (httpMethod != "GET" && httpMethod != "POST" && httpMethod != "PUT" && httpMethod != "PATCH" && httpMethod != "DELETE" && httpMethod != "HEAD")
		{
			base.ServiceHost.SendTraceTag(1855685u, TraceLevel.Warning, "Cannot handle httpMethod {0}", httpMethod);
			throw new InvalidClientQueryException(Resources.GetString("ResourceNotSupportHttpMethod", path, httpMethod));
		}
		m_suppressEntityBody = httpMethod == "HEAD";
		m_inputStream = new PeekableReadonlyStream(inputStream);
		m_host = host;
		m_httpMethod = httpMethod;
		m_originalPath = path;
		if (m_originalPath.StartsWith("/", StringComparison.Ordinal))
		{
			m_originalPath = m_originalPath.Substring(1);
		}
		m_path = GetNormalizedPath(m_originalPath, host);
		m_acceptHeaderValue = accept;
		m_queryStrings = queryStrings;
		if (m_queryStrings == null)
		{
			m_queryStrings = new NameValueCollection();
		}
		m_etagIfMatch = etagIfMatch;
		m_etagIfNoneMatch = etagIfNoneMatch;
		m_pendingDisposableQueue = pendingDisposableQueue;
		if (ClientServiceOperationContext.Current != null)
		{
			ClientServiceOperationContext.Current.ProxyContext = base.ProxyContext;
		}
		m_sb = new ChunkStreamBuilder();
		m_outputStream = new OutputChunkStream(m_sb);
		m_headers = headers;
		m_enforceDataValidation = false;
		if (!m_headers.ContainsKey("Prefer") || m_headers["Prefer"] == null)
		{
			return;
		}
		string[] array = m_headers["Prefer"].Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Trim().Equals("enforce-data-validation", StringComparison.OrdinalIgnoreCase))
			{
				m_enforceDataValidation = true;
			}
		}
	}

	public override RestRequestResult ProcessRequest()
	{
		base.ServiceHost.EnsureRequestHandlers();
		base.ServiceHost.OnRequestExecuting(ClientServiceEventArgs.Empty);
		try
		{
			RestRequestResult restRequestResult = Process();
			bool? suppressEntityBody = restRequestResult.SuppressEntityBody;
			restRequestResult.SuppressEntityBody = m_suppressEntityBody | suppressEntityBody;
			return restRequestResult;
		}
		catch (Exception ex)
		{
			base.ServiceHost.LogRequestScopeException(ex);
			throw;
		}
		finally
		{
			base.ServiceHost.OnRequestExecuted(new ClientServiceEventArgs(base.RequestedObjects.AsReadOnly()));
		}
	}

	internal RestRequestResult Process()
	{
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected O, but got Unknown
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(m_originalPath))
		{
			return ProcessServiceDocument();
		}
		if (string.Equals(m_originalPath, "$metadata", StringComparison.OrdinalIgnoreCase))
		{
			return ProcessMetadata();
		}
		m_query = CreateRestQueryFromQueryStrings();
		ObjectWithPathName objectFromPath = GetObjectFromPath(mainRequestPath: true, m_path, m_originalPath);
		if (objectFromPath == null)
		{
			base.ServiceHost.SendTraceTag(1855686u, TraceLevel.Warning, "Cannot find resource at {0}", m_originalPath);
			throw CreateResourceNotFoundException(m_originalPath);
		}
		ServerStub serverStub = null;
		if (objectFromPath.Value != null)
		{
			serverStub = ProxyMap.GetServerStub(objectFromPath.Value.GetType(), m_host);
		}
		m_query.QueryableExpression.OfTypeFilter = objectFromPath.OfTypeFilter;
		EvaluatePreconditions(objectFromPath.Value, serverStub);
		RestResponseMessage responseMessage;
		ODataMessageWriter val2;
		if (objectFromPath.PureValue)
		{
			if (serverStub != null)
			{
				return ProcessMediaResourceStream(objectFromPath.Value, serverStub);
			}
			if (objectFromPath.Value is Stream rawStream)
			{
				return GetRestRequestResultWithStream(rawStream);
			}
			if (m_suppressEntityBody)
			{
				return new RestRequestResult("application/json", DetachStreamBuilder());
			}
			ODataMessageWriter val = (val2 = RestService.CreateODataMessageWriter(m_outputStream, m_acceptHeaderValue, m_host.ServiceBaseUriWithPathPartition, (ODataPayloadKind)5, base.ServiceHost, m_query, out responseMessage));
			try
			{
				object obj = ODataSerializeUtility.ToODataValue(objectFromPath.Value, base.ProxyContext);
				val2.WriteValue(obj);
				return new RestRequestResult(responseMessage.GetContentType(), DetachStreamBuilder());
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (objectFromPath.Value is Stream rawStream2)
		{
			return GetRestRequestResultWithStream(rawStream2);
		}
		if (serverStub == null)
		{
			if (m_suppressEntityBody)
			{
				return new RestRequestResult("application/json", DetachStreamBuilder());
			}
			ODataMessageWriter val3 = (val2 = RestService.CreateODataMessageWriter(m_outputStream, m_acceptHeaderValue, m_host.ServiceBaseUriWithPathPartition, null, (ODataPayloadKind)2, base.ServiceHost, m_query, out responseMessage));
			try
			{
				ODataProperty val4 = new ODataProperty();
				val4.Name = objectFromPath.PathName;
				val4.Value = ODataSerializeUtility.ToODataValue(objectFromPath.Value, base.ProxyContext);
				val2.WriteProperty(val4);
				return new RestRequestResult(responseMessage.GetContentType(), DetachStreamBuilder());
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		if (TryDeleteEntity(objectFromPath.Value, serverStub))
		{
			ODataMessageWriter val5 = (val2 = RestService.CreateODataMessageWriter(m_outputStream, m_acceptHeaderValue, m_host.ServiceBaseUriWithPathPartition, null, (ODataPayloadKind)1, base.ServiceHost, m_query, out responseMessage));
			try
			{
				RestRequestResult restRequestResult = new RestRequestResult(responseMessage.GetContentType(), DetachStreamBuilder());
				restRequestResult.SuppressEntityBody = true;
				restRequestResult.StatusCode = HttpStatusCode.OK;
				return restRequestResult;
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		object obj2 = objectFromPath.Value;
		HttpStatusCode? statusCode = null;
		object updatedEntity = null;
		if (TryUpdateEntity(objectFromPath.Value, serverStub, out updatedEntity))
		{
			string objectETagHttpHeaderValue = serverStub.GetObjectETagHttpHeaderValue(objectFromPath.Value);
			return ReturnUpdatedResult(objectETagHttpHeaderValue);
		}
		bool flag = false;
		if (TryAddEntity(obj2, serverStub, out var newEntity))
		{
			obj2 = newEntity;
			serverStub = ProxyMap.GetServerStub(newEntity.GetType(), base.ServiceHost);
			statusCode = HttpStatusCode.Created;
			flag = true;
		}
		else if (m_httpMethod == "POST" && objectFromPath.ResultType == ObjectResultType.Property && m_inputStream != null && HasNonEmptyBody())
		{
			m_host.SendTraceTag(2425925u, TraceLevel.Error, "Cannot post to a property with post body");
			throw new InvalidClientQueryException();
		}
		if (serverStub.CustomODataPayloadKind.HasValue)
		{
			if (m_suppressEntityBody)
			{
				return new RestRequestResult("application/json", DetachStreamBuilder());
			}
			ODataMessageWriter val6 = (val2 = RestService.CreateODataMessageWriter(m_outputStream, m_acceptHeaderValue, m_host.ServiceBaseUriWithPathPartition, null, GetODataPayloadKind(serverStub.CustomODataPayloadKind.Value), base.ServiceHost, m_query, out responseMessage));
			try
			{
				return GetCustomODataPayload(obj2, serverStub, responseMessage, val2);
			}
			finally
			{
				((IDisposable)val6)?.Dispose();
			}
		}
		if (m_suppressEntityBody)
		{
			return new RestRequestResult("application/json", DetachStreamBuilder());
		}
		ODataMessageWriter val7 = (val2 = RestService.CreateODataMessageWriter(m_outputStream, m_acceptHeaderValue, m_host.ServiceBaseUriWithPathPartition, null, (ODataPayloadKind)(!serverStub.IsFeed), base.ServiceHost, m_query, out responseMessage));
		try
		{
			m_resultEntity = obj2;
			string eTag = null;
			ODataWriter val8;
			if (serverStub.IsFeed)
			{
				val8 = val2.CreateODataFeedWriter();
			}
			else
			{
				val8 = val2.CreateODataEntryWriter();
				eTag = serverStub.GetObjectETagHttpHeaderValue(obj2);
			}
			Uri uri = serverStub.GetObjectUrlPath(obj2);
			if (uri == null)
			{
				uri = new Uri(m_originalPath, UriKind.Relative);
			}
			string contentType = responseMessage.GetContentType();
			base.ProxyContext.MetadataLevel = ODataMetadataLevelUtility.GetMetadataLevel(contentType, base.ServiceHost);
			base.ServiceHost.SendTraceTag(6555616u, TraceLevel.Warning, "ContentType={0}, MetadataLevel={1}", contentType, base.ProxyContext.MetadataLevel);
			base.ProxyContext.EdmModel = GetEdmModel(obj2);
			if (ODataSerializeUtility.IsMonitoredScopeRemovalKillSwitchActive)
			{
				serverStub.Write(obj2, uri, val8, m_query, base.ProxyContext);
			}
			else
			{
				Type type = obj2?.GetType();
				using IClientServiceMonitoredScope clientServiceMonitoredScope = base.ProxyContext.ServiceHost.CreateMonitoredScope(type, "_SerializeToOData");
				try
				{
					serverStub.Write(obj2, uri, val8, m_query, base.ProxyContext);
				}
				catch (Exception exception)
				{
					clientServiceMonitoredScope.LogException(exception);
					throw;
				}
			}
			val8.Flush();
			RestRequestResult restRequestResult2 = new RestRequestResult(contentType, DetachStreamBuilder());
			restRequestResult2.StatusCode = statusCode;
			restRequestResult2.ETag = eTag;
			if (flag && uri != null)
			{
				if (!uri.IsAbsoluteUri)
				{
					uri = new Uri(base.ServiceHost.ServiceBaseUriWithPathPartition, uri);
				}
				restRequestResult2.Location = uri;
			}
			return restRequestResult2;
		}
		finally
		{
			((IDisposable)val7)?.Dispose();
		}
	}

	private RestRequestResult ReturnUpdatedResult(string etag)
	{
		RestResponseMessage responseMessage;
		ODataMessageWriter val = RestService.CreateODataMessageWriter(m_outputStream, m_acceptHeaderValue, m_host.ServiceBaseUriWithPathPartition, null, (ODataPayloadKind)1, base.ServiceHost, m_query, out responseMessage);
		try
		{
			RestRequestResult restRequestResult = new RestRequestResult(responseMessage.GetContentType(), DetachStreamBuilder());
			restRequestResult.SuppressEntityBody = true;
			restRequestResult.StatusCode = HttpStatusCode.NoContent;
			restRequestResult.ETag = etag;
			return restRequestResult;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private RestRequestResult GetCustomODataPayload(object target, ServerStub serverStub, RestResponseMessage responseMessage, ODataMessageWriter messageWriter)
	{
		string contentType = responseMessage.GetContentType();
		serverStub.WriteCustomODataPayload(target, new ODataMessageWriterWrapper(messageWriter, base.ProxyContext));
		return new RestRequestResult(contentType, DetachStreamBuilder());
	}

	private ODataPayloadKind GetODataPayloadKind(RESTfulODataPayloadKind kind)
	{
		return (ODataPayloadKind)(kind switch
		{
			RESTfulODataPayloadKind.Entry => 1, 
			RESTfulODataPayloadKind.Feed => 0, 
			RESTfulODataPayloadKind.ServiceDocument => 8, 
			_ => throw new NotSupportedException(), 
		});
	}

	private RestRequestResult ProcessMediaResourceStream(object target, ServerStub serverStub)
	{
		if (m_httpMethod == "GET" || m_httpMethod == "HEAD")
		{
			if (string.IsNullOrEmpty(serverStub.ReadStreamMethodName))
			{
				base.ServiceHost.SendTraceTag(1855687u, TraceLevel.Error, "The type {0} does not support media stream.", serverStub.GetType().FullName);
				throw new InvalidClientQueryException();
			}
			ClientValueCollection args = new ClientValueCollection(base.ProxyContext);
			bool isVoid;
			Stream stream = serverStub.InvokeMethodWithMonitoredScope(target, serverStub.ReadStreamMethodName, args, base.ProxyContext, out isVoid) as Stream;
			if (stream == null)
			{
				stream = new MemoryStream();
			}
			return GetRestRequestResultWithStream(stream);
		}
		if (m_httpMethod == "PUT")
		{
			if (string.IsNullOrEmpty(serverStub.WriteStreamMethodName))
			{
				base.ServiceHost.SendTraceTag(1855688u, TraceLevel.Error, "The type {0} does not support media resource write operation.", serverStub.GetType().FullName);
				throw new InvalidClientQueryException();
			}
			ClientValueCollection clientValueCollection = new ClientValueCollection(base.ProxyContext);
			clientValueCollection.Set(0, new ServerObjectClientValue(base.ProxyContext, ReadInputStream()));
			serverStub.InvokeMethodWithMonitoredScope(target, serverStub.WriteStreamMethodName, clientValueCollection, base.ProxyContext, out var _);
			RestRequestResult restRequestResult = new RestRequestResult("application/json; odata=verbose", DetachStreamBuilder());
			restRequestResult.StatusCode = HttpStatusCode.NoContent;
			restRequestResult.SuppressEntityBody = true;
			return restRequestResult;
		}
		base.ServiceHost.SendTraceTag(1855689u, TraceLevel.Error, "The http method {0} cannot be used to access media resource.", m_httpMethod);
		throw new InvalidClientQueryException(Resources.GetString("NotSupportedHttpMethodMediaResource", m_httpMethod));
	}

	private bool HasNonEmptyBody()
	{
		if (m_inputStream is PeekableReadonlyStream peekableReadonlyStream)
		{
			return peekableReadonlyStream.PeekByte() != -1;
		}
		return m_inputStream.Length > 0;
	}

	private ServerStub GetServerStub(Type type)
	{
		ServerStub serverStub = ProxyMap.GetServerStub(type, base.ServiceHost);
		if (serverStub == null)
		{
			base.ServiceHost.SendTraceTag(1855690u, TraceLevel.Error, "Cannot find server stub for {0}", type.FullName);
			throw new ServerProxyNotFoundException(type);
		}
		return serverStub;
	}

	private RestRequestResult GetRestRequestResultWithStream(Stream rawStream)
	{
		string text = RESTfulOperationContext.Current.ResponseStreamContentType;
		if (string.IsNullOrEmpty(text))
		{
			text = "application/octet-stream";
		}
		RestRequestResult restRequestResult = new RestRequestResult(text, rawStream);
		restRequestResult.ContentDispositionFileNameQuotedString = RESTfulOperationContext.Current.ResponseStreamContentDispositionFileNameQuotedString;
		return restRequestResult;
	}

	private RequestODataObject ReadRequestODataObject(ServerStub serverStub, object entity)
	{
		//IL_0097: Expected O, but got Unknown
		//IL_0263: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected I4, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		if (m_requestODataObject == null)
		{
			ODataMessageReader val = CreateODataMessageReader(ReadInputStream(), m_headers, m_httpMethod, entity);
			ODataEntryWithNavigationLinks oDataEntryWithNavigationLinks = null;
			ODataReader val3;
			try
			{
				if (ODataMetadataHelper.IsJsonLight(m_headers["Content-Type"]))
				{
					string entityTypeFullName = serverStub.GetEntityTypeFullName(entity, base.ProxyContext);
					IEdmSchemaType obj = GetEdmModel(entity).FindDeclaredType(entityTypeFullName);
					IEdmEntityType val2 = (IEdmEntityType)(object)((obj is IEdmEntityType) ? obj : null);
					ClientCallableEdmModelBuilder instance = ClientCallableEdmModelBuilder.GetInstance(base.ProxyContext);
					IEdmEntitySet orCreateEntitySet = (IEdmEntitySet)(object)instance.GetOrCreateEntitySet(instance.EntityContainer, val2);
					val3 = val.CreateODataEntryReader(orCreateEntitySet, val2);
				}
				else
				{
					val3 = val.CreateODataEntryReader();
				}
			}
			catch (ODataContentTypeException ex)
			{
				ODataContentTypeException ex2 = ex;
				base.ServiceHost.SendTraceTag(5805403u, TraceLevel.Error, ((object)ex2).ToString());
				ClientServiceException ex3 = new ClientServiceException(Resources.GetString("InvalidHttpHeader", "Content-Type"));
				ex3.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.UnsupportedMediaType
				};
				throw ex3;
			}
			try
			{
				ODataItemBase oDataItemBase = null;
				Stack<ODataItemBase> stack = new Stack<ODataItemBase>();
				while (val3.Read())
				{
					ODataReaderState state = val3.State;
					switch (state - 1)
					{
					case 0:
					{
						ODataFeedWithEntries oDataFeedWithEntries2 = new ODataFeedWithEntries((ODataFeed)val3.Item);
						if (stack.Count > 0)
						{
							ODataNavigationLinkWithItems oDataNavigationLinkWithItems2 = (ODataNavigationLinkWithItems)stack.Peek();
							oDataNavigationLinkWithItems2.NestedItems.Add(oDataFeedWithEntries2);
						}
						else
						{
							oDataItemBase = oDataFeedWithEntries2;
						}
						stack.Push(oDataFeedWithEntries2);
						break;
					}
					case 1:
						stack.Pop();
						break;
					case 2:
					{
						ODataEntry val4 = (ODataEntry)val3.Item;
						ODataEntryWithNavigationLinks oDataEntryWithNavigationLinks3 = null;
						if (val4 != null)
						{
							oDataEntryWithNavigationLinks3 = new ODataEntryWithNavigationLinks(val4);
						}
						if (stack.Count == 0)
						{
							oDataItemBase = oDataEntryWithNavigationLinks3;
						}
						else
						{
							ODataItemBase oDataItemBase2 = stack.Peek();
							if (oDataItemBase2 is ODataFeedWithEntries oDataFeedWithEntries)
							{
								oDataFeedWithEntries.Entries.Add(oDataEntryWithNavigationLinks3);
							}
							else
							{
								ODataNavigationLinkWithItems oDataNavigationLinkWithItems = (ODataNavigationLinkWithItems)oDataItemBase2;
								oDataNavigationLinkWithItems.NestedItems.Add(oDataEntryWithNavigationLinks3);
							}
						}
						stack.Push(oDataEntryWithNavigationLinks3);
						break;
					}
					case 3:
						stack.Pop();
						break;
					case 4:
					{
						ODataNavigationLinkWithItems item = new ODataNavigationLinkWithItems((ODataNavigationLink)val3.Item);
						ODataEntryWithNavigationLinks oDataEntryWithNavigationLinks2 = (ODataEntryWithNavigationLinks)stack.Peek();
						oDataEntryWithNavigationLinks2.NavigationLinks.Add(item);
						stack.Push(item);
						break;
					}
					case 5:
						stack.Pop();
						break;
					}
				}
				oDataEntryWithNavigationLinks = oDataItemBase as ODataEntryWithNavigationLinks;
			}
			catch (ODataException ex4)
			{
				ODataException ex5 = ex4;
				base.ServiceHost.SendTraceTag(1966687u, TraceLevel.Error, "OData Exception Reading Entity Body: {0}", ex5);
				throw new InvalidClientQueryException(((Exception)(object)ex5).Message);
			}
			if (oDataEntryWithNavigationLinks == null)
			{
				base.ServiceHost.SendTraceTag(1855691u, TraceLevel.Error, "There is no entity data in the request payload.");
				throw new InvalidClientQueryException();
			}
			m_requestODataObject = new RequestODataEntry(oDataEntryWithNavigationLinks.Entry, ExtractClientValues<ClientValue>(oDataEntryWithNavigationLinks));
			m_requestValues = new NamedClientValueCollection(m_requestODataObject.ClientValueProperties);
		}
		return m_requestODataObject;
	}

	private Dictionary<string, TClientValue> ExtractClientValues<TClientValue>(ODataEntryWithNavigationLinks entry) where TClientValue : class, IClientValue
	{
		Dictionary<string, TClientValue> dictionary = new Dictionary<string, TClientValue>();
		foreach (ODataInstanceAnnotation instanceAnnotation in entry.Entry.InstanceAnnotations)
		{
			dictionary[instanceAnnotation.Name] = (TClientValue)(object)new ODataPropertyClientValue(instanceAnnotation, base.ProxyContext);
		}
		foreach (ODataProperty property in entry.Entry.Properties)
		{
			dictionary[property.Name] = (TClientValue)(object)new ODataPropertyClientValue(property, base.ProxyContext);
		}
		foreach (ODataNavigationLinkWithItems navigationLink in entry.NavigationLinks)
		{
			List<Dictionary<string, IClientValue>> list = new List<Dictionary<string, IClientValue>>();
			foreach (ODataItemBase nestedItem in navigationLink.NestedItems)
			{
				if (nestedItem is ODataFeedWithEntries oDataFeedWithEntries)
				{
					foreach (ODataEntryWithNavigationLinks entry3 in oDataFeedWithEntries.Entries)
					{
						list.Add(ExtractClientValues<IClientValue>(entry3));
					}
				}
				else if (nestedItem is ODataEntryWithNavigationLinks entry2)
				{
					list.Add(ExtractClientValues<IClientValue>(entry2));
				}
			}
			dictionary[navigationLink.NavigationLink.Name] = (TClientValue)(object)new ODataPropertyClientValue((object)list, base.ProxyContext);
		}
		return dictionary;
	}

	private object InvokeMethodWithRequestODataEntry(object target, ServerStub serverStub, string methodName)
	{
		if (!serverStub.TryGetMethodInfo(methodName, base.ProxyContext, out var method))
		{
			base.ServiceHost.SendTraceTag(1855692u, TraceLevel.Error, "Cannot find method {0} in type {1}.", methodName, serverStub.GetType().FullName);
			throw new InvalidClientQueryException();
		}
		RequestODataObject requestODataObject = ReadRequestODataObject(serverStub, target);
		if (CreateOperationContext != null)
		{
			CreateOperationContext.TypeName = requestODataObject.TypeName;
		}
		return InvokeMethodWithRequestODataEntry(target, serverStub, method, requestODataObject);
	}

	private object InvokeMethodWithRequestODataEntry(object target, ServerStub serverStub, MethodInformation methodInfo, RequestODataObject entry)
	{
		ClientValueCollection clientValueCollection = new ClientValueCollection(base.ProxyContext);
		bool isVoid;
		if (methodInfo.Parameters.Count == 0)
		{
			return serverStub.InvokeMethodWithMonitoredScope(target, methodInfo.Name, clientValueCollection, base.ProxyContext, out isVoid);
		}
		if (methodInfo.Parameters.Count == 1)
		{
			Type parameterType = methodInfo.Parameters[0].ParameterType;
			if (Utility.IsStringKeyDictionary(parameterType, out var valueType) && valueType == typeof(object))
			{
				Type expectedType = ((!serverStub.IsFeed) ? serverStub.TargetType : serverStub.CollectionChildItemType);
				Dictionary<string, object> value = ConvertRequestEntryToDictionary(entry, expectedType);
				clientValueCollection.Set(0, new ServerObjectClientValue(base.ProxyContext, value));
				return serverStub.InvokeMethodWithMonitoredScope(target, methodInfo.Name, clientValueCollection, base.ProxyContext, out isVoid);
			}
			ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(parameterType, base.ServiceHost);
			if (valueTypeConverter != null)
			{
				object value2 = ConvertRequestObjectToComplexType(entry, parameterType);
				clientValueCollection.Set(0, new ServerObjectClientValue(base.ProxyContext, value2));
				return serverStub.InvokeMethodWithMonitoredScope(target, methodInfo.Name, clientValueCollection, base.ProxyContext, out isVoid);
			}
			ServerStub serverStub2 = ProxyMap.GetServerStub(parameterType, base.ServiceHost);
			if (serverStub2 != null)
			{
				string typeName = entry.TypeName;
				if (string.IsNullOrEmpty(typeName))
				{
					base.ServiceHost.SendTraceTag(1855693u, TraceLevel.Error, "There is no type specified in the request payload.");
					throw new InvalidClientQueryException(Resources.GetString("MissedTypeName"));
				}
				ServerStub serverStubForEdmTypeName = ProxyMap.GetServerStubForEdmTypeName(typeName, base.ServiceHost);
				if (serverStubForEdmTypeName == null)
				{
					base.ServiceHost.SendTraceTag(1855694u, TraceLevel.Error, "Cannot find type for the EdmType {0}", typeName);
					throw new ServerProxyNotFoundException(typeName);
				}
				if (!serverStub2.TargetType.IsAssignableFrom(serverStubForEdmTypeName.TargetType))
				{
					base.ServiceHost.SendTraceTag(1855695u, TraceLevel.Error, "The type {0} does not match the expected type {1}.", serverStub2.TargetType.FullName, serverStubForEdmTypeName.TargetType.FullName);
					throw new InvalidClientQueryException();
				}
				if (!serverStubForEdmTypeName.TryGetMethodInfo(".ctor", base.ProxyContext, out var _))
				{
					base.ServiceHost.SendTraceTag(1855696u, TraceLevel.Error, "Cannot find constructor for type {0}", serverStubForEdmTypeName.TargetType.FullName);
					throw new InvalidClientQueryException();
				}
				ClientValueCollection args = new ClientValueCollection(base.ProxyContext);
				object obj = serverStubForEdmTypeName.InvokeConstructorWithMonitoredScope(args, base.ProxyContext);
				UpdateEntityObjectWithRequestValues(obj, serverStubForEdmTypeName, entry);
				clientValueCollection.Set(0, new ServerObjectClientValue(base.ProxyContext, obj));
				return serverStub.InvokeMethodWithMonitoredScope(target, methodInfo.Name, clientValueCollection, base.ProxyContext, out isVoid);
			}
			base.ServiceHost.SendTraceTag(1855697u, TraceLevel.Error, "Invalid operation.");
			throw new InvalidOperationException();
		}
		base.ServiceHost.SendTraceTag(1855698u, TraceLevel.Error, "Invalid operation to invoke method {0}", methodInfo.Name);
		throw new InvalidOperationException();
	}

	private Dictionary<string, object> ConvertRequestEntryToDictionary(RequestODataObject values, Type expectedType)
	{
		if (expectedType == null)
		{
			throw new ArgumentNullException("expectedType");
		}
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		ServerStub serverStub = GetServerStub(expectedType);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, ClientValue> clientValueProperty in values.ClientValueProperties)
		{
			string key = clientValueProperty.Key;
			ClientValue value = clientValueProperty.Value;
			string text = null;
			object value2 = null;
			InstanceAnnotationInformation instanceAnnotation;
			if (serverStub.TryGetPropertyInfo(key, base.ProxyContext, out var property))
			{
				text = property.Name;
				value2 = ((!ODataUtility.IsScalarProperty(property)) ? value.ConvertTo(typeof(object)) : value.ConvertTo(property.PropertyType));
			}
			else if (serverStub.TryGetInstanceAnnotation(key, base.ProxyContext, out instanceAnnotation))
			{
				text = instanceAnnotation.FullName;
				value2 = value.ConvertTo(typeof(object));
			}
			else if (serverStub.HasExpandoFields || serverStub.IncludeAllPropertiesInEntryDictionary)
			{
				text = key;
				value2 = value.ConvertTo(typeof(object));
			}
			if (text != null)
			{
				dictionary[text] = value2;
			}
		}
		return dictionary;
	}

	private object ConvertRequestObjectToComplexType(RequestODataObject entry, Type expectedType)
	{
		if (string.IsNullOrEmpty(entry.TypeName))
		{
			base.ServiceHost.SendTraceTag(1855699u, TraceLevel.Error, "There is no type in the request payload.");
			throw new InvalidClientQueryException(Resources.GetString("MissedTypeName"));
		}
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(expectedType, base.ServiceHost);
		if (valueTypeConverter == null)
		{
			base.ServiceHost.SendTraceTag(1855700u, TraceLevel.Error, "Cannot find value type converter for type {0}", expectedType);
			throw new ServerProxyNotFoundException(expectedType);
		}
		NamedClientValueCollection values = new NamedClientValueCollection(entry.ClientValueProperties);
		object obj = valueTypeConverter.CustomCreateFrom(values, base.ProxyContext);
		if (obj == null)
		{
			obj = valueTypeConverter.CreateFrom(values, base.ProxyContext);
		}
		return obj;
	}

	private bool TryAddEntity(object entity, ServerStub serverStub, out object newEntity)
	{
		newEntity = null;
		if (!serverStub.IsFeed || m_httpMethod != "POST")
		{
			return false;
		}
		if (string.IsNullOrEmpty(serverStub.CollectionCreateEntityMethodName))
		{
			return false;
		}
		CreateOperationContext = new RESTfulCreateOperationContext(this, entity);
		try
		{
			newEntity = InvokeMethodWithRequestODataEntry(entity, serverStub, serverStub.CollectionCreateEntityMethodName);
		}
		finally
		{
			CreateOperationContext = null;
		}
		return true;
	}

	internal override void UpdateEntityObjectWithRequestValues(object entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		ServerStub serverStub = GetServerStub(entity.GetType());
		RequestODataObject requestValues = ReadRequestODataObject(serverStub, entity);
		UpdateEntityObjectWithRequestValues(entity, serverStub, requestValues);
	}

	private void UpdateEntityObjectWithRequestValues(object entry, ServerStub serverStub, RequestODataObject requestValues)
	{
		IDictionary<string, ClientValue> clientValueProperties = requestValues.ClientValueProperties;
		foreach (KeyValuePair<string, ClientValue> item in clientValueProperties)
		{
			string key = item.Key;
			ClientValue value = item.Value;
			InstanceAnnotationInformation instanceAnnotation;
			if (serverStub.TryGetPropertyInfo(key, base.ProxyContext, out var property) && !property.ReadOnly && ODataUtility.IsScalarProperty(property))
			{
				serverStub.SetProperty(entry, key, value, base.ProxyContext);
			}
			else if (serverStub.TryGetInstanceAnnotation(key, base.ProxyContext, out instanceAnnotation))
			{
				serverStub.SetInstanceAnnotation(entry, key, value, base.ProxyContext);
			}
		}
	}

	private bool TryUpdateEntity(object entity, ServerStub serverStub, out object updatedEntity)
	{
		updatedEntity = null;
		if (m_httpMethod != "PUT" && m_httpMethod != "PATCH")
		{
			return false;
		}
		if (serverStub.IsFeed)
		{
			throw new InvalidClientQueryException(Resources.GetString("NotSupportedHttpMethod", serverStub.TargetTypeScriptClientFullName, m_httpMethod));
		}
		if (m_httpMethod == "PATCH" && string.IsNullOrEmpty(serverStub.PatchUpdateMethodName))
		{
			throw new InvalidClientQueryException(Resources.GetString("NotSupportedHttpMethod", serverStub.TargetTypeScriptClientFullName, m_httpMethod));
		}
		if (m_httpMethod == "PUT" && string.IsNullOrEmpty(serverStub.PutUpdateMethodName))
		{
			throw new InvalidClientQueryException(Resources.GetString("NotSupportedHttpMethod", serverStub.TargetTypeScriptClientFullName, m_httpMethod));
		}
		string text = ((m_httpMethod == "PUT") ? serverStub.PutUpdateMethodName : serverStub.PatchUpdateMethodName);
		if (string.IsNullOrEmpty(text) || !serverStub.TryGetMethodInfo(text, base.ProxyContext, out var method))
		{
			throw new InvalidClientQueryException(Resources.GetString("NotSupportedHttpMethod", serverStub.TargetTypeScriptClientFullName, m_httpMethod));
		}
		UpdateOperationContext = new RESTfulUpdateOperationContext(this, (!(m_httpMethod == "PUT")) ? RESTfulUpdateOperationType.Patch : RESTfulUpdateOperationType.Put, entity);
		try
		{
			RequestODataObject requestODataObject = ReadRequestODataObject(serverStub, entity);
			IDictionary<string, ClientValue> clientValueProperties = requestODataObject.ClientValueProperties;
			if (m_httpMethod == "PUT")
			{
				foreach (PropertyInformation value in serverStub.GetAllPropertyInfos(base.ProxyContext).Values)
				{
					if (!value.IsStatic && !value.ReadOnly && ODataUtility.IsScalarProperty(value))
					{
						if (value.RequiredForHttpPutRequest && !clientValueProperties.ContainsKey(value.Name) && !value.ExcludeFromDefaultRetrieval)
						{
							throw new InvalidClientQueryException(Resources.GetString("MissRequiredProperty", value.Name));
						}
						if (!clientValueProperties.ContainsKey(value.Name) && !value.ExcludeFromDefaultRetrieval)
						{
							serverStub.SetProperty(entity, value.Name, new ServerObjectClientValue(base.ProxyContext, value.DefaultValue), base.ProxyContext);
						}
					}
				}
			}
			if (serverStub.UpdateExistingEntityObjectWithRequestValues)
			{
				UpdateEntityObjectWithRequestValues(entity, serverStub, requestODataObject);
			}
			updatedEntity = InvokeMethodWithRequestODataEntry(entity, serverStub, method, requestODataObject);
		}
		finally
		{
			UpdateOperationContext = null;
		}
		return true;
	}

	private void EvaluatePreconditions(object entity, ServerStub serverStub)
	{
		bool treatNoIfMatchAsWildcard = serverStub?.TreatNoIfMatchAsWildcard ?? false;
		HttpStatusCode value;
		switch (m_httpMethod)
		{
		default:
			return;
		case "GET":
		case "HEAD":
			value = HttpStatusCode.NotModified;
			treatNoIfMatchAsWildcard = true;
			break;
		case "DELETE":
		case "PATCH":
		case "PUT":
			value = HttpStatusCode.PreconditionFailed;
			break;
		}
		bool flag = false;
		bool flag2 = false;
		string text = null;
		string text2 = null;
		string text3 = null;
		if (m_etagIfMatch != null && m_etagIfMatch != "*" && entity is IEntityTagComparer entityTagComparer)
		{
			flag2 = true;
			flag = !entityTagComparer.Matches(m_etagIfMatch, out var expectedETag);
			if (flag)
			{
				text = expectedETag;
				text2 = "did not match";
				text3 = m_etagIfMatch;
				value = HttpStatusCode.PreconditionFailed;
			}
		}
		if (!flag2 && serverStub != null)
		{
			LegacyCheckETag(entity, serverStub, treatNoIfMatchAsWildcard);
		}
		if (!flag && m_etagIfNoneMatch != null)
		{
			string expectedETag2 = "<irrelevant>";
			if (m_etagIfNoneMatch == "*")
			{
				flag = true;
			}
			else if (entity is IEntityTagComparer entityTagComparer2)
			{
				flag = entityTagComparer2.Matches(m_etagIfNoneMatch, out expectedETag2);
			}
			else if (serverStub != null)
			{
				expectedETag2 = serverStub.GetObjectETagHttpHeaderValue(entity);
				if (expectedETag2 != null)
				{
					flag = m_etagIfNoneMatch == expectedETag2;
				}
			}
			if (flag)
			{
				text = expectedETag2;
				text2 = "matched";
				text3 = m_etagIfNoneMatch;
			}
		}
		if (flag)
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null)
			{
				current.Location = null;
				current.StatusCode = null;
			}
			ClientServiceException ex = new ClientServiceException(Resources.GetString("ETagNotMatch", text3, text));
			ex.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = value
			};
			ClientServiceException ex2 = ex;
			base.ServiceHost.SendTraceTag(17651424u, TraceLevel.Error, "The entity tag '{0}' {1} the actual entity tag of '{2}' - precondition failure will result in a {3} response.", text3, text2, text, ex2.ErrorInformation.HttpStatusCode.GetValueOrDefault());
			throw ex2;
		}
	}

	private bool TryDeleteEntity(object entity, ServerStub serverStub)
	{
		if (m_httpMethod != "DELETE")
		{
			return false;
		}
		if (serverStub.IsFeed || string.IsNullOrEmpty(serverStub.DeleteMethodName))
		{
			throw new InvalidClientQueryException(Resources.GetString("NotSupportedHttpMethod", serverStub.TargetTypeScriptClientFullName, m_httpMethod));
		}
		if (!serverStub.TryGetMethodInfo(serverStub.DeleteMethodName, base.ProxyContext, out var _))
		{
			base.ServiceHost.SendTraceTag(1855701u, TraceLevel.Error, "Cannot find method {0} for type {1}", serverStub.DeleteMethodName, serverStub.TargetTypeScriptClientFullName);
			throw new InvalidClientQueryException();
		}
		ClientValueCollection args = new ClientValueCollection(base.ProxyContext);
		serverStub.InvokeMethodWithMonitoredScope(entity, serverStub.DeleteMethodName, args, base.ProxyContext, out var _);
		return true;
	}

	private void LegacyCheckETag(object entity, ServerStub serverStub, bool treatNoIfMatchAsWildcard)
	{
		if (!(m_etagIfMatch == "*") && (m_etagIfMatch != null || !treatNoIfMatchAsWildcard))
		{
			string text = null;
			text = serverStub.GetObjectETagHttpHeaderValue(entity);
			if (!string.IsNullOrEmpty(text) && m_etagIfMatch != text)
			{
				ClientServiceException ex = new ClientServiceException(Resources.GetString("ETagNotMatch", m_etagIfMatch, text));
				ex.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.PreconditionFailed
				};
				ClientServiceException ex2 = ex;
				base.ServiceHost.SendTraceTag(1855702u, TraceLevel.Error, "The etag {0} does not match the expected etag {1}.", m_etagIfMatch, text);
				throw ex2;
			}
		}
	}

	internal Stream ReadInputStream()
	{
		if (m_inputStreamAlreadyRead)
		{
			base.ServiceHost.SendTraceTag(1855703u, TraceLevel.Error, "The input stream has already been read");
			throw new InvalidOperationException();
		}
		m_inputStreamAlreadyRead = true;
		return m_inputStream;
	}

	private ChunkStreamBuilder DetachStreamBuilder()
	{
		if (m_outputStream != null)
		{
			m_outputStream.Flush();
		}
		ChunkStreamBuilder sb = m_sb;
		m_outputStream = null;
		m_sb = null;
		return sb;
	}

	private string GetNormalizedPath(string path, ClientServiceHost host)
	{
		if (path.StartsWith("/", StringComparison.Ordinal))
		{
			path = path.Substring(1);
		}
		int num = path.IndexOfAny(new char[2] { '/', '(' });
		string text = Regex.Replace(path, "\\([^\\)]*\\)", "(*)");
		text = text.Replace("/", "|");
		base.ServiceHost.SendTraceTag(6070435u, TraceLevel.Warning, "Url Segment '{0}'", text);
		if (num > 0)
		{
			string urlSegment = path.Substring(0, num);
			string text2 = ProxyMap.TryExpandUrlSegment(urlSegment, host);
			if (text2 != null)
			{
				path = text2 + path.Substring(num);
			}
		}
		else
		{
			string text3 = ProxyMap.TryExpandUrlSegment(path, host);
			if (text3 != null)
			{
				path = text3;
			}
		}
		return path;
	}

	private RESTfulQuery CreateRestQueryFromQueryStrings()
	{
		return CreateRestQueryFromQueryStrings(m_queryStrings, base.ServiceHost);
	}

	internal static RESTfulQuery CreateRestQueryFromQueryStrings(NameValueCollection queryStrings, ClientServiceHost serviceHost)
	{
		RESTfulQuery rESTfulQuery = new RESTfulQuery();
		string text = queryStrings["$select"];
		if (!string.IsNullOrEmpty(text))
		{
			EdmExpressionParser edmExpressionParser = new EdmExpressionParser(text, text);
			List<string> expList = edmExpressionParser.ParsePropertyList(allowWildcard: true);
			rESTfulQuery.Select = RestSelectExpandQuery.CreateFrom(expList, allowWildcard: true, text);
		}
		string text2 = queryStrings["$expand"];
		if (!string.IsNullOrEmpty(text2))
		{
			EdmExpressionParser edmExpressionParser2 = new EdmExpressionParser(text2, text2);
			List<string> expList2 = edmExpressionParser2.ParsePropertyList(allowWildcard: false);
			rESTfulQuery.Expand = RestSelectExpandQuery.CreateFrom(expList2, allowWildcard: false, null);
		}
		string text3 = queryStrings["$filter"];
		EdmParserNode edmParserNode = null;
		if (!string.IsNullOrEmpty(text3))
		{
			EdmExpressionParser edmExpressionParser3 = new EdmExpressionParser(text3, text3);
			edmParserNode = edmExpressionParser3.ParseFilter();
			if (edmParserNode == null)
			{
				serviceHost.SendTraceTag(1855705u, TraceLevel.Error, "The $filter {0} is not valid.", text3);
				throw new InvalidClientQueryException(Resources.GetString("InvalidQueryExpressionWithName", "$filter", text3));
			}
		}
		string text4 = queryStrings["$orderby"];
		IList<EdmParserNode> list = null;
		if (!string.IsNullOrEmpty(text4))
		{
			EdmExpressionParser edmExpressionParser4 = new EdmExpressionParser(text4, text4);
			list = edmExpressionParser4.ParseOrderBy();
			if (list == null)
			{
				serviceHost.SendTraceTag(1855706u, TraceLevel.Error, "The $orderby {0} is not valid.", text4);
				throw new InvalidClientQueryException(Resources.GetString("InvalidQueryExpressionWithName", "$orderby", text4));
			}
		}
		int? take = null;
		string text5 = queryStrings["$top"];
		if (!string.IsNullOrEmpty(text5))
		{
			int result = 0;
			if (!int.TryParse(text5, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
			{
				throw new InvalidClientQueryException(Resources.GetString("InvalidQueryExpressionWithName", "$top", text5));
			}
			take = result;
		}
		int? skip = null;
		string text6 = queryStrings["$skip"];
		if (!string.IsNullOrEmpty(text6))
		{
			int result2 = 0;
			if (!int.TryParse(text6, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
			{
				throw new InvalidClientQueryException(Resources.GetString("InvalidQueryExpressionWithName", "$skip", text6));
			}
			skip = result2;
		}
		string text7 = queryStrings["$skiptoken"];
		if (!string.IsNullOrEmpty(text7) && skip.HasValue)
		{
			throw new InvalidClientQueryException(Resources.GetString("ExclusiveParameters", "$skip", "$skiptoken"));
		}
		string deltatoken = queryStrings["$deltatoken"];
		rESTfulQuery.QueryableExpression = new RestClientQueryableExpression(edmParserNode, list, take, text7, skip, deltatoken);
		string text8 = queryStrings["$inlinecount"];
		if (!string.IsNullOrEmpty(text8))
		{
			serviceHost.SendTraceTag(5592534u, TraceLevel.Verbose, "$inlinecount query string '{0}'", text8);
			if (string.Equals(text8, "allpages", StringComparison.OrdinalIgnoreCase))
			{
				rESTfulQuery.InlineCount = true;
			}
			else
			{
				if (!string.Equals(text8, "none", StringComparison.OrdinalIgnoreCase))
				{
					serviceHost.SendTraceTag(5592535u, TraceLevel.Error, "Invalid $inlinecount query string '{0}'", text8);
					throw new InvalidClientQueryException(Resources.GetString("InvalidQueryExpressionWithName", "$inlinecount", text8));
				}
				rESTfulQuery.InlineCount = false;
			}
		}
		return rESTfulQuery;
	}

	private RestRequestResult ProcessMetadata()
	{
		Assembly assembly = null;
		string metadataDocumentName = ProxyMap.GetMetadataDocumentName(base.ServiceHost, out assembly);
		if (m_queryStrings["servergeneratedmetadata"] != "1" && !string.IsNullOrEmpty(metadataDocumentName))
		{
			if (RESTfulOperationContext.Current != null)
			{
				RESTfulOperationContext.Current.ResponseStreamContentType = "application/xml";
			}
			return GetRestRequestResultWithStream(assembly.GetManifestResourceStream(metadataDocumentName));
		}
		IEdmModel model = (IEdmModel)(object)new AggregatedEdmModel(base.ProxyContext, EdmModelUsage.Metadata);
		ISet<string> excludedFromMetadataDocumentTypeFullNames = ProxyMap.GetExcludedFromMetadataDocumentTypeFullNames(base.ServiceHost);
		model = (IEdmModel)(object)new FilteredEdmModelForMetadataDocument(model, excludedFromMetadataDocumentTypeFullNames, base.ProxyContext);
		RestResponseMessage responseMessage;
		ODataMessageWriter val = RestService.CreateODataMessageWriter(m_outputStream, m_acceptHeaderValue, m_host.ServiceBaseUriWithPathPartition, model, (ODataPayloadKind)9, base.ServiceHost, m_query, out responseMessage);
		try
		{
			SerializationExtensionMethods.SetEdmxVersion(model, new Version(1, 0));
			SerializationExtensionMethods.SetMaxDataServiceVersion(model, new Version(3, 0));
			val.WriteMetadataDocument();
			return new RestRequestResult(responseMessage.GetContentType(), DetachStreamBuilder());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private RestRequestResult ProcessServiceDocument()
	{
		ServiceDocumentBuilder serviceDocumentBuilder = new ServiceDocumentBuilder(base.ProxyContext);
		RestResponseMessage responseMessage;
		ODataMessageWriter val = RestService.CreateODataMessageWriter(m_outputStream, m_acceptHeaderValue, m_host.ServiceBaseUriWithPathPartition, (ODataPayloadKind)8, base.ServiceHost, m_query, out responseMessage);
		try
		{
			val.WriteServiceDocument(serviceDocumentBuilder.ServiceDocument);
			return new RestRequestResult(responseMessage.GetContentType(), DetachStreamBuilder());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private ObjectWithPathName GetObjectFromPath(bool mainRequestPath, string path, string pathForErrorMessage)
	{
		base.ServiceHost.SendTraceTag(1855707u, TraceLevel.Verbose, "Get object from path {0}", path);
		EdmExpressionParser edmExpressionParser = new EdmExpressionParser(path, pathForErrorMessage);
		List<EdmParserNode> list = edmExpressionParser.ParsePath();
		int num = list.Count;
		bool pureValue = false;
		if (list.Count > 1 && list[list.Count - 1].NodeType == EdmParserNodeType.Id && string.Compare(list[list.Count - 1].Value, "$value", StringComparison.OrdinalIgnoreCase) == 0)
		{
			pureValue = true;
			num--;
		}
		ObjectWithPathName objectWithPathName = null;
		for (int i = 0; i < num; i++)
		{
			int num2 = path.Length;
			if (i + 1 < list.Count)
			{
				num2 = list[i + 1].TokenPosition;
			}
			if (mainRequestPath)
			{
				if (num2 < path.Length)
				{
					RESTfulOperationContext.Current.WildcardPath = path.Substring(num2);
				}
				else
				{
					RESTfulOperationContext.Current.WildcardPath = null;
				}
			}
			EdmParserNode node = list[i];
			bool resourceEndpoint = i == num - 1;
			objectWithPathName = ((i != 0) ? GetObjectFromPathMember(mainRequestPath, path, objectWithPathName.Value, node, resourceEndpoint, out var methodInfo) : GetObjectFromPathRoot(mainRequestPath, node, resourceEndpoint, out methodInfo));
			if (objectWithPathName != null)
			{
				if (objectWithPathName.Value is IDisposable item)
				{
					m_pendingDisposableQueue.Add(item);
				}
				AddRequestedObject(objectWithPathName.Value);
			}
			if (mainRequestPath && methodInfo != null && methodInfo.WildcardPath)
			{
				break;
			}
		}
		if (objectWithPathName != null)
		{
			objectWithPathName.PureValue = pureValue;
		}
		return objectWithPathName;
	}

	private ObjectWithPathName GetObjectFromPathRoot(bool mainRequestPath, EdmParserNode node, bool resourceEndpoint, out MethodInformation methodInfo)
	{
		methodInfo = null;
		ServerStub serverStub = null;
		if (mainRequestPath && resourceEndpoint)
		{
			RESTfulOperationContext.Current.Query = m_query;
			RESTfulOperationContext.Current.RelativeQuery = m_query;
		}
		string value = node.Value;
		value = value.Replace("_", ".");
		if (node.NodeType == EdmParserNodeType.Id)
		{
			if (string.Equals(value, "$api", StringComparison.OrdinalIgnoreCase))
			{
				CheckApiMetadataEnabled();
				ObjectWithPathName objectWithPathName = new ObjectWithPathName();
				objectWithPathName.PathName = "Api";
				objectWithPathName.Value = ApiMetadataBuilder.GetInstance(base.ProxyContext).GetTypeInformationByFullName("");
				objectWithPathName.ResultType = ObjectResultType.BuiltIn;
				return objectWithPathName;
			}
			if (base.ProxyContext.RESTfulBatchResultObjects.ContainsKey(value))
			{
				ObjectWithPathName objectWithPathName2 = new ObjectWithPathName();
				objectWithPathName2.PathName = value;
				objectWithPathName2.Value = base.ProxyContext.RESTfulBatchResultObjects[value];
				objectWithPathName2.ResultType = ObjectResultType.Resource;
				return objectWithPathName2;
			}
			string edmTypeName = value;
			serverStub = ProxyMap.GetServerStubForEdmTypeName(edmTypeName, base.ServiceHost);
			if (serverStub != null)
			{
				if (!serverStub.TryGetMethodInfo(".ctor", base.ProxyContext, out methodInfo))
				{
					base.ServiceHost.SendTraceTag(1855708u, TraceLevel.Error, "Cannot find constructor for type {0}", serverStub.TargetTypeScriptClientFullName);
					throw CreateResourceNotFoundException(node.Value);
				}
				bool flag = resourceEndpoint;
				ClientValueCollection args = CreateMethodArgumentsUsingNamedParameters(methodInfo, new List<EdmParserNode>(), resourceEndpoint, mainRequestPath && flag);
				ObjectWithPathName objectWithPathName3 = new ObjectWithPathName();
				objectWithPathName3.PathName = serverStub.TargetTypeScriptClientFullName;
				objectWithPathName3.Value = serverStub.InvokeConstructorWithMonitoredScope(args, base.ProxyContext);
				objectWithPathName3.ResultType = ObjectResultType.Costructor;
				return objectWithPathName3;
			}
			int num = value.LastIndexOf('.');
			if (num > 0 && num < value.Length - 1)
			{
				edmTypeName = value.Substring(0, num);
				string text = value.Substring(num + 1);
				serverStub = ProxyMap.GetServerStubForEdmTypeName(edmTypeName, base.ServiceHost);
				if (serverStub != null)
				{
					if (serverStub.TryGetMethodInfo(text, base.ProxyContext, out methodInfo))
					{
						if (!Utility.IsRESTfulMethodAllowed(methodInfo))
						{
							base.ServiceHost.SendTraceTag(1855711u, TraceLevel.Error, "The method {0} cannot be invoked by REST.", node.Value);
							throw CreateResourceNotFoundException(node.Value);
						}
						bool flag2 = resourceEndpoint;
						ClientValueCollection args2 = CreateMethodArgumentsUsingNamedParameters(methodInfo, new List<EdmParserNode>(), resourceEndpoint, mainRequestPath && (methodInfo.WildcardPath || flag2));
						bool isVoid;
						object value2 = serverStub.InvokeStaticMethodWithMonitoredScope(text, args2, base.ProxyContext, out isVoid);
						ObjectWithPathName objectWithPathName4 = new ObjectWithPathName();
						objectWithPathName4.PathName = methodInfo.Name;
						objectWithPathName4.Value = value2;
						objectWithPathName4.IsVoid = isVoid;
						objectWithPathName4.ResultType = ((methodInfo.OperationType == OperationType.Read) ? ObjectResultType.FunctionMethod : ObjectResultType.ActionMethod);
						return objectWithPathName4;
					}
					if (serverStub.TryGetPropertyInfo(text, base.ProxyContext, out var property))
					{
						ObjectWithPathName objectWithPathName5 = new ObjectWithPathName();
						objectWithPathName5.PathName = property.Name;
						objectWithPathName5.Value = serverStub.GetStaticPropertyWithMonitoredScope(text, base.ProxyContext);
						objectWithPathName5.ResultType = ObjectResultType.Property;
						return objectWithPathName5;
					}
				}
			}
			if (TryResolveResource(node.Value, out var value3))
			{
				ObjectWithPathName objectWithPathName6 = new ObjectWithPathName();
				objectWithPathName6.PathName = value;
				objectWithPathName6.Value = value3;
				objectWithPathName6.ResultType = ObjectResultType.Resource;
				return objectWithPathName6;
			}
			base.ServiceHost.SendTraceTag(1855712u, TraceLevel.Warning, "Cannot find method or property {0}", node.Value);
			throw CreateResourceNotFoundException(node.Value);
		}
		if (node.NodeType == EdmParserNodeType.MethodCall)
		{
			string text2 = value;
			string text3 = null;
			bool flag3 = false;
			serverStub = ProxyMap.GetServerStubForEdmTypeName(text2, base.ServiceHost);
			if (serverStub != null)
			{
				text3 = ".ctor";
				flag3 = true;
			}
			else
			{
				int num2 = text2.LastIndexOf('.');
				if (num2 > 0)
				{
					if (num2 == text2.Length)
					{
						throw new InvalidClientQueryException();
					}
					text3 = text2.Substring(num2 + 1);
					text2 = text2.Substring(0, num2);
					serverStub = ProxyMap.GetServerStubForEdmTypeName(text2, base.ServiceHost);
				}
			}
			if (serverStub != null && text3 != null)
			{
				if (!serverStub.TryGetMethodInfo(text3, base.ProxyContext, out methodInfo))
				{
					base.ServiceHost.SendTraceTag(1855714u, TraceLevel.Error, "Cannot find method {0} in type {1}.", node.Value, serverStub.TargetTypeScriptClientFullName);
					throw CreateResourceNotFoundException(node.Value);
				}
				if (!Utility.IsRESTfulMethodAllowed(methodInfo))
				{
					base.ServiceHost.SendTraceTag(1855715u, TraceLevel.Error, "The method {0} cannot be invoked using REST.", node.Value);
					throw CreateResourceNotFoundException(node.Value);
				}
				bool flag4 = resourceEndpoint;
				ClientValueCollection args3 = CreateMethodArgumentsUsingNamedParameters(methodInfo, node.NodeList, resourceEndpoint, mainRequestPath && (methodInfo.WildcardPath || flag4));
				if (flag3)
				{
					ObjectWithPathName objectWithPathName7 = new ObjectWithPathName();
					objectWithPathName7.PathName = serverStub.TargetTypeScriptClientFullName;
					objectWithPathName7.Value = serverStub.InvokeConstructorWithMonitoredScope(args3, base.ProxyContext);
					objectWithPathName7.ResultType = ObjectResultType.Costructor;
					return objectWithPathName7;
				}
				bool isVoid2;
				object value4 = serverStub.InvokeStaticMethodWithMonitoredScope(text3, args3, base.ProxyContext, out isVoid2);
				ObjectWithPathName objectWithPathName8 = new ObjectWithPathName();
				objectWithPathName8.PathName = methodInfo.Name;
				objectWithPathName8.Value = value4;
				objectWithPathName8.IsVoid = isVoid2;
				objectWithPathName8.ResultType = ((methodInfo.OperationType == OperationType.Read) ? ObjectResultType.FunctionMethod : ObjectResultType.ActionMethod);
				return objectWithPathName8;
			}
			if (TryResolveResource(node.Value, out var value5) && value5 != null)
			{
				serverStub = GetServerStub(value5.GetType());
				if (serverStub.IsClientObjectCollection && !string.IsNullOrEmpty(serverStub.CollectionIndexerMethodName) && serverStub.TryGetMethodInfo(serverStub.CollectionIndexerMethodName, base.ProxyContext, out methodInfo))
				{
					if (node.NodeList.Count == 0)
					{
						ObjectWithPathName objectWithPathName9 = new ObjectWithPathName();
						objectWithPathName9.PathName = node.Value;
						objectWithPathName9.Value = value5;
						objectWithPathName9.ResultType = ObjectResultType.Resource;
						return objectWithPathName9;
					}
					return InvokeMethod(mainRequestPath, value5, serverStub, node, resourceEndpoint, methodInfo, isExtensionMethod: false, isIndexerMethod: true, useArgumentNode: true);
				}
			}
			base.ServiceHost.SendTraceTag(1855713u, TraceLevel.Error, "Cannot find resource for {0}.", node.Value);
			throw CreateResourceNotFoundException(node.Value);
		}
		base.ServiceHost.SendTraceTag(1855744u, TraceLevel.Error, "Cannot handle expression {0}", node.Value);
		throw new InvalidClientQueryException(Resources.GetString("REST_GenericInvalidExpression", node.Value));
	}

	private bool TryResolveResource(string urlSegment, out object value)
	{
		foreach (EdmModelProvider item in ProxyMap.CreateEdmModelProviders(base.ServiceHost))
		{
			if (item.TryResolveResource(base.ProxyContext, urlSegment, out value))
			{
				return true;
			}
		}
		value = null;
		return false;
	}

	private ObjectWithPathName GetObjectFromPathMember(bool mainRequestPath, string path, object value, EdmParserNode node, bool resourceEndpoint, out MethodInformation methodInfo)
	{
		methodInfo = null;
		if (value == null)
		{
			throw CreateResourceNotFoundException(path.Substring(0, node.TokenPosition));
		}
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(value.GetType(), base.ServiceHost);
		PropertyInformation property;
		if (valueTypeConverter != null)
		{
			if (node.NodeType != EdmParserNodeType.Id)
			{
				throw CreateResourceNotFoundException(node.Value);
			}
			if (string.Equals(node.Value, "$api", StringComparison.OrdinalIgnoreCase))
			{
				CheckApiMetadataEnabled();
				ObjectWithPathName objectWithPathName = new ObjectWithPathName();
				objectWithPathName.PathName = "Api";
				objectWithPathName.Value = ApiMetadataBuilder.GetInstance(base.ProxyContext).GetTypeInformation(valueTypeConverter);
				objectWithPathName.ResultType = ObjectResultType.BuiltIn;
				return objectWithPathName;
			}
			if (!valueTypeConverter.TryGetPropertyInfo(node.Value, base.ProxyContext, out property))
			{
				throw CreateResourceNotFoundException(node.Value);
			}
			ObjectWithPathName objectWithPathName2 = new ObjectWithPathName();
			objectWithPathName2.PathName = property.Name;
			objectWithPathName2.Value = valueTypeConverter.GetProperty(value, node.Value, base.ProxyContext);
			objectWithPathName2.ResultType = ObjectResultType.Property;
			return objectWithPathName2;
		}
		ServerStub serverStub = ProxyMap.GetServerStub(value.GetType(), base.ServiceHost);
		if (serverStub == null)
		{
			throw CreateResourceNotFoundException(node.Value);
		}
		ServerStub staticMethodServerProxy = null;
		if (node.NodeType == EdmParserNodeType.Id)
		{
			if (mainRequestPath && resourceEndpoint)
			{
				RESTfulOperationContext.Current.Query = m_query;
				RESTfulOperationContext.Current.RelativeQuery = m_query;
			}
			if (string.Equals(node.Value, "$api", StringComparison.OrdinalIgnoreCase))
			{
				CheckApiMetadataEnabled();
				ObjectWithPathName objectWithPathName3 = new ObjectWithPathName();
				objectWithPathName3.PathName = "Api";
				objectWithPathName3.Value = ApiMetadataBuilder.GetInstance(base.ProxyContext).GetTypeInformation(serverStub);
				objectWithPathName3.ResultType = ObjectResultType.BuiltIn;
				return objectWithPathName3;
			}
			if (serverStub.TryGetPropertyInfo(node.Value, base.ProxyContext, out property))
			{
				ObjectWithPathName objectWithPathName4 = new ObjectWithPathName();
				objectWithPathName4.PathName = property.Name;
				objectWithPathName4.Value = serverStub.GetPropertyWithMonitoredScope(value, node.Value, base.ProxyContext);
				objectWithPathName4.ResultType = ObjectResultType.Property;
				return objectWithPathName4;
			}
			if (TryGetMethodInfo(serverStub, node.Value, out methodInfo))
			{
				return InvokeMethod(mainRequestPath, value, serverStub, node, resourceEndpoint, methodInfo, isExtensionMethod: false, isIndexerMethod: false, useArgumentNode: true);
			}
			if (serverStub.TryGetObjectFromUrlPathSegmentWithMonitoredScope(value, node.Value, base.ProxyContext, out var result))
			{
				ObjectWithPathName objectWithPathName5 = new ObjectWithPathName();
				objectWithPathName5.PathName = node.Value;
				objectWithPathName5.Value = result;
				objectWithPathName5.ResultType = ObjectResultType.Property;
				return objectWithPathName5;
			}
			if (TryGetStaticExtensionMethod(serverStub, node.Value, out staticMethodServerProxy, out methodInfo))
			{
				return InvokeMethod(mainRequestPath, value, staticMethodServerProxy, node, resourceEndpoint, methodInfo, isExtensionMethod: true, isIndexerMethod: false, useArgumentNode: true);
			}
			if (resourceEndpoint && serverStub.IsFeed && ProxyMap.GetServerStubForEdmTypeName(node.Value, base.ServiceHost) != null)
			{
				ServerStub serverStubForEdmTypeName = ProxyMap.GetServerStubForEdmTypeName(node.Value, base.ServiceHost);
				if (!serverStub.CollectionChildItemType.IsAssignableFrom(serverStubForEdmTypeName.TargetType))
				{
					base.ServiceHost.SendTraceTag(1855745u, TraceLevel.Error, "The type {0} for edm type {1} is not a sub type of {2}", serverStubForEdmTypeName.TargetType.FullName, node.Value, serverStub.CollectionChildItemType.FullName);
					throw new InvalidClientQueryException(Resources.GetString("REST_InvalidTypeOf", node.Value));
				}
				ObjectWithPathName objectWithPathName6 = new ObjectWithPathName();
				objectWithPathName6.Value = value;
				objectWithPathName6.PathName = serverStubForEdmTypeName.TargetTypeScriptClientFullName;
				objectWithPathName6.OfTypeFilter = serverStubForEdmTypeName.TargetType;
				objectWithPathName6.ResultType = ObjectResultType.BuiltIn;
				return objectWithPathName6;
			}
			throw CreateResourceNotFoundException(node.Value);
		}
		if (node.NodeType == EdmParserNodeType.MethodCall)
		{
			string text = node.Value;
			bool isIndexerMethod = false;
			object propValue = null;
			string name;
			if (serverStub.TryGetPropertyInfo(node.Value, base.ProxyContext, out property))
			{
				if (property.IsStatic || property.PropertyODataType != ODataType.Feed)
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				propValue = serverStub.GetPropertyWithMonitoredScope(value, node.Value, base.ProxyContext);
				if (propValue == null)
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				ServerStub serverStub2 = ProxyMap.GetServerStub(propValue.GetType(), base.ServiceHost);
				if (serverStub2 == null)
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				if (!serverStub2.IsClientObjectCollection)
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				if (string.IsNullOrEmpty(serverStub2.CollectionIndexerMethodName))
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				if (node.NodeList.Count == 0)
				{
					ObjectWithPathName objectWithPathName7 = new ObjectWithPathName();
					objectWithPathName7.Value = propValue;
					objectWithPathName7.PathName = property.Name;
					objectWithPathName7.ResultType = ObjectResultType.Property;
					return objectWithPathName7;
				}
				value = propValue;
				text = serverStub2.CollectionIndexerMethodName;
				serverStub = serverStub2;
				isIndexerMethod = true;
			}
			else if (TryGetExtensionProperty(mainRequestPath, value, serverStub, node, out name, out propValue))
			{
				base.ServiceHost.SendTraceTag(5895823u, TraceLevel.Warning, "Extension property access. PropertyName={0}", node.Value);
				if (propValue == null)
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				if (node.NodeList.Count == 0)
				{
					ObjectWithPathName objectWithPathName8 = new ObjectWithPathName();
					objectWithPathName8.Value = propValue;
					objectWithPathName8.PathName = name;
					objectWithPathName8.ResultType = ObjectResultType.Property;
					return objectWithPathName8;
				}
				base.ServiceHost.SendTraceTag(5895824u, TraceLevel.Warning, "Extension property indexer access. PropertyName={0}", name);
				ServerStub serverStub3 = ProxyMap.GetServerStub(propValue.GetType(), base.ServiceHost);
				if (serverStub3 == null)
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				if (!serverStub3.IsClientObjectCollection)
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				if (string.IsNullOrEmpty(serverStub3.CollectionIndexerMethodName))
				{
					throw CreateResourceNotFoundException(node.Value);
				}
				value = propValue;
				text = serverStub3.CollectionIndexerMethodName;
				serverStub = serverStub3;
				isIndexerMethod = true;
			}
			if (TryGetMethodInfo(serverStub, text, out methodInfo))
			{
				return InvokeMethod(mainRequestPath, value, serverStub, node, resourceEndpoint, methodInfo, isExtensionMethod: false, isIndexerMethod, useArgumentNode: true);
			}
			if (TryGetStaticExtensionMethod(serverStub, text, out staticMethodServerProxy, out methodInfo))
			{
				return InvokeMethod(mainRequestPath, value, staticMethodServerProxy, node, resourceEndpoint, methodInfo, isExtensionMethod: true, isIndexerMethod: false, useArgumentNode: true);
			}
			throw CreateResourceNotFoundException(node.Value);
		}
		throw CreateResourceNotFoundException(node.Value);
	}

	private void CheckApiMetadataEnabled()
	{
		if (!base.ServiceHost.ClientRequestServiceSettings.ApiMetadataEnabled)
		{
			base.ServiceHost.SendTraceTag(2213452u, TraceLevel.Error, "API metadata endpoint is not enabled.");
			throw new ResourceNotFoundException();
		}
	}

	private bool TryGetStaticExtensionMethod(ServerStub parameterServerStub, string methodName, out ServerStub staticMethodServerProxy, out MethodInformation methodInfo)
	{
		staticMethodServerProxy = null;
		methodInfo = null;
		IDictionary<string, ServerStub> allExtensionMethodTypes = parameterServerStub.GetAllExtensionMethodTypes(base.ProxyContext);
		if (allExtensionMethodTypes.TryGetValue(methodName, out staticMethodServerProxy) && staticMethodServerProxy.TryGetMethodInfo(methodName, base.ProxyContext, out var method))
		{
			methodInfo = method.CloneAndRemoveFirstParameter();
			return true;
		}
		return false;
	}

	private bool TryGetExtensionProperty(bool mainRequestPath, object value, ServerStub serverProxy, EdmParserNode node, out string name, out object propValue)
	{
		propValue = null;
		if (TryGetStaticExtensionMethod(serverProxy, node.Value, out var staticMethodServerProxy, out var methodInfo) && methodInfo.Parameters.Count == 0)
		{
			propValue = InvokeMethod(mainRequestPath, value, staticMethodServerProxy, node, resourceEndpoint: false, methodInfo, isExtensionMethod: true, isIndexerMethod: false, useArgumentNode: false).Value;
			name = methodInfo.Name;
			return true;
		}
		if (serverProxy.TryGetObjectFromUrlPathSegmentWithMonitoredScope(value, node.Value, base.ProxyContext, out propValue))
		{
			name = node.Value;
			return true;
		}
		name = null;
		return false;
	}

	private ObjectWithPathName InvokeMethod(bool mainRequestPath, object value, ServerStub serverProxy, EdmParserNode node, bool resourceEndpoint, MethodInformation methodInfo, bool isExtensionMethod, bool isIndexerMethod, bool useArgumentNode)
	{
		if (!Utility.IsRESTfulMethodAllowed(methodInfo, isIndexerMethod))
		{
			base.ServiceHost.SendTraceTag(1855746u, TraceLevel.Error, "The method {0} cannot be invoked using REST.", node.Value);
			throw CreateResourceNotFoundException(node.Value);
		}
		bool flag = resourceEndpoint;
		ClientValueCollection clientValueCollection = ((!useArgumentNode) ? new ClientValueCollection(base.ProxyContext) : CreateMethodArgumentsUsingNamedParameters(methodInfo, node.NodeList, resourceEndpoint, mainRequestPath && (methodInfo.WildcardPath || flag)));
		if (resourceEndpoint)
		{
			RESTfulOperationContext.Current.Query = m_query;
			RESTfulOperationContext.Current.RelativeQuery = m_query;
		}
		bool isVoid;
		if (isExtensionMethod)
		{
			clientValueCollection.InsertAtBegin(new ServerObjectClientValue(base.ProxyContext, value));
			object value2 = serverProxy.InvokeStaticMethodWithMonitoredScope(methodInfo.Name, clientValueCollection, base.ProxyContext, out isVoid);
			ObjectWithPathName objectWithPathName = new ObjectWithPathName();
			objectWithPathName.PathName = methodInfo.Name;
			objectWithPathName.Value = value2;
			objectWithPathName.IsVoid = isVoid;
			objectWithPathName.ResultType = ((methodInfo.OperationType == OperationType.Read) ? ObjectResultType.FunctionMethod : ObjectResultType.ActionMethod);
			return objectWithPathName;
		}
		object value3 = serverProxy.InvokeMethodWithMonitoredScope(value, methodInfo.Name, clientValueCollection, base.ProxyContext, out isVoid);
		ObjectWithPathName objectWithPathName2 = new ObjectWithPathName();
		objectWithPathName2.PathName = methodInfo.Name;
		objectWithPathName2.Value = value3;
		objectWithPathName2.IsVoid = isVoid;
		objectWithPathName2.ResultType = ((methodInfo.OperationType == OperationType.Read) ? ObjectResultType.FunctionMethod : ObjectResultType.ActionMethod);
		return objectWithPathName2;
	}

	private void ValidateMethodParameterType(MethodInformation methodInfo, bool allowPostBodyAccess)
	{
		foreach (ParameterInformation parameter in methodInfo.Parameters)
		{
			bool flag = false;
			if (ODataUtility.IsSupportedParameter(parameter, allowPostBodyAccess))
			{
				flag = true;
			}
			if (!flag)
			{
				base.ServiceHost.SendTraceTag(4522432u, TraceLevel.Warning, "The type of parameter {0}, {1} is not supported. Method={2}", parameter.Name, parameter.ParameterType.FullName, methodInfo.Name);
				throw new InvalidClientQueryException(Resources.GetString("NotSupportedParameterInMethod", methodInfo.Name, parameter.Name));
			}
		}
	}

	private ClientValueCollection CreateMethodArgumentsUsingNamedParameters(MethodInformation methodInfo, IList<EdmParserNode> parameterList, bool isLeafSegment, bool allowPostBodyAccess)
	{
		if (methodInfo == null)
		{
			throw new ArgumentNullException("methodInfo");
		}
		if (parameterList == null)
		{
			throw new ArgumentNullException("parameterList");
		}
		ValidateMethodParameterType(methodInfo, allowPostBodyAccess);
		bool hasUrlPathParameter = parameterList.Count > 0;
		ClientValueCollection clientValueCollection = new ClientValueCollection(base.ProxyContext);
		if (parameterList.Count == 1)
		{
			if (methodInfo.Parameters.Count == 0)
			{
				throw new InvalidClientQueryException(Resources.GetString("MethodHasNoParameter", methodInfo.Name));
			}
			ClientValue clientValueFromEdmParserNode = GetClientValueFromEdmParserNode(parameterList[0], methodInfo.Parameters[0], methodInfo);
			clientValueCollection.Set(0, clientValueFromEdmParserNode);
			hasUrlPathParameter = true;
		}
		else
		{
			if (parameterList.Count % 2 != 0)
			{
				base.ServiceHost.SendTraceTag(1855747u, TraceLevel.Error, "The method parameter count is {0} and it's not expected.", parameterList.Count);
				throw new InvalidClientQueryException();
			}
			Dictionary<string, ClientValue> dictionary = new Dictionary<string, ClientValue>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < parameterList.Count - 1; i += 2)
			{
				string value = parameterList[i].Value;
				if (dictionary.ContainsKey(value))
				{
					throw new InvalidClientQueryException(Resources.GetString("DuplicatedEdmMethodParameterName", value));
				}
				int parameterIndex = methodInfo.GetParameterIndex(value);
				ParameterInformation parameterInformation;
				if (parameterIndex >= 0)
				{
					parameterInformation = methodInfo.GetParameter(value);
				}
				else
				{
					if (!FlattedComplexTypeParameterContains(methodInfo, value, out var propInfo))
					{
						throw new InvalidClientQueryException(Resources.GetString("UnknownEdmMethodParameterName", value));
					}
					parameterInformation = new ParameterInformation();
					parameterInformation.Name = propInfo.Name;
					parameterInformation.ParameterODataType = propInfo.PropertyODataType;
					parameterInformation.ParameterType = propInfo.PropertyType;
				}
				ClientValue clientValueFromEdmParserNode2 = GetClientValueFromEdmParserNode(parameterList[i + 1], parameterInformation, methodInfo);
				dictionary.Add(value, clientValueFromEdmParserNode2);
			}
			foreach (KeyValuePair<string, ClientValue> item in dictionary)
			{
				int parameterIndex2 = methodInfo.GetParameterIndex(item.Key);
				if (parameterIndex2 >= 0)
				{
					clientValueCollection.Set(parameterIndex2, item.Value);
					hasUrlPathParameter = true;
				}
			}
			if (ParseFlattedComplexTypeParameters(methodInfo, dictionary, isLeafSegment, hasUrlPathParameter, clientValueCollection, ref allowPostBodyAccess))
			{
				base.ServiceHost.SendTraceTag(3991704u, TraceLevel.Verbose, "Flatted complext type parameters from URL path");
			}
		}
		ParseParametersFromBodyOrQueryString(methodInfo, allowPostBodyAccess, isLeafSegment, hasUrlPathParameter, clientValueCollection);
		SetMethodOptionalParameterDefaultValue(methodInfo, clientValueCollection);
		return clientValueCollection;
	}

	private ClientValue GetClientValueFromEdmParserNode(EdmParserNode edmParserNode, ParameterInformation parameterInfo, MethodInformation methodInfo)
	{
		if (edmParserNode.NodeType == EdmParserNodeType.Literal && edmParserNode.TokenType == Tokens.QueryStringRef)
		{
			string text = QueryStrings[edmParserNode.TokenValue];
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidClientQueryException(Resources.GetString("MissingRequiredQueryString", edmParserNode.TokenValue));
			}
			if (parameterInfo.ParameterODataType == ODataType.Primitive)
			{
				EdmExpressionParser edmExpressionParser = new EdmExpressionParser(text, text);
				if (!edmExpressionParser.TryParseLiteral(out var node))
				{
					throw new InvalidClientQueryException(Resources.GetString("InvalidQueryString", parameterInfo.Name));
				}
				return new EdmClientValue(this, base.ProxyContext, node);
			}
			if (parameterInfo.ParameterODataType == ODataType.ComplexType || parameterInfo.ParameterODataType == ODataType.MultiValue)
			{
				return ParseParameterJsonValue(methodInfo, parameterInfo, text);
			}
			throw new InvalidClientQueryException(Resources.GetString("NotSupportedMethodParameterInQueryString", parameterInfo.Name, methodInfo.Name));
		}
		return new EdmClientValue(this, base.ProxyContext, edmParserNode);
	}

	private bool ParseFlattedComplexTypeParameters(MethodInformation methodInfo, Dictionary<string, ClientValue> values, bool isLeafSegment, bool hasUrlPathParameter, ClientValueCollection args, ref bool allowPostBodyAccess)
	{
		bool result = false;
		for (int i = 0; i < methodInfo.Parameters.Count; i++)
		{
			ParameterInformation parameterInformation = methodInfo.Parameters[i];
			if (parameterInformation.ParameterODataType != ODataType.ComplexType || parameterInformation.RESTfulParameterSource != RESTfulParameterSource.Path)
			{
				continue;
			}
			ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(parameterInformation.ParameterType, base.ServiceHost);
			if (valueTypeConverter == null)
			{
				throw new ServerProxyNotFoundException(parameterInformation.ParameterType);
			}
			if (allowPostBodyAccess)
			{
				int num = 0;
				foreach (PropertyInformation value in valueTypeConverter.GetAllPropertyInfos(base.ProxyContext).Values)
				{
					if (!value.ReadOnly && value.PropertyType == typeof(Stream))
					{
						if (num > 0)
						{
							throw new ClientServiceException(Resources.GetString("NotSupportedMethodWithMultipleStreamParameters", methodInfo.Name));
						}
						num++;
						values[value.Name] = new ServerObjectClientValue(base.ProxyContext, ReadInputStream());
						allowPostBodyAccess = false;
					}
				}
			}
			if (!hasUrlPathParameter && isLeafSegment)
			{
				foreach (PropertyInformation value2 in valueTypeConverter.GetAllPropertyInfos(base.ProxyContext).Values)
				{
					string text = QueryStrings[value2.Name];
					if (text != null && !value2.ReadOnly && value2.PropertyODataType == ODataType.Primitive)
					{
						base.ServiceHost.SendTraceTag(4281739u, TraceLevel.Verbose, "Found property {0} in query string {1}", value2.Name, text);
						EdmExpressionParser edmExpressionParser = new EdmExpressionParser(text, text);
						if (value2.RESTfulUseRawQueryStringValue)
						{
							values[value2.Name] = new ServerObjectClientValue(base.ProxyContext, text);
							continue;
						}
						if (edmExpressionParser.TryParseLiteral(out var node))
						{
							values[value2.Name] = new EdmClientValue(this, base.ProxyContext, node);
							continue;
						}
						base.ServiceHost.SendTraceTag(4281740u, TraceLevel.Verbose, "The value is not a well-formated EDM literal, treat it as a string. Name={0}, Value={1}", value2.Name, text);
						values[value2.Name] = new ServerObjectClientValue(base.ProxyContext, text);
					}
				}
			}
			NamedClientValueCollection values2 = new NamedClientValueCollection(values);
			object obj = valueTypeConverter.CustomCreateFrom(values2, base.ProxyContext);
			if (obj == null)
			{
				obj = valueTypeConverter.CreateFrom(values2, base.ProxyContext);
			}
			args.Set(i, new ServerObjectClientValue(base.ProxyContext, obj));
			result = true;
		}
		return result;
	}

	private void ParseParametersFromBodyOrQueryString(MethodInformation methodInfo, bool allowPostBodyAccess, bool isLeafSegment, bool hasUrlPathParameter, ClientValueCollection args)
	{
		bool flag = false;
		int num = 0;
		for (int i = 0; i < methodInfo.Parameters.Count; i++)
		{
			ParameterInformation parameterInformation = methodInfo.Parameters[i];
			if (parameterInformation.ParameterODataType == ODataType.MultiValue && parameterInformation.RESTfulParameterSource == RESTfulParameterSource.QueryString && Utility.IsStringKeyDictionary(parameterInformation.ParameterType, out var valueType) && valueType == typeof(string))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (string key in QueryStrings.Keys)
				{
					if (key.Length > 1 && key[0] != '$')
					{
						dictionary[key] = QueryStrings[key];
					}
				}
				args.Set(i, new ServerObjectClientValue(base.ProxyContext, dictionary));
				flag = true;
			}
			if (parameterInformation.ParameterType == typeof(Stream))
			{
				if (num > 0)
				{
					throw new ClientServiceException(Resources.GetString("NotSupportedMethodWithMultipleStreamParameters", methodInfo.Name));
				}
				num++;
				if (allowPostBodyAccess)
				{
					args.Set(i, new ServerObjectClientValue(base.ProxyContext, ReadInputStream()));
					allowPostBodyAccess = false;
				}
			}
		}
		base.ServiceHost.SendTraceTag(3991705u, TraceLevel.Verbose, "isLeafSegment={0}, queryStringParameterDone={1}, hasUrlPathParameter={2}", isLeafSegment, flag, hasUrlPathParameter);
		if (isLeafSegment && !flag && !hasUrlPathParameter)
		{
			for (int j = 0; j < methodInfo.Parameters.Count; j++)
			{
				ParameterInformation parameterInformation2 = methodInfo.Parameters[j];
				string text2 = QueryStrings[parameterInformation2.Name];
				if (string.IsNullOrWhiteSpace(text2))
				{
					continue;
				}
				if (parameterInformation2.ParameterODataType == ODataType.Primitive)
				{
					EdmExpressionParser edmExpressionParser = new EdmExpressionParser(text2, text2);
					if (!edmExpressionParser.TryParseLiteral(out var node))
					{
						throw new InvalidClientQueryException(Resources.GetString("InvalidQueryString", parameterInformation2.Name));
					}
					args.Set(j, new EdmClientValue(this, base.ProxyContext, node));
					continue;
				}
				if (parameterInformation2.ParameterODataType == ODataType.ComplexType || parameterInformation2.ParameterODataType == ODataType.MultiValue)
				{
					ClientValue value = ParseParameterJsonValue(methodInfo, parameterInformation2, text2);
					args.Set(j, value);
					continue;
				}
				throw new InvalidClientQueryException(Resources.GetString("NotSupportedMethodParameterInQueryString", parameterInformation2.Name, methodInfo.Name));
			}
		}
		ParseParametersFromBody(methodInfo, allowPostBodyAccess, isLeafSegment, args);
	}

	private void ParseParametersFromBody(MethodInformation methodInfo, bool allowPostBodyAccess, bool isLeafSegment, ClientValueCollection args)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected I4, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Invalid comparison between Unknown and I4
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		if (!(HttpMethod == "POST") || methodInfo.Parameters.Count <= 0 || !isLeafSegment || !allowPostBodyAccess || !HasPostBody)
		{
			return;
		}
		ChunkStreamBuilder chunkStreamBuilder = new ChunkStreamBuilder();
		chunkStreamBuilder.CopyFrom(ReadInputStream());
		if (chunkStreamBuilder.Length == 0)
		{
			base.ServiceHost.SendTraceTag(1605660u, TraceLevel.Verbose, "The input stream is empty, do not need to read method parameters from POST body.");
			return;
		}
		List<string> parameterNames = ParseParameterNamesFromPayload(chunkStreamBuilder);
		ODataMessageReader val = CreateODataMessageReader(chunkStreamBuilder.CreateReadonlyStream(), m_headers, m_httpMethod);
		ClientCallableEdmModelBuilder instance = ClientCallableEdmModelBuilder.GetInstance(base.ProxyContext);
		IEdmFunctionImport val2 = instance.CreateFunctionImportForMethodBodyParser(methodInfo, parameterNames, base.ProxyContext);
		ODataParameterReader val3 = val.CreateODataParameterReader(val2);
		while (val3.Read())
		{
			ODataParameterReaderState state = val3.State;
			switch (state - 1)
			{
			case 0:
			{
				int parameterIndex2 = methodInfo.GetParameterIndex(val3.Name);
				ODataPropertyClientValue value = new ODataPropertyClientValue(val3.Value, base.ProxyContext);
				args.Set(parameterIndex2, value);
				break;
			}
			case 1:
			{
				int parameterIndex = methodInfo.GetParameterIndex(val3.Name);
				List<object> list = new List<object>();
				ODataCollectionReader val4 = val3.CreateCollectionReader();
				while (val4.Read())
				{
					ODataCollectionReaderState state2 = val4.State;
					if ((int)state2 == 2)
					{
						list.Add(val4.Item);
					}
				}
				ODataCollectionValue val5 = new ODataCollectionValue();
				val5.Items = list;
				args.Set(parameterIndex, new ODataPropertyClientValue((object)val5, base.ProxyContext));
				break;
			}
			}
		}
	}

	private List<string> ParseParameterNamesFromPayload(ChunkStreamBuilder sb)
	{
		List<string> list = new List<string>();
		using (TextReader reader = new StreamReader(sb.CreateReadonlyStream(owner: false)))
		{
			using JsonReader jsonReader = new JsonReader(reader, JsonReaderOptions.DoNotUseEscapedToken | JsonReaderOptions.IgnoreStringValue);
			try
			{
				Dictionary<string, object> dictionary = jsonReader.ReadDictionary();
				if (dictionary != null)
				{
					foreach (string key in dictionary.Keys)
					{
						list.Add(key);
					}
				}
			}
			catch (FormatException ex)
			{
				base.ProxyContext.ServiceHost.SendTraceTag(2376867u, TraceLevel.Error, "Error when parse parameter names from payload", ex.ToString());
				throw new InvalidClientQueryException(ex.Message);
			}
		}
		return list;
	}

	private void SetMethodOptionalParameterDefaultValue(MethodInformation methodInfo, ClientValueCollection args)
	{
		for (int i = 0; i < methodInfo.Parameters.Count; i++)
		{
			ParameterInformation parameterInformation = methodInfo.Parameters[i];
			if (parameterInformation.IsOptional && !args.HasExplictValue(i))
			{
				args.Set(i, new ServerObjectClientValue(base.ProxyContext, parameterInformation.DefaultValue));
			}
		}
	}

	private bool FlattedComplexTypeParameterContains(MethodInformation methodInfo, string parName, out PropertyInformation propInfo)
	{
		bool result = false;
		propInfo = null;
		foreach (ParameterInformation parameter in methodInfo.Parameters)
		{
			if (parameter.ParameterODataType == ODataType.ComplexType && parameter.RESTfulParameterSource == RESTfulParameterSource.Path)
			{
				ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(parameter.ParameterType, base.ServiceHost);
				if (valueTypeConverter != null && valueTypeConverter.TryGetPropertyInfo(parName, base.ProxyContext, out propInfo))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private ClientValue ParseParameterJsonValue(MethodInformation methodInfo, ParameterInformation parameterInfo, string parameterValue)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Invalid comparison between Unknown and I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Invalid comparison between Unknown and I4
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		string text = parameterValue.Trim();
		string pattern = "^\\{\\s*(\\'|\")results(\\'|\")\\s*:\\s*";
		if (Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase) && text.EndsWith("}", StringComparison.OrdinalIgnoreCase))
		{
			text = Regex.Replace(text, pattern, "");
			text = text.Substring(0, text.Length - 1);
			base.ServiceHost.SendTraceTag(5805405u, TraceLevel.Warning, "Original parameter value is {0}. It is changed to {1}", parameterValue, text);
			parameterValue = text;
		}
		string s = "{ '" + parameterInfo.Name + "':" + parameterValue + "}";
		MemoryStream inputStream = new MemoryStream(Encoding.UTF8.GetBytes(s));
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		dictionary["Content-Type"] = "application/json; odata=verbose";
		List<string> list = new List<string>();
		list.Add(parameterInfo.Name);
		ODataMessageReader val = CreateODataMessageReader(inputStream, dictionary, m_httpMethod);
		IEdmFunctionImport val2 = ClientCallableEdmModelBuilder.GetInstance(base.ProxyContext).CreateFunctionImportForMethodBodyParser(methodInfo, list, base.ProxyContext);
		ODataParameterReader val3 = val.CreateODataParameterReader(val2);
		val3.Read();
		if ((int)val3.State == 1)
		{
			return new ODataPropertyClientValue(val3.Value, base.ProxyContext);
		}
		if ((int)val3.State == 2)
		{
			List<object> list2 = new List<object>();
			ODataCollectionReader val4 = val3.CreateCollectionReader();
			while (val4.Read())
			{
				ODataCollectionReaderState state = val4.State;
				if ((int)state == 2)
				{
					list2.Add(val4.Item);
				}
			}
			ODataCollectionValue val5 = new ODataCollectionValue();
			val5.Items = list2;
			return new ODataPropertyClientValue((object)val5, base.ProxyContext);
		}
		throw new ClientServiceException(Resources.GetString("CannotDeserializeData", parameterInfo.ParameterType.FullName));
	}

	private ResourceNotFoundException CreateResourceNotFoundException(string resource)
	{
		return new ResourceNotFoundException(Resources.GetString("CannotFindResource", resource));
	}

	private bool TryGetMethodInfo(ServerStub serverStub, string name, out MethodInformation method)
	{
		return serverStub.TryGetMethodInfo(name, base.ProxyContext, out method);
	}

	public override void Dispose()
	{
		if (!m_disposed)
		{
			if (m_outputStream != null)
			{
				m_outputStream.Close();
				m_outputStream = null;
			}
			if (m_sb != null)
			{
				m_sb.Close();
				m_sb = null;
			}
			m_disposed = true;
		}
	}
}
