using System;
using System.IO;
using System.Threading;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class SafeStream : Stream
{
	private readonly Stream nested;

	private int clientCount;

	private bool closed;

	public override bool CanRead
	{
		get
		{
			Hold();
			bool result = !closed && nested.CanRead;
			Release();
			return result;
		}
	}

	public override bool CanSeek
	{
		get
		{
			Hold();
			bool result = !closed && nested.CanSeek;
			Release();
			return result;
		}
	}

	public override bool CanWrite
	{
		get
		{
			Hold();
			bool result = !closed && nested.CanWrite;
			Release();
			return result;
		}
	}

	public override long Length
	{
		get
		{
			Hold();
			try
			{
				if (closed)
				{
					throw new InvalidOperationException("Can't get the length of a closed stream.");
				}
				return nested.Length;
			}
			finally
			{
				Release();
			}
		}
	}

	public override long Position
	{
		get
		{
			Hold();
			try
			{
				if (closed)
				{
					throw new InvalidOperationException("Can't get the position of a closed stream.");
				}
				return nested.Position;
			}
			finally
			{
				Release();
			}
		}
		set
		{
			Hold();
			try
			{
				if (closed)
				{
					throw new InvalidOperationException("Can't set the position of a closed stream.");
				}
				nested.Position = value;
			}
			finally
			{
				Release();
			}
		}
	}

	public SafeStream(Stream nested)
	{
		this.nested = nested;
		clientCount = 1;
	}

	private void Hold()
	{
		Interlocked.Increment(ref clientCount);
	}

	private void Release()
	{
		if (Interlocked.Decrement(ref clientCount) <= 0 && closed)
		{
			nested.Close();
		}
	}

	public override void Flush()
	{
		Hold();
		try
		{
			if (closed)
			{
				throw new InvalidOperationException("Can't flush a closed stream.");
			}
			nested.Flush();
		}
		finally
		{
			Release();
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		Hold();
		try
		{
			if (closed)
			{
				throw new InvalidOperationException("Can't seek a closed stream.");
			}
			return nested.Seek(offset, origin);
		}
		finally
		{
			Release();
		}
	}

	public override void SetLength(long value)
	{
		Hold();
		try
		{
			if (closed)
			{
				throw new InvalidOperationException("Can't set the length of a closed stream.");
			}
			nested.SetLength(value);
		}
		finally
		{
			Release();
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		Hold();
		try
		{
			if (closed)
			{
				throw new InvalidOperationException("Can't read from a closed stream.");
			}
			return nested.Read(buffer, offset, count);
		}
		finally
		{
			Release();
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		Hold();
		try
		{
			if (closed)
			{
				throw new InvalidOperationException("Can't write to a closed stream.");
			}
			nested.Write(buffer, offset, count);
		}
		finally
		{
			Release();
		}
	}

	public override void Close()
	{
		closed = true;
		Release();
	}
}
