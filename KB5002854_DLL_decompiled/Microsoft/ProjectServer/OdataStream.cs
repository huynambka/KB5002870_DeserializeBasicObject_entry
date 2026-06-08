using System;
using System.IO;
using System.Xml;

namespace Microsoft.ProjectServer;

internal class OdataStream : Stream
{
	private XmlReader xmlReader;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override long Position
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public OdataStream(XmlReader xmlReader)
	{
		this.xmlReader = xmlReader;
		this.xmlReader.ReadStartElement("Binary", string.Empty);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return xmlReader.ReadContentAsBase64(buffer, offset, count);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotImplementedException();
	}

	public override void Close()
	{
		if (xmlReader != null)
		{
			xmlReader.ReadEndElement();
			xmlReader.Close();
			xmlReader = null;
		}
		base.Close();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			IDisposable disposable = xmlReader;
			xmlReader = null;
			disposable?.Dispose();
		}
		base.Dispose(disposing);
	}

	public override void Flush()
	{
		throw new NotImplementedException();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotImplementedException();
	}

	public override void SetLength(long value)
	{
		throw new NotImplementedException();
	}
}
