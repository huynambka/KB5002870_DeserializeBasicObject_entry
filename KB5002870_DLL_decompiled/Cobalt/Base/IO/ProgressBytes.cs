using System;
using Cobalt.ProgressReporting;

namespace Cobalt.Base.IO;

public class ProgressBytes : Bytes
{
	private readonly Bytes _bytes;

	private Progress _progress;

	public override bool CanRead => _bytes.CanRead;

	public override bool CanWrite => _bytes.CanWrite;

	public override long Length => _bytes.Length;

	public ProgressBytes(Bytes bytes, Progress progress)
	{
		_bytes = bytes;
		_progress = progress ?? Progress.Nil;
	}

	public void FinishProgress()
	{
		_progress.WorkDone = default(MaxWorkValue);
		_progress = null;
	}

	public override void Flush()
	{
		_bytes.Flush();
	}

	public override void SetLength(long value)
	{
		_bytes.SetLength(value);
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		SetProgressForPosition(rangeToRead.Max);
		return _bytes.Read(rangeToRead, buffer, offset);
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		_bytes.Write(rangeToWrite, buffer, offset);
	}

	private void SetProgressForPosition(ulong pos)
	{
		if (_progress != null)
		{
			_progress.WorkDone = checked(new CustomWorkValue((ulong)Length, Math.Min((ulong)Length, pos)));
		}
	}
}
