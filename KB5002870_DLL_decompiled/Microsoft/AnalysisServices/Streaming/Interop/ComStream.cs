using System;
using System.IO;

namespace Microsoft.AnalysisServices.Streaming.Interop;

internal abstract class ComStream : Stream, IStream
{
	private class ClrBase : ComStream
	{
		private const int BUFFERSIZE = 102400;

		private Stream stream;

		public override bool CanRead => stream.CanRead;

		public override bool CanSeek => stream.CanSeek;

		public override bool CanWrite => stream.CanWrite;

		public override long Length => stream.Length;

		public override long Position
		{
			get
			{
				return stream.Position;
			}
			set
			{
				stream.Position = value;
			}
		}

		public ClrBase(Stream stream)
		{
			this.stream = stream;
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				stream.Dispose();
			}
		}

		public override void Clone(out IStream ppstm)
		{
			throw new NotImplementedException();
		}

		public override void Commit(STGC grfCommitFlags)
		{
			throw new NotImplementedException();
		}

		public override void CopyTo(IStream pstm, long cb, out long pcbRead, out long pcbWritten)
		{
			if (pstm == null)
			{
				throw new ArgumentNullException("pstm");
			}
			if (cb < 0)
			{
				throw new ArgumentOutOfRangeException("cb", cb, "Value must not be negative.");
			}
			byte[] array = new byte[102400];
			long num = 0L;
			long num2 = 0L;
			while (cb > 0)
			{
				int count = (int)((cb > 102400) ? 102400 : cb);
				int num3 = stream.Read(array, 0, count);
				if (num3 == 0)
				{
					break;
				}
				num += num3;
				while (num3 > 0)
				{
					pstm.Write(array, num3, out var pcbWritten2);
					if (pcbWritten2 == 0)
					{
						cb = 0L;
						break;
					}
					num2 += pcbWritten2;
					num3 -= pcbWritten2;
				}
			}
			pcbRead = num;
			pcbWritten = num2;
		}

		public override void LockRegion(long libOffset, long cb, int dwLockType)
		{
			throw new NotImplementedException();
		}

		public override void Read(byte[] pv, int cb, out int pcbRead)
		{
			throw new NotImplementedException();
		}

		public override void Revert()
		{
			throw new NotImplementedException();
		}

		public override void Seek(long dlibMove, STREAM_SEEK dwOrigin, out long plibNewPosition)
		{
			throw new NotImplementedException();
		}

		public override void SetSize(long libNewSize)
		{
			throw new NotImplementedException();
		}

		public override void Stat(out STATSTG pstatstg, STATFLAG grfStatFlag)
		{
			throw new NotImplementedException();
		}

		public override void UnlockRegion(long libOffset, long cb, int dwLockType)
		{
			throw new NotImplementedException();
		}

		public override void Write(byte[] pv, int cb, out int pcbWritten)
		{
			throw new NotImplementedException();
		}

