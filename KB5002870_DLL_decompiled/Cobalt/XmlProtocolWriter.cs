using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Cobalt.Base.IO;

namespace Cobalt;

public class XmlProtocolWriter : XmlProtocolWriterBase
{
	private readonly bool _includeSoapEnvelope;

	private readonly XmlWriter _xmlWriter;

	private readonly SimpleStreamProviderFactory _streamProviderFactory;

	public override XmlWriter XmlWriter => _xmlWriter;

	public SimpleStreamProviderFactory StreamProviderFactory => _streamProviderFactory;

	public XmlProtocolWriter(XmlWriter xmlWriter, SimpleStreamProviderFactory streamProviderFactory = null)
		: base(ProtocolReader.DataFormat.Unknown)
	{
		_xmlWriter = xmlWriter;
		_streamProviderFactory = streamProviderFactory;
	}

	public XmlProtocolWriter(ProtocolReader.DataFormat dataFormat, Stream outputStream = null, bool includeSoapEnvelope = false, BeforeStartWrite beforeStartWrite = null, bool writeProtocolPreamble = false)
		: base(dataFormat, outputStream, beforeStartWrite, writeProtocolPreamble)
	{
		switch (dataFormat)
		{
		case ProtocolReader.DataFormat.MultiPartMime:
			_xmlWriter = XmlDictionaryWriter.CreateMtomWriter(base.OutputStream, Encoding.UTF8, 67108864, "text/xml", base.Boundary, base.StartUri, writeMessageHeaders: false, ownsStream: true);
			break;
		case ProtocolReader.DataFormat.Xml:
		{
			XmlWriterSettings settings = new XmlWriterSettings
			{
				ConformanceLevel = ConformanceLevel.Fragment
			};
			XmlWriter xmlWriter = XmlWriter.Create(base.OutputStream, settings);
			_xmlWriter = (xmlWriter as XmlDictionaryWriter) ?? XmlDictionaryWriter.CreateDictionaryWriter(xmlWriter);
			break;
		}
		default:
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "DataFormat {0} is not a supported format for the XmlProtocolWriter", new object[1] { dataFormat.ToString() }));
		}
		if (includeSoapEnvelope)
		{
			_xmlWriter.WriteStartElement("s:Envelope");
			_xmlWriter.WriteAttributeString("xmlns:s", "http://schemas.xmlsoap.org/soap/envelope/");
			_xmlWriter.WriteStartElement("s:Body");
			_includeSoapEnvelope = true;
		}
	}

	public override void Start(ProtocolType protocolType)
	{
	}

	public override void Flush()
	{
		_xmlWriter.Flush();
	}

	public override void Finish()
	{
		if (_includeSoapEnvelope && _xmlWriter.WriteState != WriteState.Closed)
		{
			XmlWriter.WriteEndElement();
			XmlWriter.WriteEndElement();
		}
		_xmlWriter.Close();
	}

	public void WriteBinaryValue(Atom data)
	{
		StreamFromBytes stream = new StreamFromBytes(data);
		if (_xmlWriter is XmlDictionaryWriter xmlDictionaryWriter && _streamProviderFactory != null)
		{
			IStreamProvider value = _streamProviderFactory.CreateNewStreamProvider(stream);
			xmlDictionaryWriter.WriteValue(value);
			return;
		}
		BytesReader bytesReader = new BytesReader(data, ulong.MaxValue);
		while (bytesReader.Next())
		{
			_xmlWriter.WriteBase64(bytesReader.GetBytes(), 0, bytesReader.Count);
		}
	}
}
