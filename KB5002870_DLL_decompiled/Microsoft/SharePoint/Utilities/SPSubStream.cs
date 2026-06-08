using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

internal class SPSubStream : Stream
{
	private Stream m_baseStream;

	private long m_start;

	private long m_length;

	private long m_position;

	private bool m_seekBaseEachTime;

	private bool m_ownsBaseStream;

	private bool m_neverSeeked = true;

	private static readonly Guid StreamAccessHintsKillSwitch = new Guid("{6A903B33-F0F0-46FE-B717-8D432AF330BD}");

	public override bool CanRead => m_baseStream != null;

	public override bool CanSeek => m_baseStream != null;

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			EnsureInitialized();
			return m_length;
		}
	}

	public override long Position
	{
		get
		{
			EnsureInitialized();
			return m_position;
		}
		set
		{
			if (value < 0)
			{
				throw new IOException();
			}
			if (value > m_length)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			Seek(value, SeekOrigin.Begin);
		}
	}

	public SPSubStream(Stream baseStream, long start, long length)
		: this(baseStream, start, length, seekBaseEachTime: true)
	{
	}

	public SPSubStream(Stream baseStream, long start, long length, bool seekBaseEachTime)
		: this(baseStream, start, length, seekBaseEachTime, transferOwnership: true)
	{
	}

	public SPSubStream(Stream baseStream, long start, long length, bool seekBaseEachTime, bool transferOwnership)
	{
		if (baseStream == null)
		{
			throw new ArgumentNullException("baseStream");
		}
		if (!baseStream.CanSeek || !baseStream.CanRead)
		{
			throw new NotSupportedException("base stream must support seeking and reading");
		}
		if (start < 0)
		{
			throw new ArgumentOutOfRangeException("start", start, "start position must not be negative");
		}
		if (start > baseStream.Length)
		{
			throw new ArgumentOutOfRangeException("start", start, "start position must be less than the total stream length (" + baseStream.Length + ")");
		}
		if (length < 0)
		{
			length = long.MaxValue;
		}
		m_length = Math.Min(length, baseStream.Length - start);
		m_baseStream = baseStream;
		m_start = start;
		m_seekBaseEachTime = seekBaseEachTime;
		m_ownsBaseStream = transferOwnership;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_baseStream != null && m_ownsBaseStream)
			{
				m_baseStream.Close();
			}
		}
		finally
		{
			m_baseStream = null;
			base.Dispose(disposing);
		}
	}

	public override void Flush()
	{
		m_baseStream.Flush();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		if (m_baseStream == null)
		{
			throw new ObjectDisposedException("SubStream");
		}
		switch (origin)
		{
		case SeekOrigin.Begin:
			m_position = offset;
			break;
		case SeekOrigin.Current:
			m_position += offset;
			break;
		case SeekOrigin.End:
			m_position = m_length + offset;
			break;
		default:
			throw new ArgumentException("Unknown SeekOrigin value.");
		}
		m_neverSeeked = true;
		return m_position;
	}

	public override void SetLength(long length)
	{
		if (length != m_length)
		{
			throw new ArgumentOutOfRangeException("length");
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		EnsureInitialized();
		long num = m_length - m_position;
		if (count < num)
		{
			num = count;
		}
		if (num == 0)
		{
			return 0;
		}
		IDisposable disposable = null;
		if (!SPKillSwitch.IsActivated(StreamAccessHintsKillSwitch, "2/7/2018", "StreamAccessHintsKillSwitch"))
		{
			disposable = new PushStreamAccessHints(new StreamAccessHints(StreamUpdateMode.Unknown, StreamReadMode.Sequential, uint.MaxValue, Range.CreateFromFirstAndSize(m_start, m_length)));
		}
		using (disposable)
		{
			int result = m_baseStream.Read(buffer, offset, (int)num);
			UpdatePosition();
			return result;
		}
	}

	public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		EnsureInitialized();
		long numRemaining = m_length - m_position;
		if (count < numRemaining)
		{
			numRemaining = count;
		}
		try
		{
			return await m_baseStream.ReadAsync(buffer, offset, (int)numRemaining, cancellationToken);
		}
		finally
		{
			UpdatePosition();
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	private void UpdatePosition()
	{
		m_position = m_baseStream.Position - m_start;
	}

	private void EnsureInitialized()
	{
		if (m_baseStream == null)
		{
			throw new ObjectDisposedException("SPSubStream");
		}
		if (m_seekBaseEachTime || m_neverSeeked)
		{
			m_baseStream.Seek(m_start + m_position, SeekOrigin.Begin);
			if (m_neverSeeked)
			{
				m_neverSeeked = false;
			}
		}
	}
}
