using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Microsoft.SharePoint.ApplicationPages;

public class SimulatedStream : Stream
{
	public const int TextStreamStart = 97;

	public const int TextStreamEnd = 122;

	private const string EndString = "END";

	private byte[] junkBytes = new byte[65536];

	private Stopwatch TotalJunkArrayFillWatch = new Stopwatch();

	private long length;

	private long position;

	private int sleepMs;

	private static Random rand = new Random();

	public long TotalJunkArrayFillTimeMs => TotalJunkArrayFillWatch.ElapsedMilliseconds;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => false;

	public override long Length => length;

	public override long Position
	{
		get
		{
			return position;
		}
		set
		{
			VerifyPosition(value);
			position = value;
		}
	}

	public SimulatedStream(long length, int sleepMsBetweenReads)
	{
		this.length = length;
		sleepMs = sleepMsBetweenReads;
		rand.NextBytes(junkBytes);
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset + count > buffer.Length)
		{
			throw new ArgumentException("Offset + Count is greater than buffer length");
		}
		int num = (int)Math.Min(count, length - position);
		TotalJunkArrayFillWatch.Start();
		Fill(buffer, offset, num);
		TotalJunkArrayFillWatch.Stop();
		if (position == 0 && buffer.Length > 5 && length > 5)
		{
			buffer[0] = 83;
			buffer[1] = 84;
			buffer[2] = 65;
			buffer[3] = 82;
			buffer[4] = 84;
		}
		position += num;
		int num2 = offset + num;
		int num3 = "END".Length;
		if (position >= length - num3)
		{
			int num4 = (int)(length - position);
			int num5 = num3 - num4;
			for (int i = 1; i <= num5 && i <= num; i++)
			{
				buffer[num2 - i] = (byte)"END"[num5 - i];
			}
		}
		Thread.Sleep(sleepMs);
		return num;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
			VerifyPosition(offset);
			position = offset;
			break;
		case SeekOrigin.Current:
		{
			long value2 = position + offset;
			VerifyPosition(value2);
			position = value2;
			break;
		}
		case SeekOrigin.End:
		{
			long value = length + offset;
			VerifyPosition(value);
			position = value;
			break;
		}
		}
		return position;
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException("Cannot Update Length of Stream");
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException("This stream is readonly");
	}

	public void Reset()
	{
		position = 0L;
	}

	private void Fill(byte[] buffer, int offset, int count)
	{
		while (count > 0)
		{
			int num = Math.Min(count, junkBytes.Length);
			Array.Copy(junkBytes, 0, buffer, offset, num);
			offset += num;
			count -= num;
		}
	}

	private void VerifyPosition(long value)
	{
		if (value < 0 || value > length)
		{
			throw new ArgumentOutOfRangeException("value");
		}
	}
}
