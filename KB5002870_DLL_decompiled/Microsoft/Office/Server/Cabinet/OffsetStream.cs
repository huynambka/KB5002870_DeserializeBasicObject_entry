using System;
using System.IO;

namespace Microsoft.Office.Server.Cabinet;

internal class OffsetStream : Stream
{
	private Stream source;

	private long offset;

	public override bool CanRead => source.CanRead;

	public override bool CanWrite => source.CanWrite;

	public override bool CanSeek => source.CanSeek;

	public override long Length => checked(source.Length - offset);

	public override long Position
	{
		get
		{
			return checked(source.Position - offset);
		}
		set
		{
			source.Position = checked(value + offset);
		}
	}

	public OffsetStream(Stream source, long offset)
	{
		if (source == null)
		{
			throw new ArgumentNullException();
		}
		this.source = source;
		this.offset = offset;
		this.source.Seek(offset, SeekOrigin.Current);
	}

	public override int Read(byte[] buffer, int start, int count)
	{
		return source.Read(buffer, start, count);
	}

	public override void Write(byte[] buffer, int start, int count)
	{
		source.Write(buffer, start, count);
	}

	public override int ReadByte()
	{
		return source.ReadByte();
	}

	public override void WriteByte(byte value)
	{
		source.WriteByte(value);
	}

	public override void Flush()
	{
		source.Flush();
	}

	public override long Seek(long seekOffset, SeekOrigin seekOrigin)
	{
		return checked(source.Seek(seekOffset + ((seekOrigin == SeekOrigin.Begin) ? offset : 0), seekOrigin) - offset);
	}

	public override void SetLength(long value)
	{
		source.SetLength(checked(value + offset));
	}

	public override void Close()
	{
		source.Close();
	}
}
