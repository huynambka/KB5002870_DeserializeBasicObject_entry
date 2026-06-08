using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Xml;
using Cobalt.Base;

namespace Cobalt;

public class XmlProtocolWriterNew : ProtocolWriterNew
{
	private readonly Stream _outputStream;

	private readonly string _boundary;

	private readonly string _startUri;

	private readonly XmlWriter _xmlWriter;

	private readonly bool _includeSoapEnvelope;

	private string _binaryContentId;

	private StreamingXmlProtocolWriter.MimePartWriter _binaryMimePartWriter;

	private BinaryProtocolWriterNew _binaryProtocolWriter;

	private RequestBatch _requestBatch;

	private RequestIdTracker _requestIdTracker;

	private StreamingXmlProtocolWriter.MimePartWriter BinaryMimePartWriter
	{
		get
		{
			if (_binaryMimePartWriter == null)
			{
				_binaryMimePartWriter = new StreamingXmlProtocolWriter.MimePartWriter(OutputStream, Boundary, _binaryContentId, "binary", "application/octet-stream", leaveOpen: true);
			}
			return _binaryMimePartWriter;
		}
	}

	private Stream OutputStream => _outputStream;

	private string Boundary => _boundary;

	private string StartUri => _startUri;

	private XmlWriter XmlWriter => _xmlWriter;

	private uint BinaryContentCellRequestId { get; set; }

	public static bool IsStreamingSupported(RequestBatch requestBatch)
	{
		if (requestBatch.RequestCount == 1 && requestBatch.Requests.First().PartitionId == FilePartitionId.Content)
		{
			return Flight.IsActive(3717);
		}
		return false;
	}

	public XmlProtocolWriterNew(Stream outputStream = null, bool includeSoapEnvelope = false, XmlProtocolWriterBase.BeforeStartWrite beforeStartWrite = null, bool writeProtocolPreamble = false)
	{
		if (outputStream == null)
		{
			throw new ArgumentNullException("outputStream");
		}
		_boundary = string.Format(CultureInfo.InvariantCulture, "uuid:{0}+id=1", new object[1] { ArrayGuid.NewGuid().ToString("D", CultureInfo.InvariantCulture) });
		_startUri = "http://tempuri.org/0";
		beforeStartWrite?.Invoke(_boundary, _startUri);
		_outputStream = outputStream;
		if (writeProtocolPreamble)
		{
			WriteProtocolPreamble();
		}
		_xmlWriter = XmlDictionaryWriter.CreateTextWriter(OutputStream, Encoding.UTF8, ownsStream: false);
		StreamingXmlProtocolWriter.MimePartWriter mimePartWriter = new StreamingXmlProtocolWriter.MimePartWriter(OutputStream, Boundary, StartUri, "8bit", "application/xop+xml;charset=utf-8;type=\"text/xml\"", leaveOpen: true);
		mimePartWriter.Start(isFirst: true);
		mimePartWriter.Flush();
		if (includeSoapEnvelope)
		{
			_xmlWriter.WriteStartElement("s:Envelope");
			_xmlWriter.WriteAttributeString("xmlns:s", "http://schemas.xmlsoap.org/soap/envelope/");
			_xmlWriter.WriteStartElement("s:Body");
			_includeSoapEnvelope = true;
		}
	}

	public override void WriteRequestBatchOutputStart(RequestBatch requestBatch, RequestIdTracker requestIdTracker, Predicate<Request> requestFilter = null, Predicate<DataElement> dataElementFilter = null, bool registerForEvents = true)
	{
		if (requestBatch == null)
		{
			throw new ArgumentNullException("requestBatch");
		}
		_requestBatch = requestBatch;
		_requestIdTracker = requestIdTracker;
		CellRequestBatchOption cellRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<CellRequestBatchOption>();
		if (cellRequestBatchOption != null && IsStreamingSupported(requestBatch))
		{
			DataElementCollection responseDataElementCollection = cellRequestBatchOption.Output.ResponseDataElementCollection;
			responseDataElementCollection.OnDataElementsAdded = (DataElementCollection.DataElementsAdded)Delegate.Combine(responseDataElementCollection.OnDataElementsAdded, new DataElementCollection.DataElementsAdded(WriteDataElements));
		}
	}

	public override void WriteRequestBatchOutputEnd(RequestBatch requestBatch, RequestIdTracker idTracker, bool requestBatchDeserializedSuccessfully, ProtocolVersion protocolVersion, Error highLevelError)
	{
		if (requestBatch != _requestBatch)
		{
			throw new ArgumentException("The given RequestBatch does not match the one used earlier during serialization.");
		}
		if (idTracker != _requestIdTracker)
		{
			throw new ArgumentException("The given RequestIdTracker does not match the one used earlier during serialization.");
		}
		if (!requestBatch.HasExecuted && highLevelError == null)
		{
			throw new InvalidOperationException("The RequestBatch must have been executed before writing the end of the protocol output.");
		}
		if (XmlWriter.WriteState != WriteState.Closed)
		{
			WriteXmlInfosetMimePart(_requestBatch, _requestIdTracker, requestBatchDeserializedSuccessfully, protocolVersion, highLevelError);
			if (BinaryContentCellRequestId != 0)
			{
				WriteBinaryMimePartStart();
				_binaryProtocolWriter.WriteDataElements(_requestBatch.CellRequestBatchOption.Output.ResponseDataElementCollection);
			}
		}
		if (BinaryContentCellRequestId != 0)
		{
			_binaryProtocolWriter.WriteRequestBatchOutputEnd(_requestBatch, _requestIdTracker, requestBatchDeserializedSuccessfully, protocolVersion, highLevelError);
			WriteBinaryMimePartEnd();
		}
		_binaryProtocolWriter = null;
		_requestBatch = null;
		_requestIdTracker = null;
	}

