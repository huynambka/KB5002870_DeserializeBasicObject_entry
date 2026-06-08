using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class TcpEncryptedStream : TcpSecureStream
{
	internal TcpEncryptedStream(TcpStream tcpStream, SecurityContext securityContext)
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
			switch (securityContext.SecurityContextMode)
			{
			case SecurityContextMode.block:
				WriteInBlockMode(buffer, offset, size);
				break;
			case SecurityContextMode.stream:
				WriteInStreamMode(buffer, offset, size);
				break;
			default:
				throw new XmlaStreamException(string.Concat("SecurityContextMode ", securityContext.SecurityContextMode, " not configured!"));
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

	private void WriteInStreamMode(byte[] buffer, int offset, int size)
	{
		if (TcpStream.TRACESWITCH.TraceVerbose)
		{
			StackTrace stackTrace = new StackTrace();
			stackTrace.GetFrame(1).GetMethod();
		}
		for (int num = Math.Min(streamSizes.cbMaxMessage, size); num > 0; num = Math.Min(streamSizes.cbMaxMessage, size))
		{
			securityBuffers[0].offset = streamHeaderForWrite.Offset;
			securityBuffers[0].size = streamHeaderForWrite.Count;
			securityBuffers[0].token = streamHeaderForWrite.Array;
			securityBuffers[0].type = 7;
			securityBuffers[1].offset = offset;
			securityBuffers[1].size = num;
			securityBuffers[1].token = buffer;
			securityBuffers[1].type = 1;
			securityBuffers[2].offset = streamTrailerForWrite.Offset;
			securityBuffers[2].size = streamTrailerForWrite.Count;
			securityBuffers[2].token = streamTrailerForWrite.Array;
			securityBuffers[2].type = 6;
			securityBuffers[3].offset = 0;
			securityBuffers[3].size = 0;
			securityBuffers[3].token = null;
			securityBuffers[3].type = 0;
			int num2 = SSPIWrapper.EncryptMessage(ref securityContext.Handle, securityBuffers, ++sequenceNumberForWrite);
			if (num2 != 0)
			{
				throw new XmlaStreamException(new Win32Exception(num2).Message);
			}
			Write();
			offset += num;
			size -= num;
		}
	}

	private void WriteInBlockMode(byte[] buffer, int offset, int size)
	{
		for (int num = Math.Min(maxEncryptionBufferSize, size); num > 0; num = Math.Min(maxEncryptionBufferSize, size))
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
			int num2 = SSPIWrapper.EncryptMessage(ref securityContext.Handle, securityBuffers, ++sequenceNumberForWrite);
			if (num2 != 0)
			{
				throw new XmlaStreamException(new Win32Exception(num2).Message);
			}
			Write();
			offset += num;
			size -= num;
		}
	}

	public override int Read(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (size == 0)
		{
			return 0;
		}
		try
		{
			return securityContext.SecurityContextMode switch
			{
				SecurityContextMode.block => ReadInBlockMode(buffer, offset, size), 
				SecurityContextMode.stream => ReadInStreamMode(buffer, offset, size), 
				_ => throw new XmlaStreamException(string.Concat("SecurityContextMode ", securityContext.SecurityContextMode, " not configured!")), 
			};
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

	private int ReadInStreamMode(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer can't be null!");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset can't be negative!");
		}
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size can't be negative!");
		}
		if (size + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer is smaller than offset + size!");
		}
		if (streamDecryptedDataForRead.Count > 0)
		{
			return ReturnAvailableDecryptedData(buffer, offset, size);
		}
		ReleaseEncryptedDataAccumulatorForReadFreeBuffers();
		int num = 0;
		for (int i = 0; i < streamEncryptedDataAccumulatorForRead.Count; i++)
		{
			num += streamEncryptedDataAccumulatorForRead[i].Count;
		}
		bool value;
		if (num < streamSizes.cbMaxMessage)
		{
			ArraySegment<byte> orCreateFreeEncryptedBuffer = GetOrCreateFreeEncryptedBuffer(streamSizes.cbMaxMessage);
			int num2 = base.Read(orCreateFreeEncryptedBuffer.Array, orCreateFreeEncryptedBuffer.Offset, orCreateFreeEncryptedBuffer.Count);
			if (num2 > 0)
			{
				orCreateFreeEncryptedBuffer = new ArraySegment<byte>(orCreateFreeEncryptedBuffer.Array, orCreateFreeEncryptedBuffer.Offset, num2);
				streamEncryptedDataAccumulatorForRead.Add(orCreateFreeEncryptedBuffer);
				num += num2;
			}
			else
			{
				streamEncryptedDataAccumulatorForReadFreeBuffers.Add(orCreateFreeEncryptedBuffer);
			}
			value = true;
			if (TcpStream.TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace = new StackTrace();
				stackTrace.GetFrame(1).GetMethod();
			}
		}
		else
		{
			value = false;
			if (TcpStream.TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace2 = new StackTrace();
				stackTrace2.GetFrame(1).GetMethod();
			}
		}
		while (num > 0)
		{
			CleanSecurityBuffers(securityBuffers);
			byte[] array = ((contiguosEncryptedByteArrayCache != null && contiguosEncryptedByteArrayCache.Length >= num) ? contiguosEncryptedByteArrayCache : (contiguosEncryptedByteArrayCache = new byte[num]));
			int j = 0;
			int num3 = 0;
			for (; j < streamEncryptedDataAccumulatorForRead.Count; j++)
			{
				ArraySegment<byte> arraySegment = streamEncryptedDataAccumulatorForRead[j];
				Array.Copy(arraySegment.Array, arraySegment.Offset, array, num3, arraySegment.Count);
				num3 += arraySegment.Count;
				streamEncryptedDataAccumulatorForReadFreeBuffers.Add(new ArraySegment<byte>(arraySegment.Array));
			}
			streamEncryptedDataAccumulatorForRead.Clear();
			securityBuffers[0].token = array;
			securityBuffers[0].offset = 0;
			securityBuffers[0].size = num;
			securityBuffers[0].type = 1;
			int num4 = SSPIWrapper.DecryptMessage(ref securityContext.Handle, securityBuffers, ++sequenceNumberForRead);
			switch (num4)
			{
			case -2146893032:
				if (TcpStream.TRACESWITCH.TraceVerbose)
				{
					StackTrace stackTrace3 = new StackTrace();
					stackTrace3.GetFrame(1).GetMethod();
				}
				streamEncryptedDataAccumulatorForRead.Add(new ArraySegment<byte>(array, 0, num));
				array = (contiguosEncryptedByteArrayCache = null);
				break;
			default:
				throw new XmlaStreamException(new StringBuilder().Append("readFromTcp=").Append(value).Append("; ")
					.Append("encryptedDataSz=")
					.Append(num)
					.ToString(), new Win32Exception(num4));
			case 0:
			{
				int num5 = ExtractDecryptedAndExtraData(securityBuffers, buffer, offset, size);
				if (num5 > 0)
				{
					return num5;
				}
				break;
			}
			}
			ArraySegment<byte> orCreateFreeEncryptedBuffer2 = GetOrCreateFreeEncryptedBuffer(streamSizes.cbMaxMessage);
			int num6 = base.Read(orCreateFreeEncryptedBuffer2.Array, orCreateFreeEncryptedBuffer2.Offset, orCreateFreeEncryptedBuffer2.Count);
			if (num6 > 0)
			{
				orCreateFreeEncryptedBuffer2 = new ArraySegment<byte>(orCreateFreeEncryptedBuffer2.Array, orCreateFreeEncryptedBuffer2.Offset, num6);
				streamEncryptedDataAccumulatorForRead.Add(orCreateFreeEncryptedBuffer2);
			}
			else
			{
				streamEncryptedDataAccumulatorForReadFreeBuffers.Add(orCreateFreeEncryptedBuffer2);
				if (num4 == -2146893032)
				{
					throw new XmlaStreamException("Not complete Encrypted stream received from underlying layer of type " + GetType().Name + "! DecryptMessage returned SEC_E_INCOMPLETE_MESSAGE while underlying stream reported all data was read.");
				}
			}
			num = 0;
			for (int k = 0; k < streamEncryptedDataAccumulatorForRead.Count; k++)
			{
				num += streamEncryptedDataAccumulatorForRead[k].Count;
			}
			if (TcpStream.TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace4 = new StackTrace();
				stackTrace4.GetFrame(1).GetMethod();
			}
		}
		return 0;
	}

	private static void CleanSecurityBuffers(SecurityBufferClass[] securityBuffers)
	{
		foreach (SecurityBufferClass securityBufferClass in securityBuffers)
		{
			securityBufferClass.type = 0;
			securityBufferClass.offset = (securityBufferClass.size = 0);
			securityBufferClass.token = null;
		}
	}

	private void ReleaseEncryptedDataAccumulatorForReadFreeBuffers()
	{
		if (streamEncryptedDataAccumulatorForReadFreeBuffers.Count > 8)
		{
			if (TcpStream.TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace = new StackTrace();
				stackTrace.GetFrame(1).GetMethod();
			}
			streamEncryptedDataAccumulatorForReadFreeBuffers.Sort((ArraySegment<byte> v1, ArraySegment<byte> v2) => v2.Count - v1.Count);
			for (int num = streamEncryptedDataAccumulatorForReadFreeBuffers.Count - 1; num >= 8; num--)
			{
				streamEncryptedDataAccumulatorForReadFreeBuffers.RemoveAt(num);
			}
		}
	}

	private ArraySegment<byte> GetOrCreateFreeEncryptedBuffer(int requiredSz)
	{
		if (streamEncryptedDataAccumulatorForReadFreeBuffers.Count > 0)
		{
			streamEncryptedDataAccumulatorForReadFreeBuffers.Sort((ArraySegment<byte> v1, ArraySegment<byte> v2) => v2.Count - v1.Count);
			for (int num = streamEncryptedDataAccumulatorForReadFreeBuffers.Count - 1; num >= 0; num--)
			{
				if (streamEncryptedDataAccumulatorForReadFreeBuffers[num].Count >= requiredSz)
				{
					ArraySegment<byte> result = streamEncryptedDataAccumulatorForReadFreeBuffers[num];
					streamEncryptedDataAccumulatorForReadFreeBuffers.RemoveAt(num);
					return result;
				}
			}
		}
		return new ArraySegment<byte>(new byte[Math.Max(requiredSz, streamSizes.cbMaxMessage)]);
	}

	private int ReturnAvailableDecryptedData(byte[] buffer, int offset, int size)
	{
		if (TcpStream.TRACESWITCH.TraceVerbose)
		{
			StackTrace stackTrace = new StackTrace();
			stackTrace.GetFrame(1).GetMethod();
			int num = 0;
			foreach (ArraySegment<byte> item in streamDecryptedDataForRead)
			{
				num += item.Count;
			}
		}
		int num2 = 0;
		int num3 = size;
		int num4 = offset;
		int num5 = 0;
		while (num3 > 0 && num5 < streamDecryptedDataForRead.Count)
		{
			ArraySegment<byte> arraySegment = streamDecryptedDataForRead[num5];
			int num6 = Math.Min(arraySegment.Count, num3);
			Array.Copy(arraySegment.Array, arraySegment.Offset, buffer, num4, num6);
			streamDecryptedDataForRead[num5] = new ArraySegment<byte>(arraySegment.Array, arraySegment.Offset + num6, arraySegment.Count - num6);
			num4 += num6;
			num3 -= num6;
			num2 += num6;
			num5++;
		}
		int num7 = 0;
		while (num7 < streamDecryptedDataForRead.Count)
		{
			if (streamDecryptedDataForRead[num7].Count > 0)
			{
				num7++;
			}
			else
			{
				streamDecryptedDataForRead.RemoveAt(num7);
			}
		}
		if (TcpStream.TRACESWITCH.TraceVerbose)
		{
			StackTrace stackTrace2 = new StackTrace();
			stackTrace2.GetFrame(1).GetMethod();
			int num8 = 0;
			foreach (ArraySegment<byte> item2 in streamDecryptedDataForRead)
			{
				num8 += item2.Count;
			}
		}
		return num2;
	}

	private int ExtractDecryptedAndExtraData(SecurityBufferClass[] securityBuffers, byte[] readBuffer, int readOffset, int readSize)
	{
		int result = 0;
		int num = 0;
		int num2 = 0;
		foreach (SecurityBufferClass securityBufferClass in securityBuffers)
		{
			if (securityBufferClass.type == 1)
			{
				num++;
				if (TcpStream.TRACESWITCH.TraceVerbose)
				{
					StackTrace stackTrace = new StackTrace();
					stackTrace.GetFrame(1).GetMethod();
				}
				if (securityBufferClass.token != null)
				{
					if (securityBufferClass.size <= readSize)
					{
						Array.Copy(securityBufferClass.token, securityBufferClass.offset, readBuffer, readOffset, securityBufferClass.size);
						result = securityBufferClass.size;
					}
					else
					{
						Array.Copy(securityBufferClass.token, securityBufferClass.offset, readBuffer, readOffset, readSize);
						result = readSize;
						streamDecryptedDataForRead.Add(new ArraySegment<byte>(securityBufferClass.token, securityBufferClass.offset + readSize, securityBufferClass.size - readSize));
					}
				}
				else
				{
					result = 0;
				}
			}
			else if (securityBufferClass.type == 5)
			{
				num2++;
				if (TcpStream.TRACESWITCH.TraceVerbose)
				{
					StackTrace stackTrace2 = new StackTrace();
					stackTrace2.GetFrame(1).GetMethod();
				}
				if (securityBufferClass.token != null)
				{
					streamEncryptedDataAccumulatorForRead.Add(new ArraySegment<byte>(securityBufferClass.token, securityBufferClass.offset, securityBufferClass.size));
				}
			}
		}
		return result;
	}

	private int ReadInBlockMode(byte[] buffer, int offset, int size)
	{
		while (dataSizeForRead <= 0)
		{
			if (!ReadHeader())
			{
				return 0;
			}
			for (int i = 0; i < dataSizeForRead; i += base.Read(dataBufferForRead, i, dataSizeForRead - i))
			{
			}
			for (int j = 0; j < tokenSizeForRead; j += base.Read(tokenBufferForRead, j, tokenSizeForRead - j))
			{
			}
			securityBuffers[0].offset = 0;
			securityBuffers[0].size = dataSizeForRead;
			securityBuffers[0].token = dataBufferForRead;
			securityBuffers[0].type = 1;
			securityBuffers[1].offset = 0;
			securityBuffers[1].size = tokenSizeForRead;
			securityBuffers[1].token = tokenBufferForRead;
			securityBuffers[1].type = 2;
			int num = SSPIWrapper.DecryptMessage(ref securityContext.Handle, securityBuffers, ++sequenceNumberForRead);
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
}
