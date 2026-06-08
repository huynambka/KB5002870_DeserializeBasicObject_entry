using System;
using System.ComponentModel;
using System.IO;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class CompressedStream : XmlaStream
{
	private const ushort WriteBufferFlushThreshold = ushort.MaxValue;

	private XmlaStream baseXmlaStream;

	private IntPtr compressHandle = IntPtr.Zero;

	private IntPtr decompressHandle = IntPtr.Zero;

	private byte[] compressionHeader;

	private byte[] compressedBuffer;

	private byte[] decompressedBuffer;

	private ushort decompressedBufferOffset;

	private ushort decompressedBufferSize;

	private ushort writeCacheOffset = 8;

	private int compressionLevel;

	private XpressMethodsWrapper xpressWrapper;

	private XpressMethodsWrapper XpressWrapper
	{
		get
		{
			if (xpressWrapper == null)
			{
				xpressWrapper = XpressMethodsWrapper.XpressWrapper;
			}
			return xpressWrapper;
		}
	}

	internal XmlaStream BaseXmlaStream => baseXmlaStream;

	public override bool IsCompressionEnabled
	{
		get
		{
			return baseXmlaStream.IsCompressionEnabled;
		}
		set
		{
			baseXmlaStream.IsCompressionEnabled = value;
		}
	}

	public override string SessionID
	{
		get
		{
			return baseXmlaStream.SessionID;
		}
		set
		{
			baseXmlaStream.SessionID = value;
		}
	}

	public override bool IsSessionTokenNeeded
	{
		get
		{
			return baseXmlaStream.IsSessionTokenNeeded;
		}
		set
		{
			baseXmlaStream.IsSessionTokenNeeded = value;
		}
	}

	public override Guid ActivityID
	{
		get
		{
			return baseXmlaStream.ActivityID;
		}
		set
		{
			baseXmlaStream.ActivityID = value;
		}
	}

	public override Guid RequestID
	{
		get
		{
			return baseXmlaStream.RequestID;
		}
		set
		{
			baseXmlaStream.RequestID = value;
		}
	}

	public override bool CanTimeout => baseXmlaStream.CanTimeout;

	public override int ReadTimeout
	{
		get
		{
			return baseXmlaStream.ReadTimeout;
		}
		set
		{
			baseXmlaStream.ReadTimeout = value;
		}
	}

	private bool CompressedWriteEnabled
	{
		get
		{
			if (baseXmlaStream != null)
			{
				DataType requestDataType = baseXmlaStream.GetRequestDataType();
				if (requestDataType != DataType.CompressedXml)
				{
					return requestDataType == DataType.CompressedBinaryXml;
				}
				return true;
			}
			return false;
		}
	}

	internal CompressedStream(XmlaStream xmlaStream, int compressionLevel)
	{
		try
		{
			baseXmlaStream = xmlaStream;
			this.compressionLevel = compressionLevel;
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public virtual void SetBaseXmlaStream(XmlaStream xmlaStream)
	{
		try
		{
			if (baseXmlaStream != xmlaStream)
			{
				if (baseXmlaStream != null)
				{
					baseXmlaStream.Dispose();
				}
				baseXmlaStream = xmlaStream;
			}
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override DataType GetResponseDataType()
	{
		try
		{
			switch (baseXmlaStream.GetResponseDataType())
			{
			case DataType.BinaryXml:
			case DataType.CompressedBinaryXml:
				return DataType.BinaryXml;
			default:
				return DataType.TextXml;
			}
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override DataType GetRequestDataType()
	{
		try
		{
			switch (baseXmlaStream.GetRequestDataType())
			{
			case DataType.BinaryXml:
			case DataType.CompressedBinaryXml:
				return DataType.BinaryXml;
			default:
				return DataType.TextXml;
			}
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void WriteSoapActionHeader(string action)
	{
		if (baseXmlaStream != null)
		{
			baseXmlaStream.WriteSoapActionHeader(action);
		}
	}

	public override void Close()
	{
		baseXmlaStream.Close();
	}

	public override void Dispose()
	{
		Dispose(disposing: true);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		try
		{
			CloseCompressionHandlesAndBuffers();
			if (disposing)
			{
				baseXmlaStream.Dispose();
			}
			xpressWrapper = null;
			disposed = true;
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}
		catch (IOException)
		{
		}
		catch (Win32Exception)
		{
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	~CompressedStream()
	{
		Dispose(disposing: false);
	}

	public override void WriteEndOfMessage()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (CompressedWriteEnabled && writeCacheOffset > 8)
			{
				FlushCache();
			}
			baseXmlaStream.WriteEndOfMessage();
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Write(byte[] buffer, int offset, int size)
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
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (size + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer");
		}
		if (!CompressedWriteEnabled)
		{
			baseXmlaStream.Write(buffer, offset, size);
			return;
		}
		try
		{
			if (compressHandle == IntPtr.Zero)
			{
				InitCompress();
			}
			int num = size;
			int num2 = offset;
			while (num > 0)
			{
				if (writeCacheOffset >= ushort.MaxValue)
				{
					FlushCache();
				}
				ushort num3 = (ushort)Math.Min(65535 - writeCacheOffset, num);
				Buffer.BlockCopy(buffer, num2, decompressedBuffer, writeCacheOffset, num3);
				writeCacheOffset += num3;
				num2 += num3;
				num -= num3;
			}
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override int Read(byte[] buffer, int offset, int size)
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
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (size + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer");
		}
		if (size == 0)
		{
			return 0;
		}
		try
		{
			int result = 0;
			if (decompressedBufferSize > 0)
			{
				result = ReadFromCache(buffer, offset, size);
			}
			else
			{
				DataType responseDataType = baseXmlaStream.GetResponseDataType();
				switch (responseDataType)
				{
				case DataType.TextXml:
				case DataType.BinaryXml:
					result = baseXmlaStream.Read(buffer, offset, size);
					break;
				case DataType.CompressedXml:
				case DataType.CompressedBinaryXml:
					if (decompressHandle == IntPtr.Zero)
					{
						InitDecompress();
					}
					while (decompressedBufferSize <= 0 && ReadCompressedPacket())
					{
					}
					if (decompressedBufferSize > 0)
					{
						result = ReadFromCache(buffer, offset, size);
					}
					break;
				default:
					throw new NotImplementedException(XmlaSR.UnsupportedDataFormat(responseDataType.ToString()));
				case DataType.Undetermined:
					break;
				}
			}
			return result;
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	public override void Skip()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		baseXmlaStream.Skip();
		decompressedBufferOffset = 0;
		decompressedBufferSize = 0;
	}

	public override void Flush()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			if (CompressedWriteEnabled && writeCacheOffset > 8)
			{
				FlushCache();
			}
			baseXmlaStream.Flush();
		}
		catch (Win32Exception innerException)
		{
			throw new XmlaStreamException(innerException);
		}
	}

	private void InitDecompress()
	{
		if (decompressHandle != IntPtr.Zero)
		{
			XpressWrapper.DecompressClose(decompressHandle);
		}
		decompressHandle = XpressWrapper.DecompressInit();
		if (decompressHandle == IntPtr.Zero)
		{
			throw new XmlaStreamException(XmlaSR.Decompression_InitializationFailed);
		}
		if (decompressedBuffer == null)
		{
			InitCompressionBuffers();
		}
	}

	private void InitCompressionBuffers()
	{
		compressedBuffer = new byte[65535];
		decompressedBuffer = new byte[65535];
		compressionHeader = new byte[8];
	}

	private void Decompress(int compressedDataSize, int decompressedDataSize)
	{
		int num = XpressWrapper.Decompress(decompressHandle, compressedBuffer, compressedDataSize, decompressedBuffer, decompressedDataSize, decompressedDataSize);
		if (num != decompressedDataSize)
		{
			throw new XmlaStreamException(XmlaSR.Decompression_Failed(compressedDataSize, decompressedDataSize, num));
		}
	}

	private void CloseCompressionHandlesAndBuffers()
	{
		if (compressHandle != IntPtr.Zero)
		{
			XpressWrapper.CompressClose(compressHandle);
			compressHandle = IntPtr.Zero;
		}
		if (decompressHandle != IntPtr.Zero)
		{
			XpressWrapper.DecompressClose(decompressHandle);
			decompressHandle = IntPtr.Zero;
		}
		compressionHeader = null;
		compressedBuffer = null;
		decompressedBuffer = null;
		decompressedBufferOffset = 0;
		decompressedBufferSize = 0;
	}

	private bool ReadCompressedPacket()
	{
		int i = 0;
		int num = 0;
		for (; i < 8; i += num)
		{
			num = baseXmlaStream.Read(compressionHeader, i, 8 - i);
			if (num == 0)
			{
				if (i == 0)
				{
					return false;
				}
				throw new Exception(XmlaSR.UnknownServerResponseFormat);
			}
		}
		ushort num2 = (ushort)(compressionHeader[0] + (compressionHeader[1] << 8));
		ushort num3 = (ushort)(compressionHeader[4] + (compressionHeader[5] << 8));
		bool flag = 0 < num3 && num3 < num2;
		ushort num4 = (flag ? num3 : num2);
		byte[] buffer = (flag ? compressedBuffer : decompressedBuffer);
		int j = 0;
		int num5 = 0;
		for (; j < num4; j += num5)
		{
			num5 = baseXmlaStream.Read(buffer, j, num4 - j);
			if (num5 == 0)
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "Could not read all expected data");
			}
		}
		if (flag)
		{
			Decompress(num3, num2);
		}
		decompressedBufferOffset = 0;
		decompressedBufferSize = num2;
		return true;
	}

	private int ReadFromCache(byte[] buffer, int offset, int size)
	{
		int num = Math.Min(decompressedBufferSize, size);
		Buffer.BlockCopy(decompressedBuffer, decompressedBufferOffset, buffer, offset, num);
		decompressedBufferSize -= (ushort)num;
		decompressedBufferOffset += (ushort)num;
		return num;
	}

	private void InitCompress()
	{
		if (compressHandle == IntPtr.Zero)
		{
			compressHandle = XpressWrapper.CompressInit(65536, compressionLevel);
			if (compressHandle == IntPtr.Zero)
			{
				throw new XmlaStreamException(XmlaSR.Compression_InitializationFailed);
			}
			InitCompressionBuffers();
		}
	}

	private void FlushCache()
	{
		int num = writeCacheOffset - 8;
		int num2 = XpressWrapper.Compress(compressHandle, decompressedBuffer, 8, num, compressedBuffer, 8, num);
		byte[] array;
		int count;
		if (0 < num2 && num2 < num)
		{
			array = compressedBuffer;
			count = num2 + 8;
		}
		else
		{
			array = decompressedBuffer;
			count = writeCacheOffset;
		}
		array[0] = (byte)(num & 0xFF);
		array[1] = (byte)((num >> 8) & 0xFF);
		array[2] = 0;
		array[3] = 0;
		array[4] = (byte)(num2 & 0xFF);
		array[5] = (byte)((num2 >> 8) & 0xFF);
		array[6] = 0;
		array[7] = 0;
		baseXmlaStream.Write(array, 0, count);
		writeCacheOffset = 8;
	}
}
