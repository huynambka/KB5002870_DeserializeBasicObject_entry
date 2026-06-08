using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client.Rest;

internal class RestBatchRequestProcessor : RestRequestProcessorBase
{
	private Stream m_inputStream;

	private Dictionary<string, string> m_headers;

	private string m_httpMethod;

	private ChunkStreamBuilder m_sb;

	private OutputChunkStream m_outputStream;

	private RestResponseMessage m_responseMessage;

	private IList<IDisposable> m_pendingDisposableContainer;

	private DateTime m_dtTimeout;

	private bool m_disposed;

	internal RestRequestProcessor CurrentRequestProcessor { get; set; }

	public override bool StrongTypedExpandoField => false;

	public override bool CaseInsensitiveMemberName => true;

	internal override RESTfulCreateOperationContext RESTfulCreateOperationContext
	{
		get
		{
			if (CurrentRequestProcessor == null)
			{
				throw new InvalidOperationException();
			}
			return CurrentRequestProcessor.RESTfulCreateOperationContext;
		}
	}

	internal override RESTfulUpdateOperationContext RESTfulUpdateOperationContext
	{
		get
		{
			if (CurrentRequestProcessor == null)
			{
				throw new InvalidOperationException();
			}
			return CurrentRequestProcessor.RESTfulUpdateOperationContext;
		}
	}

	internal override bool EnforceDataValidation
	{
		get
		{
			if (CurrentRequestProcessor == null)
			{
				throw new InvalidOperationException();
			}
			return CurrentRequestProcessor.EnforceDataValidation;
		}
	}

	internal override NamedClientValueCollection RequestValues
	{
		get
		{
			if (CurrentRequestProcessor == null)
			{
				throw new InvalidOperationException();
			}
			return CurrentRequestProcessor.RequestValues;
		}
	}

	internal override string RequestPath
	{
		get
		{
			if (CurrentRequestProcessor == null)
			{
				throw new InvalidOperationException();
			}
			return CurrentRequestProcessor.RequestPath;
		}
	}

	internal override NameValueCollection RequestQueryStrings
	{
		get
		{
			if (CurrentRequestProcessor == null)
			{
				throw new InvalidOperationException();
			}
			return CurrentRequestProcessor.RequestQueryStrings;
		}
	}

	public RestBatchRequestProcessor(Stream inputStream, ClientServiceHost serviceHost, Dictionary<string, string> headers, string httpMethod, IList<IDisposable> pendingDisposableContainer)
		: base(serviceHost, null)
	{
		m_inputStream = inputStream;
		m_headers = headers;
		m_httpMethod = httpMethod;
		m_pendingDisposableContainer = pendingDisposableContainer;
		m_sb = new ChunkStreamBuilder();
		m_outputStream = new OutputChunkStream(m_sb);
		m_responseMessage = new RestResponseMessage(m_outputStream);
	}