		public override void Flush()
		{
			stream.Flush();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return stream.Read(buffer, offset, count);
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return stream.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
			stream.SetLength(value);
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			stream.Write(buffer, offset, count);
		}
	}

	private class ComBase : ComStream
	{
		private IStream stream;

		public override bool CanRead => true;

		public override bool CanSeek => true;

		public override bool CanWrite => true;

		public override long Length
		{
			get
			{
				Stat(out var pstatstg, STATFLAG.NoName);
				return pstatstg.cbSize;
			}
		}

		public override long Position
		{
			get
			{
				Seek(0L, STREAM_SEEK.Current, out var plibNewPosition);
				return plibNewPosition;
			}
			set
			{
				Seek(value, STREAM_SEEK.Set, out var _);
			}
		}

		public ComBase(IStream stream)
		{
			this.stream = stream;
		}

		public override void Clone(out IStream ppstm)
		{
			stream.Clone(out ppstm);
		}

		public override void Commit(STGC grfCommitFlags)
		{
			stream.Commit((int)grfCommitFlags);
		}

		public override void CopyTo(IStream pstm, long cb, out long pcbRead, out long pcbWritten)
		{
			stream.CopyTo(pstm, cb, out pcbRead, out pcbWritten);
		}

		public override void LockRegion(long libOffset, long cb, int dwLockType)
		{
			stream.LockRegion(libOffset, cb, dwLockType);
		}

		public override void Read(byte[] pv, int cb, out int pcbRead)
		{
			stream.Read(pv, cb, out pcbRead);
		}

		public override void Revert()
		{
			stream.Revert();
		}

		public override void Seek(long dlibMove, STREAM_SEEK dwOrigin, out long plibNewPosition)
		{
			stream.Seek(dlibMove, (int)dwOrigin, out plibNewPosition);
		}

		public override void SetSize(long libNewSize)
		{
			stream.SetSize(libNewSize);
		}

		public override void Stat(out STATSTG pstatstg, STATFLAG grfStatFlag)
		{
			stream.Stat(out pstatstg, (int)grfStatFlag);
		}

		public override void UnlockRegion(long libOffset, long cb, int dwLockType)
		{
			stream.UnlockRegion(libOffset, cb, dwLockType);
		}

		public override void Write(byte[] pv, int cb, out int pcbWritten)
		{
			stream.Write(pv, cb, out pcbWritten);
		}

		public override void Flush()
		{
			Commit(STGC.Consolidate);
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (buffer.Length < offset + count)
			{
				throw new ArgumentException();
			}
			byte[] array = new byte[count];
			Read(array, count, out var pcbRead);
			array.CopyTo(buffer, offset);
			return pcbRead;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			Seek(offset, origin switch
			{
				SeekOrigin.Begin => STREAM_SEEK.Set, 
				SeekOrigin.Current => STREAM_SEEK.Current, 
				SeekOrigin.End => STREAM_SEEK.End, 
				_ => throw new ArgumentOutOfRangeException("origin"), 
			}, out var plibNewPosition);
			return plibNewPosition;
		}

		public override void SetLength(long value)
		{
			SetSize(value);
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", offset, "Value must not be negative.");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", count, "Value must not be negative.");
			}
			while (count > 0)
			{
				byte[] array;
				if (offset == 0)
				{
					array = buffer;
				}
				else
				{
					array = new byte[count];
					int num = offset;
					for (int i = 0; i < count; i++)
					{
						array[i] = buffer[num];
						num++;
					}
				}
				Write(array, count, out var pcbWritten);
				count -= pcbWritten;
				if (count > 0)
				{
					offset += pcbWritten;
				}
			}
		}
	}

	public static ComStream FromIStream(IStream stream)
	{
		return new ComBase(stream);
	}

	public static ComStream FromStream(Stream stream)
	{
		return new ClrBase(stream);
	}

	public abstract void Clone(out IStream ppstm);

	void IStream.Commit(int grfCommitFlags)
	{
		Commit((STGC)grfCommitFlags);
	}

	public abstract void Commit(STGC grfCommitFlags);

	public abstract void CopyTo(IStream pstm, long cb, out long pcbRead, out long pcbWritten);

	public abstract void LockRegion(long libOffset, long cb, int dwLockType);

	public abstract void Read(byte[] pv, int cb, out int pcbRead);

	public abstract void Revert();

	void IStream.Seek(long dlibMove, int dwOrigin, out long plibNewPosition)
	{
		Seek(dlibMove, (STREAM_SEEK)dwOrigin, out plibNewPosition);
	}

	public abstract void Seek(long dlibMove, STREAM_SEEK dwOrigin, out long plibNewPosition);

	public abstract void SetSize(long libNewSize);

	void IStream.Stat(out STATSTG pstatstg, int grfStatFlag)
	{
		Stat(out pstatstg, (STATFLAG)grfStatFlag);
	}

	public abstract void Stat(out STATSTG pstatstg, STATFLAG grfStatFlag);

	public abstract void UnlockRegion(long libOffset, long cb, int dwLockType);

	public abstract void Write(byte[] pv, int cb, out int pcbWritten);
}
