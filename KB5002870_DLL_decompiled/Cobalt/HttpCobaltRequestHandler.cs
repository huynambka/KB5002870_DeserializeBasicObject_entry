using System;
using System.Collections.Specialized;
using System.IO;
using System.Net.Mime;
using Cobalt.AllMetrics;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt;

public abstract class HttpCobaltRequestHandler
{
	public abstract class Request
	{
		public abstract NameValueCollection Headers { get; }

		public abstract Stream InputStream { get; }
	}

	public abstract class Response
	{
		public abstract ContentType ContentType { get; set; }

		public abstract Stream OutputStream { get; }

		public abstract int StatusCode { get; set; }

		public abstract void AddHeader(string key, string value);
	}

	public void Execute(Request request, Response response, DisposalEscrow disposalEscrow = null)
	{
		using (new LogScope(ComponentId.HttpRequestHandling, Log.Level.Verbose, "HttpCobaltRequestHandler"))
		{
			DisposalEscrow disposalEscrow2 = ((disposalEscrow == null) ? new DisposalEscrow() : null);
			disposalEscrow = disposalEscrow ?? disposalEscrow2;
			using ResourceMonitor monitor = ResourceMonitor.Create();
			using (ComponentTracer.Create(ComponentId.HttpRequestHandling, Log.Level.Info, "Execute", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\HttpCobaltRequestHandler.cs", 61))
			{
				using RequestBatchLogInterceptor requestBatchLogInterceptor = new RequestBatchLogInterceptor();
				using (disposalEscrow2)
				{
					RequestIdTracker requestIdTracker = null;
					RequestBatch requestBatch = new RequestBatch();
					ProtocolVersion protocolVersion = ProtocolVersion.FssHttp;
					bool flag = false;
					ProtocolWriterNew protocolWriterNew = null;
					Error error;
					try
					{
						string text = request.Headers.Get("Content-Type");
						if (text == null)
						{
							response.StatusCode = 415;
							return;
						}
						Atom atom = Atom.CreateFromStreamCopy(request.InputStream);
						AtomBuilder atomBuilder = new AtomBuilder();
						StreamWriter streamWriter = new StreamWriter(atomBuilder);
						streamWriter.WriteLine("Content-Type: {0}", text);
						streamWriter.Flush();
						CobaltStream data = CobaltStream.Get(Atom.CreateFromAtoms(atomBuilder.FinishBuild(), atom));
						using (new LogScope(ComponentId.HttpRequestHandling, Log.Level.Verbose, "Deserializing request"))
						{
							ProtocolReader protocolReader = ProtocolReader.Create(data);
							if (protocolReader is XmlProtocolReader)
							{
								requestBatch.RequestDataElementCollection.TrackingGroupIds = true;
								requestBatch.ResponseDataElementCollection.TrackingGroupIds = true;
							}
							requestBatch.DeserializeInputFromProtocol(protocolReader, out var context);
							protocolVersion = protocolReader.ProtocolVersion;
							flag = true;
							requestIdTracker = (RequestIdTracker)context;
						}
						requestBatchLogInterceptor.Set(requestBatch);
						protocolWriterNew = CreateProtocolWriterNew(response, requestBatch);
						protocolWriterNew?.WriteRequestBatchOutputStart(requestBatch, requestIdTracker);
						error = OnExecuteRequestBatch(requestBatch, disposalEscrow);
					}
					catch (ErrorException ex)
					{
						error = ex.Error;
						Log.WriteTag(7963021u, ComponentId.HttpRequestHandling, Log.Level.Error, $"Request execution threw exception: {ex}. Stack: {ex.StackTrace}");
					}
					catch (Exception ex2)
					{
						error = new Error(ErrorValue.UnhandledException, ex2.Message);
						Log.WriteTag(7963022u, ComponentId.HttpRequestHandling, Log.Level.Error, $"Request execution threw exception: {ex2}. Stack: {ex2.StackTrace}");
					}
					requestBatchLogInterceptor.Dispose();
					if (protocolWriterNew != null)
					{
						try
						{
							protocolWriterNew.WriteRequestBatchOutputEnd(requestBatch, requestIdTracker, flag, protocolVersion, error);
						}
						catch (Exception ex3)
						{
							Log.WriteTag(36488776u, ComponentId.ProtocolSerialization, Log.Level.Error, "Response serialization after RequestBatch execution threw exception: {0}. Stack: {1}", ex3, ex3.StackTrace);
						}
					}
					else
					{
						XmlProtocolWriterBase xmlProtocolWriterBase = XmlProtocolWriterBase.CreateWriter(ProtocolReader.DataFormat.MultiPartMime, requestBatch, response.OutputStream, includeSoapEnvelope: true, delegate(string boundary, string startUri)
						{
							ContentType contentType = new ContentType
							{
								Boundary = boundary,
								MediaType = "multipart/related"
							};
							if (contentType.Parameters == null)
							{
								throw new CatastrophicBugException();
							}
							contentType.Parameters.Add("start", "<" + startUri + ">");
							contentType.Parameters.Add("start-info", "text/xml");
							contentType.Parameters.Add("type", "application/xop+xml");
							response.ContentType = contentType;
							response.AddHeader("MIME-Version", "1.0");
						});
						try
						{
							using (new LogScope(ComponentId.HttpRequestHandling, Log.Level.Verbose, "Serializing request"))
							{
								if (error == null)
								{
									requestBatch.SerializeOutputToProtocol(xmlProtocolWriterBase, protocolVersion, requestIdTracker);
								}
								else
								{
									requestBatch.FailAllIncompleteRequests(error);
									if (protocolVersion == ProtocolVersion.FssHttp && error.ErrorValue == ErrorValue.IrmDocLibarysOnlySupportWebDav)
									{
										FssHttpProtocol.SerializeRoundtripRequestsWithError(requestBatch, error, requestIdTracker, xmlProtocolWriterBase.XmlWriter);
									}
									else if (flag)
									{
										requestBatch.SerializeOutputToProtocol(xmlProtocolWriterBase, protocolVersion, requestIdTracker);
									}
									else
									{
										RequestBatch.SerializeOutputWithError(xmlProtocolWriterBase, protocolVersion, error);
									}
								}
								xmlProtocolWriterBase.Finish();
							}
						}
						catch (Exception ex4)
						{
							error = ((ex4 is ErrorException ex5) ? ex5.Error : new Error(ErrorValue.UnhandledException, ex4.Message));
							Log.WriteTag(7963023u, ComponentId.HttpRequestHandling, Log.Level.Error, $"RequestBatch response serialization threw: {ex4}. Stack: {ex4.StackTrace}");
							RequestBatch.SerializeOutputWithError(xmlProtocolWriterBase, protocolVersion, error);
						}
					}
					response.OutputStream.Flush();
					response.OutputStream.Close();
					requestBatch.GetMetrics<ResourceConsumptionMetrics>(ensureExist: true).SetFromMonitor(monitor);
					OnAfterExecuteRequestBatch(requestBatch);
				}
			}
		}
	}

	protected abstract Error OnExecuteRequestBatch(RequestBatch requestBatch, DisposalEscrow disposalEscrow);

	protected virtual void OnAfterExecuteRequestBatch(RequestBatch requestBatch)
	{
	}

	private static ProtocolWriterNew CreateProtocolWriterNew(Response response, RequestBatch requestBatch)
	{
		if (!XmlProtocolWriterNew.IsStreamingSupported(requestBatch))
		{
			return null;
		}
		return new XmlProtocolWriterNew(response.OutputStream, includeSoapEnvelope: true, delegate(string boundary, string startUri)
		{
			ContentType contentType = new ContentType
			{
				Boundary = boundary,
				MediaType = "multipart/related"
			};
			if (contentType.Parameters == null)
			{
				throw new CatastrophicBugException();
			}
			contentType.Parameters.Add("start", "<" + startUri + ">");
			contentType.Parameters.Add("start-info", "text/xml");
			contentType.Parameters.Add("type", "application/xop+xml");
			response.ContentType = contentType;
			response.AddHeader("MIME-Version", "1.0");
		});
	}
}
