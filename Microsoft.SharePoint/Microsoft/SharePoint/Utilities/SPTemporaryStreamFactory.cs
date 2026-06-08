using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001694 RID: 5780
	internal sealed class SPTemporaryStreamFactory
	{
		// Token: 0x0600EAE0 RID: 60128 RVA: 0x005BE412 File Offset: 0x005BC612
		public SPTemporaryStreamFactory()
		{
			this.m_memoryStreamSizeRemaining = SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile;
			this.m_temporaryFileStream = null;
			this.m_cStreams = 0;
			this.m_currentStream = null;
			this.m_rgb = null;
		}

		// Token: 0x0600EAE1 RID: 60129 RVA: 0x005BE444 File Offset: 0x005BC644
		public Stream CreateStream(SqlDataReader dr, int column)
		{
			if (dr == null)
			{
				throw new ArgumentNullException("dr");
			}
			long bytes = dr.GetBytes(column, 0L, null, 0, 0);
			Stream stream;
			if (bytes == 0L)
			{
				stream = new MemoryStream(0);
			}
			else if ((long)this.m_memoryStreamSizeRemaining <= bytes)
			{
				this.EnsureStream();
				this.SetCurrentStream(null);
				long position = this.m_temporaryFileStream.Position;
				long num = 0L;
				byte[] array = this.EnsureBuffer();
				while (bytes > num)
				{
					int num2 = array.Length;
					if (bytes - num < (long)num2)
					{
						num2 = (int)(bytes - num);
					}
					long bytes2 = dr.GetBytes(column, num, array, 0, num2);
					if (bytes2 != (long)num2)
					{
						ULS.SendTraceTag(1731750753U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPTemporaryStreamFactory.CreateStream was unable to read from SqlDataReader. {0} bytes returned; {1} bytes expected.", new object[] { bytes2, num2 });
						throw new IOException();
					}
					this.m_temporaryFileStream.Write(array, 0, num2);
					num += (long)num2;
				}
				stream = new SPTemporaryStreamFactory.SPSubstream(this, this.m_temporaryFileStream, position, bytes);
				this.m_cStreams++;
			}
			else
			{
				this.m_memoryStreamSizeRemaining -= (int)bytes;
				SPCoordinatedStreamBufferOnMemory spcoordinatedStreamBufferOnMemory = new SPCoordinatedStreamBufferOnMemory((int)bytes);
				spcoordinatedStreamBufferOnMemory.FillAtOffsetFromDataReader(0L, dr, column);
				stream = spcoordinatedStreamBufferOnMemory.GetStream();
			}
			return stream;
		}

		// Token: 0x0600EAE2 RID: 60130 RVA: 0x005BE57E File Offset: 0x005BC77E
		internal byte[] EnsureBuffer()
		{
			if (this.m_rgb == null)
			{
				this.m_rgb = new byte[64320];
			}
			return this.m_rgb;
		}

		// Token: 0x0600EAE3 RID: 60131 RVA: 0x005BE59E File Offset: 0x005BC79E
		internal void DiscardBuffer()
		{
			this.m_rgb = null;
		}

		// Token: 0x0600EAE4 RID: 60132 RVA: 0x005BE5A7 File Offset: 0x005BC7A7
		internal void UnregisterStream()
		{
			this.m_cStreams--;
			if (this.m_cStreams == 0 && this.m_temporaryFileStream != null)
			{
				this.m_temporaryFileStream.Dispose();
				this.m_temporaryFileStream = null;
				this.m_currentStream = null;
			}
		}

		// Token: 0x0600EAE5 RID: 60133 RVA: 0x005BE5E0 File Offset: 0x005BC7E0
		internal void SetCurrentStream(SPTemporaryStreamFactory.SPSubstream ss)
		{
			if (!this.IsCurrentStream(ss))
			{
				if (this.m_currentStream != null)
				{
					this.m_currentStream.Deselect();
				}
				this.m_currentStream = ss;
				if (this.m_currentStream != null)
				{
					this.m_currentStream.Select();
					return;
				}
				this.m_temporaryFileStream.Position = this.m_temporaryFileStream.Length;
			}
		}

		// Token: 0x0600EAE6 RID: 60134 RVA: 0x005BE63A File Offset: 0x005BC83A
		internal bool IsCurrentStream(SPTemporaryStreamFactory.SPSubstream ss)
		{
			return ss == this.m_currentStream;
		}

		// Token: 0x0600EAE7 RID: 60135 RVA: 0x005BE648 File Offset: 0x005BC848
		private void EnsureStream()
		{
			if (this.m_temporaryFileStream == null)
			{
				IntPtr intPtr = IntPtr.Zero;
				using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
				{
					intPtr = requestNoAuth.CreateTemporaryFile(3221225472U);
				}
				SafeFileHandle safeFileHandle = new SafeFileHandle(intPtr, true);
				this.m_temporaryFileStream = new FileStream(safeFileHandle, FileAccess.ReadWrite, 8192, false);
			}
		}

		// Token: 0x040093B2 RID: 37810
		private const int c_buffersize = 8192;

		// Token: 0x040093B3 RID: 37811
		private Stream m_temporaryFileStream;

		// Token: 0x040093B4 RID: 37812
		private SPTemporaryStreamFactory.SPSubstream m_currentStream;

		// Token: 0x040093B5 RID: 37813
		private int m_memoryStreamSizeRemaining;

		// Token: 0x040093B6 RID: 37814
		private int m_cStreams;

		// Token: 0x040093B7 RID: 37815
		private byte[] m_rgb;

		// Token: 0x02001695 RID: 5781
		internal class SPSubstream : Stream
		{
			// Token: 0x0600EAE8 RID: 60136 RVA: 0x005BE6AC File Offset: 0x005BC8AC
			internal SPSubstream(SPTemporaryStreamFactory tsf, Stream stream, long start, long length)
			{
				this.m_tsf = tsf;
				this.m_streamInner = stream;
				this.m_positionSaved = start;
				this.m_start = start;
				this.m_length = length;
			}

			// Token: 0x170047DC RID: 18396
			// (get) Token: 0x0600EAE9 RID: 60137 RVA: 0x005BE6D8 File Offset: 0x005BC8D8
			public override bool CanRead
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170047DD RID: 18397
			// (get) Token: 0x0600EAEA RID: 60138 RVA: 0x005BE6DB File Offset: 0x005BC8DB
			public override bool CanSeek
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170047DE RID: 18398
			// (get) Token: 0x0600EAEB RID: 60139 RVA: 0x005BE6DE File Offset: 0x005BC8DE
			public override bool CanWrite
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170047DF RID: 18399
			// (get) Token: 0x0600EAEC RID: 60140 RVA: 0x005BE6E1 File Offset: 0x005BC8E1
			public override long Length
			{
				get
				{
					return this.m_length;
				}
			}

			// Token: 0x170047E0 RID: 18400
			// (get) Token: 0x0600EAED RID: 60141 RVA: 0x005BE6E9 File Offset: 0x005BC8E9
			// (set) Token: 0x0600EAEE RID: 60142 RVA: 0x005BE703 File Offset: 0x005BC903
			public override long Position
			{
				get
				{
					this.EnsureStreamSelected();
					return this.m_streamInner.Position - this.m_start;
				}
				set
				{
					if (value < 0L)
					{
						throw new IOException();
					}
					if (value > this.m_length)
					{
						throw new ArgumentOutOfRangeException("value");
					}
					this.EnsureStreamSelected();
					this.m_streamInner.Position = value + this.m_start;
				}
			}

			// Token: 0x0600EAEF RID: 60143 RVA: 0x005BE73D File Offset: 0x005BC93D
			protected override void Dispose(bool disposing)
			{
				if (disposing && this.m_streamInner != null)
				{
					this.m_tsf.UnregisterStream();
					this.m_tsf = null;
					this.m_streamInner = null;
				}
			}

			// Token: 0x0600EAF0 RID: 60144 RVA: 0x005BE763 File Offset: 0x005BC963
			public override void Flush()
			{
				this.EnsureNotDisposed();
				this.m_streamInner.Flush();
			}

			// Token: 0x0600EAF1 RID: 60145 RVA: 0x005BE778 File Offset: 0x005BC978
			public override long Seek(long offset, SeekOrigin origin)
			{
				switch (origin)
				{
				case SeekOrigin.Begin:
					this.Position = offset;
					break;
				case SeekOrigin.Current:
					this.Position += offset;
					break;
				case SeekOrigin.End:
					this.Position = this.m_length + offset;
					break;
				default:
					throw SPUtility.GetStandardArgumentException("origin");
				}
				return this.Position;
			}

			// Token: 0x0600EAF2 RID: 60146 RVA: 0x005BE7D5 File Offset: 0x005BC9D5
			public override void SetLength(long length)
			{
				if (length != this.m_length)
				{
					throw new ArgumentOutOfRangeException("length");
				}
			}

			// Token: 0x0600EAF3 RID: 60147 RVA: 0x005BE7EB File Offset: 0x005BC9EB
			public override int Read(byte[] buffer, int offset, int count)
			{
				count = this.CountTruncated(count);
				return this.m_streamInner.Read(buffer, offset, count);
			}

			// Token: 0x0600EAF4 RID: 60148 RVA: 0x005BE804 File Offset: 0x005BCA04
			public override int ReadByte()
			{
				if (this.WouldTruncate(1))
				{
					return -1;
				}
				return this.m_streamInner.ReadByte();
			}

			// Token: 0x0600EAF5 RID: 60149 RVA: 0x005BE81C File Offset: 0x005BCA1C
			public override void Write(byte[] buffer, int offset, int count)
			{
				if (this.WouldTruncate(count))
				{
					throw new NotSupportedException();
				}
				this.m_streamInner.Write(buffer, offset, count);
			}

			// Token: 0x0600EAF6 RID: 60150 RVA: 0x005BE83B File Offset: 0x005BCA3B
			public override void WriteByte(byte byteToWrite)
			{
				if (this.WouldTruncate(1))
				{
					throw new NotSupportedException();
				}
				this.m_streamInner.WriteByte(byteToWrite);
			}

			// Token: 0x0600EAF7 RID: 60151 RVA: 0x005BE858 File Offset: 0x005BCA58
			internal void Deselect()
			{
				if (this.m_streamInner != null)
				{
					this.m_positionSaved = this.m_streamInner.Position;
				}
			}

			// Token: 0x0600EAF8 RID: 60152 RVA: 0x005BE873 File Offset: 0x005BCA73
			internal void Select()
			{
				this.EnsureNotDisposed();
				this.m_streamInner.Position = this.m_positionSaved;
			}

			// Token: 0x0600EAF9 RID: 60153 RVA: 0x005BE88C File Offset: 0x005BCA8C
			private void EnsureStreamSelected()
			{
				this.EnsureNotDisposed();
				this.m_tsf.SetCurrentStream(this);
			}

			// Token: 0x0600EAFA RID: 60154 RVA: 0x005BE8A0 File Offset: 0x005BCAA0
			private void EnsureNotDisposed()
			{
				if (this.m_streamInner == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
			}

			// Token: 0x0600EAFB RID: 60155 RVA: 0x005BE8BB File Offset: 0x005BCABB
			private bool WouldTruncate(int count)
			{
				return (long)count > this.m_length - this.Position;
			}

			// Token: 0x0600EAFC RID: 60156 RVA: 0x005BE8D0 File Offset: 0x005BCAD0
			private int CountTruncated(int count)
			{
				long num = this.m_length - this.Position;
				if ((long)count > num)
				{
					return (int)num;
				}
				return count;
			}

			// Token: 0x040093B8 RID: 37816
			private SPTemporaryStreamFactory m_tsf;

			// Token: 0x040093B9 RID: 37817
			private Stream m_streamInner;

			// Token: 0x040093BA RID: 37818
			private long m_start;

			// Token: 0x040093BB RID: 37819
			private long m_length;

			// Token: 0x040093BC RID: 37820
			private long m_positionSaved;
		}
	}
}
