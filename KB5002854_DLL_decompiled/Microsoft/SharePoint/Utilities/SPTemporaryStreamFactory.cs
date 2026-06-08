using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPTemporaryStreamFactory
{
	internal class SPSubstream : Stream
	{
		private SPTemporaryStreamFactory m_tsf;

		private Stream m_streamInner;

		private long m_start;

		private long m_length;

		private long m_positionSaved;

		public override bool CanRead => true;

		public override bool CanSeek => true;

		public override bool CanWrite => true;

		public override long Length => m_length;

		public override long Position
		{
			get
			{
				EnsureStreamSelected();
				return m_streamInner.Position - m_start;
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
				EnsureStreamSelected();
				m_streamInner.Position = value + m_start;
			}
		}

		internal SPSubstream(SPTemporaryStreamFactory tsf, Stream stream, long start, long length)
		{
			m_tsf = tsf;
			m_streamInner = stream;
			m_positionSaved = start;
			m_start = start;
			m_length = length;
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && m_streamInner != null)
			{
				m_tsf.UnregisterStream();
				m_tsf = null;
				m_streamInner = null;
			}
		}

		public override void Flush()
		{
			EnsureNotDisposed();
			m_streamInner.Flush();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				Position = offset;
				break;
			case SeekOrigin.Current:
				Position += offset;
				break;
			case SeekOrigin.End:
				Position = m_length + offset;
				break;
			default:
				throw SPUtility.GetStandardArgumentException("origin");
			}
			return Position;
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
			count = CountTruncated(count);
			return m_streamInner.Read(buffer, offset, count);
		}

		public override int ReadByte()
		{
			if (WouldTruncate(1))
			{
				return -1;
			}
			return m_streamInner.ReadByte();
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			if (WouldTruncate(count))
			{
				throw new NotSupportedException();
			}
			m_streamInner.Write(buffer, offset, count);
		}

		public override void WriteByte(byte byteToWrite)
		{
			if (WouldTruncate(1))
			{
				throw new NotSupportedException();
			}
			m_streamInner.WriteByte(byteToWrite);
		}

		internal void Deselect()
		{
			if (m_streamInner != null)
			{
				m_positionSaved = m_streamInner.Position;
			}
		}

		internal void Select()
		{
			EnsureNotDisposed();
			m_streamInner.Position = m_positionSaved;
		}

		private void EnsureStreamSelected()
		{
			EnsureNotDisposed();
			m_tsf.SetCurrentStream(this);
		}

		private void EnsureNotDisposed()
		{
			if (m_streamInner == null)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
		}

		private bool WouldTruncate(int count)
		{
			return count > m_length - Position;
		}

		private int CountTruncated(int count)
		{
			long num = m_length - Position;
			if (count > num)
			{
				return (int)num;
			}
			return count;
		}
	}

	private const int c_buffersize = 8192;

	private Stream m_temporaryFileStream;

	private SPSubstream m_currentStream;

	private int m_memoryStreamSizeRemaining;

	private int m_cStreams;

	private byte[] m_rgb;

	public SPTemporaryStreamFactory()
	{
		m_memoryStreamSizeRemaining = SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile;
		m_temporaryFileStream = null;
		m_cStreams = 0;
		m_currentStream = null;
		m_rgb = null;
	}

	public Stream CreateStream(SqlDataReader dr, int column)
	{
		if (dr == null)
		{
			throw new ArgumentNullException("dr");
		}
		Stream stream = null;
		long bytes = dr.GetBytes(column, 0L, null, 0, 0);
		if (bytes == 0)
		{
			stream = new MemoryStream(0);
		}
		else if (m_memoryStreamSizeRemaining <= bytes)
		{
			EnsureStream();
			SetCurrentStream(null);
			long position = m_temporaryFileStream.Position;
			long num = 0L;
			byte[] array = EnsureBuffer();
			int num2;
			for (; bytes > num; num += num2)
			{
				num2 = array.Length;
				if (bytes - num < num2)
				{
					num2 = (int)(bytes - num);
				}
				long bytes2 = dr.GetBytes(column, num, array, 0, num2);
				if (bytes2 != num2)
				{
					ULS.SendTraceTag(1731750753u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPTemporaryStreamFactory.CreateStream was unable to read from SqlDataReader. {0} bytes returned; {1} bytes expected.", bytes2, num2);
					throw new IOException();
				}
				m_temporaryFileStream.Write(array, 0, num2);
			}
			stream = new SPSubstream(this, m_temporaryFileStream, position, bytes);
			m_cStreams++;
		}
		else
		{
			m_memoryStreamSizeRemaining -= (int)bytes;
			SPCoordinatedStreamBufferOnMemory sPCoordinatedStreamBufferOnMemory = new SPCoordinatedStreamBufferOnMemory((int)bytes);
			sPCoordinatedStreamBufferOnMemory.FillAtOffsetFromDataReader(0L, dr, column);
			stream = sPCoordinatedStreamBufferOnMemory.GetStream();
		}
		return stream;
	}

	internal byte[] EnsureBuffer()
	{
		if (m_rgb == null)
		{
			m_rgb = new byte[64320];
		}
		return m_rgb;
	}

	internal void DiscardBuffer()
	{
		m_rgb = null;
	}

	internal void UnregisterStream()
	{
		m_cStreams--;
		if (m_cStreams == 0 && m_temporaryFileStream != null)
		{
			m_temporaryFileStream.Dispose();
			m_temporaryFileStream = null;
			m_currentStream = null;
		}
	}

	internal void SetCurrentStream(SPSubstream ss)
	{
		if (!IsCurrentStream(ss))
		{
			if (m_currentStream != null)
			{
				m_currentStream.Deselect();
			}
			m_currentStream = ss;
			if (m_currentStream != null)
			{
				m_currentStream.Select();
			}
			else
			{
				m_temporaryFileStream.Position = m_temporaryFileStream.Length;
			}
		}
	}

	internal bool IsCurrentStream(SPSubstream ss)
	{
		return ss == m_currentStream;
	}

	private void EnsureStream()
	{
		if (m_temporaryFileStream == null)
		{
			IntPtr preexistingHandle = IntPtr.Zero;
			using (SPRequest sPRequest = SPFarm.RequestNoAuth)
			{
				preexistingHandle = sPRequest.CreateTemporaryFile(3221225472u);
			}
			SafeFileHandle handle = new SafeFileHandle(preexistingHandle, ownsHandle: true);
			m_temporaryFileStream = new FileStream(handle, FileAccess.ReadWrite, 8192, isAsync: false);
		}
	}
}
