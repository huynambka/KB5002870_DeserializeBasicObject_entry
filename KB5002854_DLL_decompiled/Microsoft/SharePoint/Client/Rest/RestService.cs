using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceModel.Web;
using System.Text;
using System.Web;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client.Rest;

internal class RestService : IRESTfulService
{
	private static readonly Guid AdditionalHeadersKillSwitchId = new Guid("0138B2C8-3255-41B8-9A6B-91B463238457");

	private static readonly Guid InitPathKillSwitchId = new Guid("C7BE5B82-A631-4D01-BB6E-CAA32934FAA1");

	public Stream ProcessQuery(ClientServiceHost serviceHost, Stream inputStream, IList<IDisposable> pendingDisposableContainer)
	{
		if (serviceHost == null)
		{
			throw new ArgumentNullException("serviceHost");
		}
		serviceHost.SendTraceTag(2185097u, TraceLevel.Verbose, "Processing RESTful queries");
		if (Utility.ShouldForceAuthentication(HttpContext.Current))
		{
			serviceHost.SendTraceTag(2185098u, TraceLevel.Warning, "The user is not authenticated, send access denied. NullUser={0}, NullIdentity={1}, IsAuthenticated={2}", HttpContext.Current.User == null, HttpContext.Current.User != null && HttpContext.Current.User.Identity == null, HttpContext.Current.User != null && HttpContext.Current.User.Identity != null && HttpContext.Current.User.Identity.IsAuthenticated);
			serviceHost.SendAccessDeniedHeader();
			return new MemoryStream();
		}
		WebOperationContext.Current.OutgoingResponse.ContentType = "application/atom+xml; charset=utf-8";
		Utility.SetBrowserCacheHeaders(HttpContext.Current);
		if (inputStream == null)
		{
			inputStream = new MemoryStream();
		}
		string text = WebOperationContext.Current.IncomingRequest.Method;
		if (text != null)
		{
			text = text.ToUpperInvariant();
		}
		long? num = 0L;
		switch (text)
		{
		case "POST":
		case "PUT":
		case "MERGE":
		case "PATCH":
			num = Utility.GetWebOperationContextIncomingRequestContentLength(serviceHost);
			break;
		}
		string etagIfMatch = null;
		if (WebOperationContext.Current.IncomingRequest.IfMatch != null)
		{
			etagIfMatch = WebOperationContext.Current.IncomingRequest.IfMatch.FirstOrDefault();
		}
		string etagIfNoneMatch = null;
		if (WebOperationContext.Current.IncomingRequest.IfNoneMatch != null)
		{
			etagIfNoneMatch = WebOperationContext.Current.IncomingRequest.IfNoneMatch.FirstOrDefault();
		}
		inputStream = new RestInputStream(inputStream, hasStreamOwnership: false, num);
		Utility.SetIsClientQuery(HttpContext.Current);
		Stream result = null;
		try
		{
			string path = Utility.GetWebOperationContextIncomingRequestQueryPath();
			serviceHost.InitRESTfulRequestPath(path);
			if (!KillSwitch.Instance.IsActivated(InitPathKillSwitchId, "04/10/2018", "InitPathKillSwitchId"))
			{
				InitUrlPathPartitionAndAdjustPath(serviceHost, ref path);
			}
			if (!serviceHost.OnBeginRequest())
			{
				return new MemoryStream();
			}
			try
			{
				if (KillSwitch.Instance.IsActivated(InitPathKillSwitchId, "04/10/2018", "InitPathKillSwitchId"))
				{
					InitUrlPathPartitionAndAdjustPath(serviceHost, ref path);
				}
				int num2 = path.IndexOf('/');
				string urlSegment;
				string path2;
				if (num2 >= 0)
				{
					urlSegment = path.Substring(0, num2);
					path2 = ((num2 == path.Length) ? string.Empty : path.Substring(num2 + 1));
				}
				else
				{
					urlSegment = path;
					path2 = string.Empty;
				}
				if (num.HasValue && num > serviceHost.ClientRequestServiceSettings.MaxReceivedMessageSizeOrDefault)
				{
					throw new InvalidClientQueryException(Resources.GetString("RequestMessageSizeTooBig", serviceHost.ClientRequestServiceSettings.MaxReceivedMessageSizeOrDefault));
				}
				IRESTfulRequestHandler iRESTfulRequestHandler = ProxyMap.TryGetRequestHandler(urlSegment, serviceHost);
				if (iRESTfulRequestHandler != null)
				{
					using IClientServiceMonitoredScope clientServiceMonitoredScope = serviceHost.CreateMonitoredScope(iRESTfulRequestHandler.GetType(), "ProcessRequest");
					try
					{
						result = iRESTfulRequestHandler.ProcessRequest(path2, inputStream);
					}
					catch (Exception exception)
					{
						clientServiceMonitoredScope.LogException(exception);
						throw;
					}
				}
				else
				{
					if (text == "POST")
					{
						string text2 = WebOperationContext.Current.IncomingRequest.Headers["X-HTTP-Method"];
						switch (text2)
						{
						case "PUT":
						case "DELETE":
						case "MERGE":
						case "PATCH":
							text = text2;
							break;
						}
					}
					Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					string[] allKeys = WebOperationContext.Current.IncomingRequest.Headers.AllKeys;
					foreach (string text3 in allKeys)
					{
						dictionary[text3] = WebOperationContext.Current.IncomingRequest.Headers[text3];
					}
					serviceHost.SendTraceTag(4535068u, TraceLevel.Warning, "Accept Header: {0}", WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.Accept]);
					serviceHost.SendTraceTag(4535069u, TraceLevel.Warning, "Content-Type Header: {0}", WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.ContentType]);
					NameValueCollection queryParameters = WebOperationContext.Current.IncomingRequest.UriTemplateMatch.QueryParameters;
					using RestRequestProcessorBase restRequestProcessorBase = CreateRestRequestProcessor(serviceHost, text, path, queryParameters, dictionary, etagIfMatch, etagIfNoneMatch, inputStream, pendingDisposableContainer);
					using (RESTfulOperationContext.InitCurrent(restRequestProcessorBase))
					{
						try
						{
							using RestRequestResult result2 = restRequestProcessorBase.ProcessRequest();
							result = HandleRestRequestResult(serviceHost, result2);
						}
						catch (Exception ex)
						{
							if (Utility.FIsFatalException(ex))
							{
								throw;
							}
							RestRequestResult result3 = HandleRestException(serviceHost, ex);
							result = HandleRestRequestResult(serviceHost, result3);
						}
					}
				}
			}
			finally
			{
				serviceHost.OnEndRequest();
			}
		}
		catch (Exception ex2)
		{
			if (Utility.FIsFatalException(ex2))
			{
				serviceHost.SendTraceTag(1406337u, TraceLevel.Error, ex2.ToString());
				throw;
			}
			RestRequestResult result4 = HandleRestException(serviceHost, ex2);
			result = HandleRestRequestResult(serviceHost, result4);
		}
		finally
		{
			inputStream?.Close();
		}
		return result;
	}

	private static RestRequestProcessorBase CreateRestRequestProcessor(ClientServiceHost serviceHost, string httpMethod, string path, NameValueCollection queryStrings, Dictionary<string, string> headers, string etagIfMatch, string etagIfNoneMatch, Stream inputStream, IList<IDisposable> pendingDisposableContainer)
	{
		if (httpMethod == "POST" && string.Equals(path, "$batch", StringComparison.OrdinalIgnoreCase))
		{
			serviceHost.SendTraceTag(5890591u, TraceLevel.Warning, "Batch request");
			return new RestBatchRequestProcessor(inputStream, serviceHost, headers, httpMethod, pendingDisposableContainer);
		}
		return new RestRequestProcessor(inputStream, serviceHost, null, httpMethod, WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.Accept], path, queryStrings, etagIfMatch, etagIfNoneMatch, headers, pendingDisposableContainer);
	}

	private Stream HandleRestRequestResult(ClientServiceHost serviceHost, RestRequestResult result)
	{
		WebOperationContext.Current.OutgoingResponse.ContentType = result.ContentType;
		if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.StatusCode.HasValue)
		{
			WebOperationContext.Current.OutgoingResponse.StatusCode = RESTfulOperationContext.Current.StatusCode.Value;
		}
		else if (result.StatusCode.HasValue)
		{
			WebOperationContext.Current.OutgoingResponse.StatusCode = result.StatusCode.Value;
		}
		if (result.StatusDescriptionOverride != null)
		{
			WebOperationContext.Current.OutgoingResponse.StatusDescription = result.StatusDescriptionOverride;
		}
		switch (WebOperationContext.Current.OutgoingResponse.StatusCode)
		{
		case HttpStatusCode.NoContent:
			result.SuppressEntityBody = true;
			break;
		case HttpStatusCode.NotModified:
			result.SuppressEntityBody = true;
			break;
		case HttpStatusCode.Unauthorized:
			serviceHost.SendAccessDeniedHeader();
			break;
		}
		if (result.SuppressEntityBody.HasValue)
		{
			WebOperationContext.Current.OutgoingResponse.SuppressEntityBody = result.SuppressEntityBody.Value;
		}
		if (!string.IsNullOrEmpty(result.ETag))
		{
			WebOperationContext.Current.OutgoingResponse.ETag = result.ETag;
		}
		else if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.ETag != null)
		{
			WebOperationContext.Current.OutgoingResponse.ETag = RESTfulOperationContext.Current.ETag;
		}
		if (RESTfulOperationContext.Current != null && !string.IsNullOrEmpty(RESTfulOperationContext.Current.ContentTag))
		{
			WebOperationContext.Current.OutgoingResponse.Headers["X-SP-CONTENTTAG"] = RESTfulOperationContext.Current.ContentTag;
		}
		if (RESTfulOperationContext.Current != null && !string.IsNullOrEmpty(RESTfulOperationContext.Current.CardActionStatus))
		{
			WebOperationContext.Current.OutgoingResponse.Headers["CARD-ACTION-STATUS"] = RESTfulOperationContext.Current.CardActionStatus;
		}
		if (RESTfulOperationContext.Current != null && !string.IsNullOrEmpty(RESTfulOperationContext.Current.CardUpdateInBody))
		{
			WebOperationContext.Current.OutgoingResponse.Headers["CARD-UPDATE-IN-BODY"] = RESTfulOperationContext.Current.CardUpdateInBody;
		}
		if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.Location != null)
		{
			WebOperationContext.Current.OutgoingResponse.Headers["LOCATION"] = RESTfulOperationContext.Current.Location.AbsoluteUri;
		}
		else if (result.Location != null)
		{
			WebOperationContext.Current.OutgoingResponse.Headers["LOCATION"] = result.Location.AbsoluteUri;
		}
		if (RESTfulOperationContext.Current != null && !string.IsNullOrEmpty(RESTfulOperationContext.Current.ResponseStreamAcceptRanges))
		{
			WebOperationContext.Current.OutgoingResponse.Headers[HttpResponseHeader.AcceptRanges] = RESTfulOperationContext.Current.ResponseStreamAcceptRanges;
		}
		if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.ResponseStreamContentLength > 0)
		{
			WebOperationContext.Current.OutgoingResponse.Headers[HttpResponseHeader.ContentLength] = RESTfulOperationContext.Current.ResponseStreamContentLength.ToString(CultureInfo.InvariantCulture);
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Response.Headers["CONTENT-LENGTH"] = RESTfulOperationContext.Current.ResponseStreamContentLength.ToString(CultureInfo.InvariantCulture);
			}
		}
		if (RESTfulOperationContext.Current != null && !string.IsNullOrEmpty(RESTfulOperationContext.Current.ResponseStreamContentRange))
		{
			WebOperationContext.Current.OutgoingResponse.Headers[HttpResponseHeader.ContentRange] = RESTfulOperationContext.Current.ResponseStreamContentRange;
		}
		if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.ResponseReturnOriginalStream)
		{
			WebOperationContext.Current.OutgoingResponse.Headers["X-SP-RETURNORIGINALSTREAM"] = "true";
		}
		WebOperationContext.Current.OutgoingResponse.Headers["DATASERVICEVERSION"] = "3.0";
		if (!KillSwitch.Instance.IsActivated(AdditionalHeadersKillSwitchId, "1/10/2018", "AdditionalHeadersKillSwitchId") && result.AdditionalHeaders != null)
		{
			WebOperationContext.Current.OutgoingResponse.Headers.Add(result.AdditionalHeaders);
		}
		Stream result2 = ((result.StreamBuilder == null) ? result.DetachRawStream() : result.DetachStreamBuilder().CreateReadonlyStream());
		AddDownloadOptionsIfNecessary(WebOperationContext.Current.OutgoingResponse.ContentType, result.ContentDispositionFileNameQuotedString);
		return result2;
	}

	internal static RestRequestResult HandleRestException(ClientServiceHost serviceHost, Exception ex)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		serviceHost.SendTraceTag(5890592u, TraceLevel.Warning, "RestException={0}", ex);
		ErrorInformation errorInformation = ClientMethodsProcessor.GetErrorInformation(ex, serviceHost);
		Uri serviceBaseUriWithPathPartition = serviceHost.ServiceBaseUriWithPathPartition;
		ChunkStreamBuilder chunkStreamBuilder = new ChunkStreamBuilder();
		Stream stream = new OutputChunkStream(chunkStreamBuilder);
		ODataMessageWriter val;
		RestResponseMessage responseMessage;
		try
		{
			val = CreateODataMessageWriter(stream, WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.Accept], serviceBaseUriWithPathPartition, null, (ODataPayloadKind)10, serviceHost, null, out responseMessage);
		}
		catch (Exception e)
		{
			if (Utility.FIsFatalException(e))
			{
				throw;
			}
			val = CreateODataMessageWriter(stream, "application/xml", serviceBaseUriWithPathPartition, null, (ODataPayloadKind)10, serviceHost, null, out responseMessage);
		}
		string message = errorInformation.Message;
		ODataError val2 = new ODataError();
		val2.Message = message;
		val2.MessageLanguage = CultureInfo.CurrentUICulture.Name;
		val2.InnerError = new ODataInnerError(ex);
		if (!string.IsNullOrEmpty(errorInformation.RESTfulErrorCode))
		{
			val2.ErrorCode = errorInformation.RESTfulErrorCode;
		}
		else
		{
			val2.ErrorCode = errorInformation.ErrorCode.ToString(CultureInfo.InvariantCulture) + ", " + errorInformation.ErrorTypeName;
		}
		if (errorInformation.InstanceAnnotations != null)
		{
			ClientServiceOperationContext current = ClientServiceOperationContext.Current;
			if (current != null)
			{
				foreach (ErrorInstanceAnnotation instanceAnnotation in errorInformation.InstanceAnnotations)
				{
					ODataInstanceAnnotation item = new ODataInstanceAnnotation(instanceAnnotation.Namespace + '.' + instanceAnnotation.Name, (ODataValue)ODataSerializeUtility.ToODataValue(instanceAnnotation.Value, current.ProxyContext, ignoreNullPropertiesFromResponse: false, wrapPrimitives: true));
					val2.InstanceAnnotations.Add(item);
				}
			}
			else
			{
				serviceHost.SendTraceTag(24166802u, TraceLevel.Warning, "HandleRestException: ClientServiceOperationContext.Current is null");
			}
		}
		val.WriteError(val2, serviceHost.ClientCallableSettings.EnableStackTrace);
		stream.Close();
		RestRequestResult restRequestResult = new RestRequestResult(responseMessage.GetContentType(), chunkStreamBuilder);
		restRequestResult.StatusCode = errorInformation.HttpStatusCode.Value;
		restRequestResult.StatusDescriptionOverride = errorInformation.HttpStatusDescriptionOverride;
		if (!KillSwitch.Instance.IsActivated(AdditionalHeadersKillSwitchId, "1/10/2018", "AdditionalHeadersKillSwitchId"))
		{
			restRequestResult.AdditionalHeaders = errorInformation.AdditionalHeaders;
		}
		switch (restRequestResult.StatusCode)
		{
		case HttpStatusCode.MovedPermanently:
		case HttpStatusCode.Found:
		case HttpStatusCode.SeeOther:
		case HttpStatusCode.TemporaryRedirect:
		case (HttpStatusCode)308:
			if (!string.IsNullOrWhiteSpace(errorInformation.ErrorValue))
			{
				if (Uri.TryCreate(errorInformation.ErrorValue, UriKind.RelativeOrAbsolute, out var result))
				{
					restRequestResult.Location = result;
					break;
				}
				serviceHost.SendTraceTag(9266320u, TraceLevel.Error, "[ErrorInformation.ErrorValue={0}] is an invalid Uri for HTTP status code {1}.", errorInformation.ErrorValue, errorInformation.HttpStatusCode);
			}
			else
			{
				serviceHost.SendTraceTag(9266321u, TraceLevel.Error, "ErrorInformation.ErrorValue has an empty Uri for HTTP status code {0}.", errorInformation.HttpStatusCode);
			}
			break;
		}
		return restRequestResult;
	}

	internal static ODataMessageWriter CreateODataMessageWriter(Stream stream, string acceptHeaderValue, Uri serviceBaseUri, ODataPayloadKind payloadKind, ClientServiceHost serviceHost, RESTfulQuery query, out RestResponseMessage responseMessage)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return CreateODataMessageWriter(stream, acceptHeaderValue, serviceBaseUri, null, payloadKind, serviceHost, query, out responseMessage);
	}

	internal static ODataMessageWriter CreateODataMessageWriter(Stream stream, string orginalAcceptHeaderValue, Uri serviceBaseUri, IEdmModel edmModel, ODataPayloadKind payloadKind, ClientServiceHost serviceHost, RESTfulQuery query, out RestResponseMessage responseMessage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_00de: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		string text = AdjustAccpetHeader(orginalAcceptHeaderValue, payloadKind, serviceHost);
		responseMessage = new RestResponseMessage(stream);
		ODataMessageExtensions.PreferenceAppliedHeader((IODataResponseMessage)(object)responseMessage).AnnotationFilter = "*";
		ODataMessageWriterSettings val = new ODataMessageWriterSettings();
		((ODataMessageWriterSettingsBase)val).Indent = false;
		((ODataMessageWriterSettingsBase)val).CheckCharacters = false;
		val.BaseUri = serviceBaseUri;
		val.Version = (ODataVersion)2;
		ODataMessageWriterSettings val2 = val;
		val2.SetContentType(text, (string)null);
		string text2 = null;
		if (query != null && query.Select != null && !string.IsNullOrEmpty(query.Select.SelectQuery))
		{
			text2 = query.Select.SelectQuery;
		}
		val2.SetMetadataDocumentUri(new Uri(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { serviceBaseUri, "$metadata" })), text2);
		val2.AutoComputePayloadMetadataInJson = true;
		ODataMessageWriter val3 = new ODataMessageWriter((IODataResponseMessage)(object)responseMessage, val2, edmModel);
		try
		{
			ODataUtils.SetHeadersForPayload(val3, payloadKind);
			return val3;
		}
		catch (ODataContentTypeException ex)
		{
			ODataContentTypeException ex2 = ex;
			serviceHost.SendTraceTag(5805406u, TraceLevel.Error, "Invalid Accept: {0}. Exception: {1}", text, ((object)ex2).ToString());
			ClientServiceException ex3 = new ClientServiceException(Resources.GetString("InvalidHttpHeader", "ACCEPT"));
			ex3.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = HttpStatusCode.NotAcceptable
			};
			throw ex3;
		}
	}

	private static string AdjustAccpetHeader(string originalAcceptHeader, ODataPayloadKind payloadKind, ClientServiceHost serviceHost)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ValidateAcceptHeader(originalAcceptHeader, payloadKind);
			return originalAcceptHeader;
		}
		catch (Exception ex)
		{
			serviceHost.SendTraceTag(5841300u, TraceLevel.Warning, "The accept header {0} is invalid.", originalAcceptHeader, ex.ToString());
			try
			{
				string text = originalAcceptHeader.Replace(" ", string.Empty);
				ValidateAcceptHeader(text, payloadKind);
				return text;
			}
			catch (Exception ex2)
			{
				serviceHost.SendTraceTag(5841301u, TraceLevel.Warning, "The accept header {0} is invalid after trimming space.", originalAcceptHeader, ex2.ToString());
				return "*/*";
			}
		}
	}

	private static void ValidateAcceptHeader(string accept, ODataPayloadKind payloadKind)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		MemoryStream stream = new MemoryStream();
		RestResponseMessage restResponseMessage = new RestResponseMessage(stream);
		ODataMessageWriterSettings val = new ODataMessageWriterSettings();
		val.SetContentType(accept, (string)null);
		ODataMessageWriter val2 = new ODataMessageWriter((IODataResponseMessage)(object)restResponseMessage, val);
		try
		{
			ODataUtils.SetHeadersForPayload(val2, payloadKind);
			restResponseMessage.GetHeader("Content-Type");
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private void AddDownloadOptionsIfNecessary(string contentType, string contentDispositonFileNameQuotedString)
	{
		if (contentType.IndexOf("xml", StringComparison.OrdinalIgnoreCase) < 0 && contentType.IndexOf("json", StringComparison.OrdinalIgnoreCase) < 0 && contentType.IndexOf("jpeg", StringComparison.OrdinalIgnoreCase) < 0 && contentType.IndexOf("png", StringComparison.OrdinalIgnoreCase) < 0)
		{
			WebOperationContext.Current.OutgoingResponse.Headers["X-Download-Options"] = "noopen";
			string text = "attachment";
			if (!string.IsNullOrWhiteSpace(contentDispositonFileNameQuotedString))
			{
				text = text + "; filename=" + contentDispositonFileNameQuotedString;
			}
			WebOperationContext.Current.OutgoingResponse.Headers["Content-Disposition"] = text;
		}
	}

	private void InitUrlPathPartitionAndAdjustPath(ClientServiceHost serviceHost, ref string path)
	{
		ProxyMap.GetUrlPathPartitionAndAdjustedPath(serviceHost, path, out var partition, out var newPath);
		serviceHost.SendTraceTag(6604116u, TraceLevel.Info, "Set partition='{0}' and adjust path from '{1}' to '{2}'", partition, path, newPath);
		serviceHost.RESTfulRequestPathPartition = partition;
		path = newPath;
	}

	public void SerializeToOData(object value, Uri baseUri, ODataSerializationOptions options, TextWriter writer)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		if (baseUri == null)
		{
			throw new ArgumentNullException("baseUri");
		}
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (options == null)
		{
			options = new ODataSerializationOptions();
		}
		ProxyContext proxyContext = new ProxyContext();
		ServerStub serverStub = null;
		if (value != null)
		{
			Type type = value.GetType();
			serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
		}
		ODataPayloadKind payloadKind = ((serverStub != null) ? ((ODataPayloadKind)(!serverStub.IsFeed)) : ((ODataPayloadKind)2));
		proxyContext.ODataSerializer = new ODataSerializer();
		proxyContext.MetadataLevel = ODataMetadataLevel.MinimalMetadata;
		NameValueCollection queryStrings = HttpUtility.ParseQueryString(options.Query ?? string.Empty);
		RESTfulQuery query = RestRequestProcessor.CreateRestQueryFromQueryStrings(queryStrings, proxyContext.ServiceHost);
		RestResponseMessage responseMessage = null;
		ChunkStreamBuilder chunkStreamBuilder = new ChunkStreamBuilder();
		OutputChunkStream stream = new OutputChunkStream(chunkStreamBuilder);
		ODataMessageWriter val = CreateODataMessageWriter(stream, "application/json", baseUri, payloadKind, proxyContext.ServiceHost, query, out responseMessage);
		try
		{
			if (serverStub == null)
			{
				ODataProperty val2 = new ODataProperty();
				val2.Name = "value";
				val2.Value = ODataSerializeUtility.ToODataValue(value, proxyContext);
				val.WriteProperty(val2);
			}
			else
			{
				ODataWriter val3 = ((!serverStub.IsFeed) ? val.CreateODataEntryWriter() : val.CreateODataFeedWriter());
				Uri objectUrlPath = serverStub.GetObjectUrlPath(value);
				proxyContext.EdmModel = new AggregatedEdmModel(proxyContext, EdmModelUsage.Default, value);
				ODataSerializeUtility.Write(value, serverStub, objectUrlPath, val3, query, proxyContext);
				val3.Flush();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		char[] array = new char[1024];
		using StreamReader streamReader = new StreamReader(chunkStreamBuilder.CreateReadonlyStream(), Encoding.UTF8);
		int count;
		while ((count = streamReader.Read(array, 0, array.Length)) > 0)
		{
			writer.Write(array, 0, count);
		}
	}
}
