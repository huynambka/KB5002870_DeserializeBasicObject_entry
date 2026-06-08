using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.ServiceModel.Web;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities.Mime;

namespace Microsoft.SharePoint.Client;

internal class ClientRequestServiceImpl
{
	public Stream ProcessQuery(Stream inputStream, IList<IDisposable> pendingDisposableContainer)
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		using (clientServiceHost.CreateMonitoredScope("ClientRequestServiceImpl.ProcessQuery", MonitoredScopeType.AzureTelemetry))
		{
			clientServiceHost.SendTraceTag(2185092u, TraceLevel.Verbose, "Processing CSOM queries");
			if (Utility.ShouldForceAuthentication(HttpContext.Current))
			{
				clientServiceHost.SendTraceTag(2185093u, TraceLevel.Warning, "The user is not authenticated, send access denied. NullUser={0}, NullIdentity={1}, IsAuthenticated={2}", HttpContext.Current.User == null, HttpContext.Current.User != null && HttpContext.Current.User.Identity == null, HttpContext.Current.User != null && HttpContext.Current.User.Identity != null && HttpContext.Current.User.Identity.IsAuthenticated);
				clientServiceHost.SendAccessDeniedHeader();
				return new MemoryStream();
			}
			string contentType = WebOperationContext.Current.IncomingRequest.ContentType;
			string boundary = MimeUtility.GetBoundary(contentType);
			WebOperationContext.Current.OutgoingResponse.ContentType = "application/json; charset=utf-8";
			if (inputStream == null)
			{
				return new MemoryStream();
			}
			Utility.SetIsClientQuery(HttpContext.Current);
			Stream stream = null;
			try
			{
				if (!clientServiceHost.OnBeginRequest())
				{
					clientServiceHost.SendTraceTag(2185094u, TraceLevel.Warning, "OnBeginRequest returns false, do not need to continue process the request.");
					return new MemoryStream();
				}
				try
				{
					long? webOperationContextIncomingRequestContentLength = Utility.GetWebOperationContextIncomingRequestContentLength(clientServiceHost);
					if (webOperationContextIncomingRequestContentLength.HasValue && webOperationContextIncomingRequestContentLength.Value > clientServiceHost.ClientRequestServiceSettings.MaxReceivedMessageSizeOrDefault)
					{
						clientServiceHost.SendTraceTag(2185095u, TraceLevel.Error, "The content length {0} is large than max received message size {1}.", webOperationContextIncomingRequestContentLength.Value, clientServiceHost.ClientRequestServiceSettings.MaxReceivedMessageSizeOrDefault);
						throw new InvalidClientQueryException(Resources.GetString("RequestMessageSizeTooBig", clientServiceHost.ClientRequestServiceSettings.MaxReceivedMessageSizeOrDefault));
					}
					using ClientMethodsProcessor clientMethodsProcessor = new ClientMethodsProcessor(inputStream, clientServiceHost, boundary, pendingDisposableContainer);
					ClientServiceOperationContext.Current.ClientMethodsProcessor = clientMethodsProcessor;
					ClientMethodsProcessorResult clientMethodsProcessorResult = clientMethodsProcessor.Process();
					WebOperationContext.Current.OutgoingResponse.ContentType = clientMethodsProcessorResult.ContentType;
					stream = clientMethodsProcessorResult.OutputStream;
				}
				finally
				{
					clientServiceHost.OnEndRequest();
				}
			}
			catch (Exception ex)
			{
				clientServiceHost?.SendTraceTag(1406299u, TraceLevel.Error, ex.ToString());
				if (Utility.FIsFatalException(ex))
				{
					throw;
				}
				StringBuilder stringBuilder = new StringBuilder();
				JsonWriter jsonWriter = new JsonWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				jsonWriter.StartArrayScope();
				ClientMethodsProcessor.WriteResponseHeader(jsonWriter, ex, clientServiceHost);
				jsonWriter.EndScope();
				jsonWriter.Flush();
				stream = CreateUTF8Stream(stringBuilder.ToString());
			}
			finally
			{
				if (inputStream != null)
				{
					try
					{
						inputStream.Close();
					}
					catch (Exception ex2)
					{
						clientServiceHost.SendTraceTag(1406300u, TraceLevel.Error, ex2.ToString());
					}
				}
			}
			if (stream == null)
			{
				stream = new MemoryStream();
			}
			return stream;
		}
	}

	private MemoryStream CreateUTF8Stream(string str)
	{
		MemoryStream memoryStream = new MemoryStream();
		TextWriter textWriter = new StreamWriter(memoryStream, Encoding.UTF8);
		textWriter.Write(str);
		textWriter.Flush();
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}
}
