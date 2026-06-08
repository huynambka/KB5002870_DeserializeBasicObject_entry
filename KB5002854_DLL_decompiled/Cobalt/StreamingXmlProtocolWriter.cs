using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Cobalt.Base.IO;

namespace Cobalt;

public class StreamingXmlProtocolWriter : XmlProtocolWriterBase
{
	public class MimePartWriter
	{
		private const string Newline = "\r\n";

		private readonly Stream _stream;

		private readonly string _boundary;

		private readonly string _contentId;

		private readonly string _contentTransferEncoding;

		private readonly string _contentType;

		private readonly bool _leaveOpen;

		private StreamWriter _streamWriter;

		private bool _isStartingBoundaryWritten;

		private bool _areMandatoryHeadersWritten;

		private bool _isBodyStarted;

		private bool _isFinished;

		public MimePartWriter(Stream stream, string boundary, string contentId, string contentTransferEncoding, string contentType, bool leaveOpen)
		{
			_stream = stream;
			_streamWriter = CreateStreamWriter(stream);
			_boundary = boundary;
			_contentId = contentId;
			_contentTransferEncoding = contentTransferEncoding;
			_contentType = contentType;
			_leaveOpen = leaveOpen;
		}

		public void Start(bool isFirst)
		{
			if (!isFirst)
			{
				WriteBoundary();
				_isStartingBoundaryWritten = true;
			}
			WriteMandatoryHeaders();
		}

		public void WriteToBody(Atom atom)
		{
			if (_isFinished)
			{
				throw new InvalidOperationException("Cannot write body after finishing the MIME part.");
			}
			if (!_areMandatoryHeadersWritten)
			{
				WriteMandatoryHeaders();
			}
			BytesReader bytesReader = new BytesReader(atom, ulong.MaxValue);
			while (bytesReader.Next())
			{
				_stream.Write(bytesReader.GetBytes(), 0, bytesReader.Count);
			}
		}

		public void Flush()
		{
			if (_streamWriter != null)
			{
				_streamWriter.Flush();
			}
			else
			{
				_stream.Flush();
			}
		}

		public void Finish()
		{
			if (!_isFinished)
			{
				_isFinished = true;
				WriteBoundary(isFinal: true);
				_streamWriter.Close();
				if (!_leaveOpen)
				{
					_stream.Close();
				}
			}
		}

		private void WriteHeader(string name, string value)
		{
			if (_isBodyStarted)
			{
				throw new InvalidOperationException("Cannot write headers after writing the body has already begun.");
			}
			if (_isFinished)
			{
				throw new InvalidOperationException("Cannot write headers after finishing the MIME part.");
			}
			if (!_isStartingBoundaryWritten)
			{
				WriteBoundary();
				_isStartingBoundaryWritten = true;
			}
			_streamWriter.Write("{0}: {1}{2}", name, value, "\r\n");
		}

		private void WriteMandatoryHeaders()
		{
			if (_isFinished)
			{
				throw new InvalidOperationException("Cannot write body after finishing the MIME part.");
			}
			WriteHeader("Content-ID", $"<{_contentId}>");
			WriteHeader("Content-Transfer-Encoding", _contentTransferEncoding);
			WriteHeader("Content-Type", _contentType);
			_areMandatoryHeadersWritten = true;
			if (_streamWriter != null)
			{
				_streamWriter.Write("\r\n");
				_streamWriter.Close();
				_streamWriter = null;
			}
			_isBodyStarted = true;
		}

		private void WriteBoundary(bool isFinal = false)
		{
			if (_streamWriter == null)
			{
				_streamWriter = CreateStreamWriter(_stream);
			}
			_streamWriter.Write("{0}--{1}", "\r\n", _boundary);
			if (isFinal)
			{
				_streamWriter.Write("--");
			}
			_streamWriter.Write("\r\n");
		}

		private static StreamWriter CreateStreamWriter(Stream stream)
		{
			return new StreamWriter(stream, Encoding.ASCII, 1024, leaveOpen: true);
		}
	}

	private readonly XmlWriter _xmlWriter;

	private readonly bool _includeSoapEnvelope;

	private readonly IList<Atom> _pendingBinaryContent = new List<Atom>(1);

	private string _binaryContentId;

	private MimePartWriter _binaryMimePartWriter;

	public override XmlWriter XmlWriter => _xmlWriter;

	public uint BinaryContentCellRequestId { get; private set; }

	private MimePartWriter BinaryMimePartWriter
	{
		get
		{
			if (_binaryMimePartWriter == null)
			{
				_binaryMimePartWriter = new MimePartWriter(base.OutputStream, base.Boundary, _binaryContentId, "binary", "application/octet-stream", leaveOpen: true);
			}
			return _binaryMimePartWriter;
		}
	}

	public static bool HandlesRequestBatch(RequestBatch requestBatch)
	{
		return requestBatch.RequestCount == 1;
	}

	public StreamingXmlProtocolWriter(Stream outputStream = null, bool includeSoapEnvelope = false, BeforeStartWrite beforeStartWrite = null, bool writeProtocolPreamble = false)
		: base(ProtocolReader.DataFormat.MultiPartMime, outputStream, beforeStartWrite, writeProtocolPreamble)
	{
		_xmlWriter = XmlDictionaryWriter.CreateTextWriter(base.OutputStream, Encoding.UTF8, ownsStream: false);
		MimePartWriter mimePartWriter = new MimePartWriter(base.OutputStream, base.Boundary, base.StartUri, "8bit", "application/xop+xml;charset=utf-8;type=\"text/xml\"", leaveOpen: true);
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

	public void WriteBinaryContentPlaceholder(uint cellRequestId)
	{
		if (_binaryContentId != null)
		{
			throw new NotSupportedException("XmlProtocolWriter only supports one binary content placeholder in the XML infoset.");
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

	public void AppendBinaryContent(Atom data)
	{
		if (_xmlWriter.WriteState != WriteState.Closed)
		{
			_pendingBinaryContent.Add(data);
			return;
		}
		if (_pendingBinaryContent.Count > 0)
		{
			foreach (Atom item in _pendingBinaryContent)
			{
				BinaryMimePartWriter.WriteToBody(item);
			}
			_pendingBinaryContent.Clear();
		}
		BinaryMimePartWriter.WriteToBody(data);
	}

	public override void Start(ProtocolType protocolType)
	{
	}

	public override void Flush()
	{
		if (XmlWriter.WriteState != WriteState.Closed)
		{
			XmlWriter.Flush();
			return;
		}
		if (_pendingBinaryContent.Count > 0)
		{
			foreach (Atom item in _pendingBinaryContent)
			{
				BinaryMimePartWriter.WriteToBody(item);
			}
			_pendingBinaryContent.Clear();
		}
		BinaryMimePartWriter.Flush();
	}

	public override void Finish()
	{
		if (XmlWriter.WriteState != WriteState.Closed)
		{
			FinishXml();
		}
		WriteBinaryMimePartEnd();
	}

	private void WriteBinaryMimePartEnd()
	{
		if (XmlWriter.WriteState != WriteState.Closed)
		{
			throw new InvalidOperationException("The XML infoset part has not been finished yet.");
		}
		BinaryMimePartWriter.Finish();
	}

	public void FinishXml()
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
		XmlWriter.Close();
		Flush();
	}
}
