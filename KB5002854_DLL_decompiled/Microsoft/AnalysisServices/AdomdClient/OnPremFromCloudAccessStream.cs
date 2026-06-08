using System;
using System.IO;
using System.Net;
using System.Security;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class OnPremFromCloudAccessStream : TransportCapabilitiesAwareXmlaStream
{
	private IMDExternalConnStream RequestStream;

	private IMDExternalConnStream ResponseStream;

	private IMDExternalConnection ExternalCnnection;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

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

	public override bool CanTimeout => false;

	public OnPremFromCloudAccessStream(DataType desiredRequestType, DataType desiredResponseType, IMDExternalConnection externalCnnection)
		: base(desiredRequestType, desiredResponseType)
	{
		if (externalCnnection == null)
		{
			throw new ArgumentNullException("ExternalCnnection");
		}
		ExternalCnnection = externalCnnection;
	}

	public override void Flush()
	{
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public unsafe override int Read(byte[] buffer, int offset, int count)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer");
		}
		try
		{
			if (ResponseStream == null)
			{
				ExternalCnnection.CreateResponseStream(out var out_ppReadStream);
				ResponseStream = (IMDExternalConnStream)out_ppReadStream;
			}
			int num = 0;
			byte[] array = new byte[count];
			IntPtr pcbRead = new IntPtr(&num);
			ResponseStream.Read(array, count, pcbRead);
			Array.Copy(array, 0, buffer, offset, num);
			return num;
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (WebException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
		catch (ProtocolViolationException innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
	}

	public unsafe override void Write(byte[] buffer, int offset, int count)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer");
		}
		try
		{
			if (RequestStream == null)
			{
				if (ResponseStream != null)
				{
					ResponseStream.Close();
					ResponseStream = null;
				}
				ExternalCnnection.CreateRequestStream(1, out var out_ppWriteStream);
				RequestStream = (IMDExternalConnStream)out_ppWriteStream;
			}
			int num = 0;
			int num2 = 0;
			IntPtr pcbWritten = new IntPtr(&num2);
			while (num < count)
			{
				byte[] array = new byte[count - num];
				Array.Copy(buffer, offset + num, array, 0, count - num);
				RequestStream.Write(array, count - num, pcbWritten);
				if (num2 > 0)
				{
					num += num2;
				}
			}
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (WebException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
		catch (SecurityException innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
		catch (ProtocolViolationException innerException4)
		{
			throw new XmlaStreamException(innerException4);
		}
	}

	public override void WriteEndOfMessage()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (RequestStream != null)
			{
				RequestStream.Close();
				RequestStream = null;
			}
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Skip()
	{
	}

	public override void Close()
	{
	}

	public override DataType GetResponseDataType()
	{
		return DataType.TextXml;
	}

	public override void Dispose()
	{
		try
		{
			if (RequestStream != null)
			{
				RequestStream.Close();
				RequestStream = null;
			}
		}
		catch
		{
		}
		try
		{
			if (ResponseStream != null)
			{
				ResponseStream.Close();
				ResponseStream = null;
			}
		}
		catch
		{
		}
		try
		{
			if (ExternalCnnection != null)
			{
				ExternalCnnection.Close();
				ExternalCnnection = null;
			}
		}
		catch
		{
		}
		try
		{
			base.Dispose(disposing: true);
		}
		catch
		{
		}
	}

	protected override void DetermineNegotiatedOptions()
	{
		if (!base.NegotiatedOptions)
		{
			TransportCapabilities transportCapabilities = new TransportCapabilities();
			transportCapabilities.ContentTypeNegotiated = true;
			SetTransportCapabilities(transportCapabilities);
		}
	}
}
