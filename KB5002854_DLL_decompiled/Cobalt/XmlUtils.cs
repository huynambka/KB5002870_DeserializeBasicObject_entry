using System;
using System.IO;
using System.Xml;
using Cobalt.Base.IO;

namespace Cobalt;

public static class XmlUtils
{
	public class ElementContentAsBase64Stream : Stream
	{
		private XmlReader _reader;

		public override bool CanRead => true;

		public override bool CanSeek => false;

		public override bool CanWrite => false;

		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public ElementContentAsBase64Stream(XmlReader reader)
		{
			_reader = reader;
		}

		public override void Flush()
		{
			throw new NotSupportedException();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			if (_reader == null)
			{
				return 0;
			}
			int num = _reader.ReadElementContentAsBase64(buffer, offset, count);
			if (num == 0)
			{
				_reader = null;
			}
			return num;
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}
	}

	public static XmlReader CreateXmlReader(Atom input, bool sanitize)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
		XmlReaderSettings settings = xmlReaderSettings;
		return XmlReader.Create(new StreamFromBytes(input), settings);
	}

	public static XmlWriter CreateXmlWriter(Stream stream)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
		return XmlWriter.Create(stream, xmlWriterSettings);
	}

	public static CobaltStream GetElementContentAsBase64Stream(XmlReader reader)
	{
		return CobaltStream.Get(new ElementContentAsBase64Stream(reader));
	}

	public static Atom CopyXmlContentToAtom(XmlReader reader)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		byte[] array = new byte[4096];
		int count;
		while ((count = reader.ReadElementContentAsBase64(array, 0, array.Length)) != 0)
		{
			cobaltBinaryWriter.Write(array, 0, count);
		}
		return atomBuilder.FinishBuild();
	}

	public static void WriteBytes(XmlWriter xmlWriter, Bytes bytes)
	{
		if (bytes != null)
		{
			byte[] array = new byte[4096];
			StreamFromBytes streamFromBytes = new StreamFromBytes(bytes);
			int num;
			do
			{
				num = streamFromBytes.Read(array, 0, array.Length);
				xmlWriter.WriteBase64(array, 0, num);
			}
			while (num > 0);
		}
	}
}
