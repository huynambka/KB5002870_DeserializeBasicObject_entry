using System;
using System.ComponentModel;
using System.IO;
using System.Net.Sockets;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class TcpSignedStream : TcpSecureStream
{
	internal TcpSignedStream(TcpStream tcpStream, SecurityContext securityContext)
		: base(tcpStream, securityContext)
	{
	}

	public override void Write(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			for (int num = Math.Min(65535, size); num > 0; num = Math.Min(65535, size))
			{
				SecurityBufferClass securityBufferClass = securityBuffers[0];
				securityBufferClass.offset = offset;
				securityBufferClass.size = num;
				securityBufferClass.token = buffer;
				securityBufferClass.type = 1;
				securityBufferClass = securityBuffers[1];
				securityBufferClass.offset = 0;
				securityBufferClass.size = maxTokenSize;
				securityBufferClass.token = tokenBufferForWrite;
				securityBufferClass.type = 2;
				int num2 = SSPIWrapper.MakeSignature(ref securityContext.Handle, 0, securityBuffers, ++sequenceNumberForWrite);
				if (num2 != 0)
				{
					throw new XmlaStreamException(new Win32Exception(num2).Message);
				}
				Write();
				offset += num;
				size -= num;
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
		catch (SocketException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
		catch (Win32Exception innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
	}

	public override int Read(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (size == 0)
			{
				return 0;
			}
			while (dataSizeForRead <= 0)
			{
				if (!Read())
				{
					return 0;
				}
				int num = SSPIWrapper.VerifySignature(ref securityContext.Handle, 0, securityBuffers, ++sequenceNumberForRead);
				if (num != 0)
				{
					throw new XmlaStreamException(new Win32Exception(num).Message);
				}
				SecurityBufferClass securityBufferClass = securityBuffers[0];
				if (securityBufferClass.offset + securityBufferClass.size > 65535)
				{
					throw new XmlaStreamException(XmlaSR.InternalError);
				}
				dataOffsetForRead = (ushort)securityBufferClass.offset;
				dataSizeForRead = (ushort)securityBufferClass.size;
			}
			ushort num2 = 0;
			int num3 = dataOffsetForRead;
			int num4 = dataOffsetForRead + dataSizeForRead;
			int num5 = offset;
			int num6 = offset + size;
			while (num3 < num4 && num5 < num6)
			{
				buffer[num5] = dataBufferForRead[num3];
				num3++;
				num5++;
				num2++;
			}
			dataSizeForRead -= num2;
			dataOffsetForRead += num2;
			return num2;
		}
		catch (XmlaStreamException)
		{
			throw;
		}
		catch (IOException innerException)
		{
			throw new XmlaStreamException(innerException);
		}
		catch (SocketException innerException2)
		{
			throw new XmlaStreamException(innerException2);
		}
		catch (Win32Exception innerException3)
		{
			throw new XmlaStreamException(innerException3);
		}
	}

	private bool Read()
	{
		if (!ReadHeader())
		{
			return false;
		}
		for (int i = 0; i < dataSizeForRead; i += base.Read(dataBufferForRead, i, dataSizeForRead - i))
		{
		}
		for (int j = 0; j < tokenSizeForRead; j += base.Read(tokenBufferForRead, j, tokenSizeForRead - j))
		{
		}
		SecurityBufferClass securityBufferClass = securityBuffers[0];
		securityBufferClass.offset = 0;
		securityBufferClass.size = dataSizeForRead;
		securityBufferClass.token = dataBufferForRead;
		securityBufferClass.type = 1;
		securityBufferClass = securityBuffers[1];
		securityBufferClass.offset = 0;
		securityBufferClass.size = tokenSizeForRead;
		securityBufferClass.token = tokenBufferForRead;
		securityBufferClass.type = 2;
		return true;
	}
}
