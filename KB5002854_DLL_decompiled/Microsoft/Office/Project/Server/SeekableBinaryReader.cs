using System;
using System.IO;
using System.Text;

namespace Microsoft.Office.Project.Server;

internal class SeekableBinaryReader : IDisposable
{
	private long initialPositionOffset;

	private BinaryReader binaryReader;

	private long bytesRead;

	private Stream stream;

	private Encoding encoding;

	internal long Position
	{
		get
		{
			return initialPositionOffset + bytesRead;
		}
		set
		{
			Seek(value);
		}
	}

	internal bool StreamPositionEqualsLength => stream.Length == stream.Position;

	internal SeekableBinaryReader(Stream stream, Encoding encoding)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (encoding == null)
		{
			throw new ArgumentNullException("encoding");
		}
		if (!stream.CanSeek)
		{
			throw new ArgumentException("stream must support Seek");
		}
		bool leaveOpen = true;
		binaryReader = new BinaryReader(stream, encoding, leaveOpen);
		initialPositionOffset = stream.Position;
		bytesRead = 0L;
		this.stream = stream;
		this.encoding = encoding;
	}

	void IDisposable.Dispose()
	{
		binaryReader.Dispose();
	}

	internal byte[] ReadBytes(int count)
	{
		byte[] result = binaryReader.ReadBytes(count);
		bytesRead += count;
		return result;
	}

	internal byte ReadByte()
	{
		bytesRead++;
		return binaryReader.ReadByte();
	}

	internal bool ReadBoolean()
	{
		bytesRead++;
		return binaryReader.ReadBoolean();
	}

	internal short ReadInt16()
	{
		bytesRead += 2L;
		return binaryReader.ReadInt16();
	}

	internal int ReadInt32()
	{
		bytesRead += 4L;
		return binaryReader.ReadInt32();
	}

	internal long ReadInt64()
	{
		bytesRead += 8L;
		return binaryReader.ReadInt64();
	}

	internal double ReadDouble()
	{
		bytesRead += 8L;
		return binaryReader.ReadDouble();
	}

	internal char[] ReadChars(int count)
	{
		char[] array = binaryReader.ReadChars(count);
		int byteCount = encoding.GetEncoder().GetByteCount(array, 0, array.Length, flush: true);
		bytesRead += byteCount;
		return array;
	}

	internal string ReadString()
	{
		string text = binaryReader.ReadString();
		char[] array = text.ToCharArray();
		int byteCount = encoding.GetEncoder().GetByteCount(array, 0, array.Length, flush: true);
		int sevenBitLengthHeaderByteCount = GetSevenBitLengthHeaderByteCount(byteCount);
		bytesRead += byteCount + sevenBitLengthHeaderByteCount;
		return text;
	}

	internal decimal ReadDecimal()
	{
		bytesRead += 16L;
		return binaryReader.ReadDecimal();
	}

	private static int GetSevenBitLengthHeaderByteCount(int p)
	{
		int num = 1;
		while (p > 127)
		{
			p /= 128;
			num++;
		}
		return num;
	}

	private void Seek(long position)
	{
		bool leaveOpen = true;
		stream.Seek(position, SeekOrigin.Begin);
		binaryReader.Dispose();
		binaryReader = new BinaryReader(stream, encoding, leaveOpen);
		bytesRead = position - initialPositionOffset;
	}
}