	private void WriteDataElements(IEnumerable<DataElement> dataElements)
	{
		if (XmlWriter.WriteState != WriteState.Closed)
		{
			WriteXmlInfosetMimePart(_requestBatch, _requestIdTracker, requestBatchDeserializedSuccessfully: true, ProtocolVersion.FssHttp, null);
			WriteBinaryMimePartStart();
		}
		_binaryProtocolWriter.WriteDataElements(dataElements);
	}

	private void WriteProtocolPreamble()
	{
		if (string.IsNullOrEmpty(Boundary) || string.IsNullOrEmpty(StartUri))
		{
			return;
		}
		ContentType contentType = new ContentType();
		contentType.Boundary = Boundary;
		contentType.MediaType = "multipart/related";
		ContentType contentType2 = contentType;
		if (contentType2.Parameters == null)
		{
			throw new CatastrophicBugException();
		}
		contentType2.Parameters.Add("start", $"<{StartUri}>");
		contentType2.Parameters.Add("start-info", "text/xml");
		contentType2.Parameters.Add("type", "application/xop+xml");
		using StreamWriter streamWriter = new StreamWriter(OutputStream, Encoding.ASCII, 1024, leaveOpen: true);
		streamWriter.Write("Content-Type: {0}{1}", contentType2, "\r\n");
		streamWriter.Write("MIME-Version: {0}{1}", "1.0", "\r\n");
	}

	private void WriteXmlInfosetMimePart(RequestBatch requestBatch, RequestIdTracker idTracker, bool requestBatchDeserializedSuccessfully, ProtocolVersion protocolVersion, Error highLevelError)
	{
		idTracker = idTracker ?? requestBatch.LastRequestIdTracker;
		if (idTracker == null)
		{
			throw new ArgumentNullException("idTracker", "Cannot serialize a RequestBatch to the FSSHTTP protocol without a RequestIdTracker.");
		}
		try
		{
			using (new LogScope(ComponentId.HttpRequestHandling, Log.Level.Verbose, "Serializing request"))
			{
				if (highLevelError == null)
				{
					FssHttpProtocol.SerializeRoundtripOutput(requestBatch, idTracker, XmlWriter, WriteBinaryContentPlaceholder);
				}
				else
				{
					requestBatch.FailAllIncompleteRequests(highLevelError);
					if (highLevelError.ErrorValue == ErrorValue.IrmDocLibarysOnlySupportWebDav)
					{
						FssHttpProtocol.SerializeRoundtripRequestsWithError(requestBatch, highLevelError, idTracker, XmlWriter);
					}
					else if (requestBatchDeserializedSuccessfully)
					{
						FssHttpProtocol.SerializeRoundtripOutput(requestBatch, idTracker, XmlWriter, WriteBinaryContentPlaceholder);
					}
					else
					{
						FssHttpProtocol.SerializeRoundtripOutputWithError(highLevelError, XmlWriter);
					}
				}
				FinishXml();
			}
		}
		catch (Exception ex)
		{
			highLevelError = ((ex is ErrorException ex2) ? ex2.Error : new Error(ErrorValue.UnhandledException, ex.Message));
			Log.WriteTag(36488777u, ComponentId.HttpRequestHandling, Log.Level.Error, $"RequestBatch response serialization threw: {ex}. Stack: {ex.StackTrace}");
			FssHttpProtocol.SerializeRoundtripOutputWithError(highLevelError, XmlWriter);
		}
	}

	private void FinishXml()
	{
		if (XmlWriter.WriteState == WriteState.Closed)
		{
			throw new InvalidOperationException("The XML infoset part has already been finished.");
		}
		if (_includeSoapEnvelope)
		{
			XmlWriter.WriteEndElement();
			XmlWriter.WriteEndElement();
		}
		XmlWriter.Flush();
		XmlWriter.Close();
	}

	private void WriteBinaryMimePartStart()
	{
		BinaryMimePartWriter.Start(isFirst: false);
		_binaryProtocolWriter = new BinaryProtocolWriterNew(OutputStream);
		Predicate<Request> requestFilter = _requestBatch.GenerateTrackingGroupIdRequestFilter(BinaryContentCellRequestId, _requestIdTracker);
		Predicate<DataElement> dataElementFilter = _requestBatch.GenerateTrackingGroupIdDataElementFilter(BinaryContentCellRequestId);
		_binaryProtocolWriter.WriteRequestBatchOutputStart(_requestBatch, _requestIdTracker, requestFilter, dataElementFilter, registerForEvents: false);
	}

	private void WriteBinaryMimePartEnd()
	{
		if (XmlWriter.WriteState != WriteState.Closed)
		{
			throw new InvalidOperationException("The XML infoset part has not been finished yet.");
		}
		BinaryMimePartWriter.Finish();
	}

	private void WriteBinaryContentPlaceholder(uint cellRequestId)
	{
		if (_binaryContentId != null)
		{
			throw new NotSupportedException("XmlProtocolWriterNew only supports one binary content placeholder in the XML infoset.");
		}
		_binaryContentId = string.Format(CultureInfo.InvariantCulture, "http://tempuri.org/{0}/{1}", new object[2]
		{
			1,
			DateTime.Now.Ticks
		});
		_xmlWriter.WriteStartElement("xop", "Include", "http://www.w3.org/2004/08/xop/include");
		_xmlWriter.WriteAttributeString("href", "cid:" + _binaryContentId);
		_xmlWriter.WriteEndElement();
		BinaryContentCellRequestId = cellRequestId;
	}
}