	public override RestRequestResult ProcessRequest()
	{
		base.ServiceHost.EnsureRequestHandlers();
		base.ServiceHost.OnRequestExecuting(ClientServiceEventArgs.Empty);
		try
		{
			m_dtTimeout = Utility.GetExecutionTimeout(base.ServiceHost);
			return ProcessBatch();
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

	private RestRequestResult ProcessBatch()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected I4, but got Unknown
		ODataMessageReader val = CreateODataMessageReader(m_inputStream, m_headers, m_httpMethod);
		ODataBatchReader val2 = val.CreateODataBatchReader();
		ODataMessageWriter val3 = new ODataMessageWriter((IODataResponseMessage)(object)m_responseMessage);
		ODataBatchWriter val4 = val3.CreateODataBatchWriter();
		val4.WriteStartBatch();
		int num = 0;
		bool flag = false;
		try
		{
			while (val2.Read())
			{
				ODataBatchReaderState state = val2.State;
				switch ((int)state)
				{
				case 1:
				{
					base.ServiceHost.SendTraceTag(5890583u, TraceLevel.Warning, "Processing {0} operation", num);
					ODataBatchOperationRequestMessage requestMessage = val2.CreateOperationRequestMessage();
					ODataBatchOperationResponseMessage responseMessage = val4.CreateOperationResponseMessage();
					ProcessOneOperation(requestMessage, responseMessage, num);
					num++;
					base.ServiceHost.SendTraceTag(5890584u, TraceLevel.Warning, "Processed {0} operation", num);
					break;
				}
				case 2:
					base.ServiceHost.SendTraceTag(6386720u, TraceLevel.Warning, "Start transaction for changeset");
					if (flag)
					{
						base.ServiceHost.SendTraceTag(6386721u, TraceLevel.Error, "The previous changeset is not closed");
						throw new InvalidClientQueryException();
					}
					StartChangeSet();
					flag = true;
					break;
				case 3:
					base.ServiceHost.SendTraceTag(6386722u, TraceLevel.Warning, "Commit transaction for this changeset");
					EndChangeSet(failedChangeSet: false);
					flag = false;
					break;
				case 5:
					base.ServiceHost.SendTraceTag(5890585u, TraceLevel.Error, "Error when processing batch");
					throw new InvalidClientQueryException();
				}
			}
		}
		finally
		{
			if (flag)
			{
				EndChangeSet(failedChangeSet: true);
			}
		}
		val4.WriteEndBatch();
		val4.Flush();
		string contentType = m_responseMessage.GetContentType();
		return new RestRequestResult(contentType, DetachStreamBuilder());
	}

	private void ProcessOneOperation(ODataBatchOperationRequestMessage requestMessage, ODataBatchOperationResponseMessage responseMessage, int batchItemIndex)
	{
		string header = requestMessage.GetHeader("ACCEPT");
		string header2 = requestMessage.GetHeader("CONTENT-TYPE");
		string header3 = requestMessage.GetHeader("IF-MATCH");
		string header4 = requestMessage.GetHeader("IF-NONE-MATCH");
		string method = requestMessage.Method;
		string description = string.Format(CultureInfo.InvariantCulture, "ContentType '{0}' AcceptHeader '{1}' IfMatchHeader '{2}' HttpMethod '{3}'", header2, header, header3, method);
		using IClientServiceMonitoredScope clientServiceMonitoredScope = base.ServiceHost.CreateMonitoredScope("BatchOperation " + batchItemIndex.ToString(CultureInfo.InvariantCulture), MonitoredScopeType.Api, description);
		RestRequestResult result;
		try
		{
			RESTfulOperationContext.Current.Reset();
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			if (requestMessage.Headers != null)
			{
				foreach (KeyValuePair<string, string> header6 in requestMessage.Headers)
				{
					dictionary[header6.Key] = header6.Value;
					base.ServiceHost.SendTraceTag(5890586u, TraceLevel.Warning, "Header {0}={1}", header6.Key, header6.Value);
				}
			}
			string header5 = requestMessage.GetHeader("CONTENT-ID");
			Uri url = requestMessage.Url;
			base.ServiceHost.SendTraceTag(5890587u, TraceLevel.Warning, "Url={0}", url);
			string text2;
			string text;
			if (url.IsAbsoluteUri)
			{
				if (!base.ServiceHost.ServiceBaseUriWithPathPartition.IsBaseOf(url))
				{
					base.ServiceHost.SendTraceTag(5890588u, TraceLevel.Error, "Url '{0}' is not based on the service uri '{1}'", url, base.ServiceHost.ServiceBaseUriWithPathPartition);
					throw new InvalidClientQueryException();
				}
				text = url.GetComponents(UriComponents.Path, UriFormat.Unescaped);
				string components = base.ServiceHost.ServiceBaseUriWithPathPartition.GetComponents(UriComponents.Path, UriFormat.Unescaped);
				if (text.StartsWith(components, StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(components.Length);
				}
				text2 = url.Query;
			}
			else
			{
				int num = url.OriginalString.IndexOf('?');
				if (num > 0)
				{
					text = url.OriginalString.Substring(0, num);
					text2 = url.OriginalString.Substring(num + 1);
				}
				else
				{
					text = url.OriginalString;
					text2 = string.Empty;
				}
				text = Uri.UnescapeDataString(text);
			}
			base.ServiceHost.SendTraceTag(5890589u, TraceLevel.Warning, "Method={0}, Path={1}, Query={2}, accept={3}, ifMatch={4}", method, text, text2, header, header3);
			NameValueCollection queryStrings = HttpUtility.ParseQueryString(text2);
			using Stream inputStream = requestMessage.GetStream();
			RestRequestProcessor restRequestProcessor = (CurrentRequestProcessor = new RestRequestProcessor(inputStream, base.ServiceHost, base.ProxyContext, method, header, text, queryStrings, header3, header4, dictionary, m_pendingDisposableContainer));
			try
			{
				Utility.ThrowIfTimeout(base.ServiceHost, m_dtTimeout);
				result = restRequestProcessor.Process();
				if (!string.IsNullOrWhiteSpace(header5))
				{
					base.ProxyContext.RESTfulBatchResultObjects["$" + header5] = restRequestProcessor.ResultEntity;
				}
			}
			finally
			{
				CurrentRequestProcessor = null;
			}
		}
		catch (Exception ex)
		{
			clientServiceMonitoredScope.LogException(ex);
			if (Utility.FIsFatalException(ex))
			{
				throw;
			}
			result = RestService.HandleRestException(base.ServiceHost, ex);
		}
		WriteOperationResult(result, responseMessage);
	}

	private void WriteOperationResult(RestRequestResult result, ODataBatchOperationResponseMessage responseMessage)
	{
		using (result)
		{
			responseMessage.SetHeader("CONTENT-TYPE", result.ContentType);
			responseMessage.StatusCode = (int)((!result.StatusCode.HasValue) ? HttpStatusCode.OK : result.StatusCode.Value);
			if (!string.IsNullOrEmpty(result.ETag))
			{
				responseMessage.SetHeader("ETAG", result.ETag);
			}
			if (result.Location != null)
			{
				responseMessage.SetHeader("LOCATION", result.Location.AbsoluteUri);
			}
			Stream stream = ((result.StreamBuilder == null) ? result.DetachRawStream() : result.DetachStreamBuilder().CreateReadonlyStream());
			using Stream target = responseMessage.GetStream();
			if (stream != null)
			{
				using (stream)
				{
					CopyStream(stream, target);
					return;
				}
			}
		}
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

	private static void CopyStream(Stream source, Stream target)
	{
		byte[] array = new byte[1024];
		int count;
		while ((count = source.Read(array, 0, array.Length)) > 0)
		{
			target.Write(array, 0, count);
		}
	}

	private void StartChangeSet()
	{
		foreach (ClientServiceProcessingHandler requestHandler in base.ServiceHost.RequestHandlers)
		{
			requestHandler.TryStartChangeSet();
		}
	}

	private void EndChangeSet(bool failedChangeSet)
	{
		foreach (ClientServiceProcessingHandler requestHandler in base.ServiceHost.RequestHandlers)
		{
			requestHandler.TryEndChangeSet(failedChangeSet);
		}
	}

	internal override void UpdateEntityObjectWithRequestValues(object value)
	{
		if (CurrentRequestProcessor == null)
		{
			throw new InvalidOperationException();
		}
		CurrentRequestProcessor.UpdateEntityObjectWithRequestValues(value);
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
