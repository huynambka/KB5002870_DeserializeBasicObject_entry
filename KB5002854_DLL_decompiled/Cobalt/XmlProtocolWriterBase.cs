using System;
using System.Globalization;
using System.IO;
using System.Net.Mime;
using System.Text;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public abstract class XmlProtocolWriterBase : ProtocolWriter
{
	public delegate void BeforeStartWrite(string boundary, string startUri);

	private static readonly Guid XmlStreamingProtocolWriterKillSwitchId = new Guid("51145C08-8D90-4AE5-9292-2BEB3CD1555E");

	private readonly AtomBuilder _atomBuilder;

	public string Boundary { get; private set; }

	public string StartUri { get; private set; }

	public abstract XmlWriter XmlWriter { get; }

	protected Stream OutputStream { get; private set; }

	public static XmlProtocolWriterBase CreateWriter(ProtocolReader.DataFormat dataFormat, RequestBatch requestBatch, Stream outputStream = null, bool includeSoapEnvelope = false, BeforeStartWrite beforeStartWrite = null, bool writeProtocolPreamble = false)
	{
		if (KillSwitch.IsActive(XmlStreamingProtocolWriterKillSwitchId, "10/12/2017", "SNAP_Cobalt_DisableXmlStreamingProtocolWriter"))
		{
			return new XmlProtocolWriter(dataFormat, outputStream, includeSoapEnvelope, beforeStartWrite, writeProtocolPreamble);
		}
		if (dataFormat == ProtocolReader.DataFormat.MultiPartMime && StreamingXmlProtocolWriter.HandlesRequestBatch(requestBatch))
		{
			return new StreamingXmlProtocolWriter(outputStream, includeSoapEnvelope, beforeStartWrite, writeProtocolPreamble);
		}
		return new XmlProtocolWriter(dataFormat, outputStream, includeSoapEnvelope, beforeStartWrite, writeProtocolPreamble);
	}

	protected XmlProtocolWriterBase(ProtocolReader.DataFormat dataFormat, BeforeStartWrite beforeStartWrite = null)
	{
		if (dataFormat == ProtocolReader.DataFormat.MultiPartMime)
		{
			Boundary = string.Format(CultureInfo.InvariantCulture, "uuid:{0}+id=1", new object[1] { ArrayGuid.NewGuid().ToString("D", CultureInfo.InvariantCulture) });
			StartUri = "http://tempuri.org/0";
			beforeStartWrite?.Invoke(Boundary, StartUri);
		}
	}

	protected XmlProtocolWriterBase(ProtocolReader.DataFormat dataFormat, Stream outputStream, BeforeStartWrite beforeStartWrite = null, bool writeProtocolPreamble = false)
		: this(dataFormat, beforeStartWrite)
	{
		if (outputStream == null)
		{
			_atomBuilder = new AtomBuilder();
			outputStream = _atomBuilder;
		}
		OutputStream = outputStream;
		if (writeProtocolPreamble)
		{
			WriteProtocolPreamble();
		}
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

	public override Atom FinishAndGetAtom()
	{
		if (_atomBuilder == null)
		{
			throw new InvalidOperationException("Cannot build an Atom from the serialized output because an alternate output Stream was provided.");
		}
		Finish();
		return _atomBuilder.FinishBuild();
	}
}
