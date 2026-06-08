using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB6 RID: 8118
	internal class SPABSHashChecker : IDisposable
	{
		// Token: 0x060140A3 RID: 82083 RVA: 0x007C37CF File Offset: 0x007C19CF
		internal SPABSHashChecker()
		{
			this.m_BufferForHash = new byte[8000];
			this.m_HashBytes = new byte[16];
			this.m_hashAlgorithm = MD5.Create();
		}

		// Token: 0x060140A4 RID: 82084 RVA: 0x007C3800 File Offset: 0x007C1A00
		internal string SQLBinaryHash(Stream stream)
		{
			string text = null;
			long num = 0L;
			Array.Clear(this.m_BufferForHash, 0, this.m_BufferForHash.Length);
			Array.Clear(this.m_HashBytes, 0, this.m_HashBytes.Length);
			stream.Seek(0L, SeekOrigin.Begin);
			using (SPChunkedStream spchunkedStream = new SPChunkedStream())
			{
				using (BinaryReader binaryReader = new BinaryReader(stream))
				{
					int num2;
					while ((num2 = binaryReader.Read(this.m_BufferForHash, 0, this.m_BufferForHash.Length)) > 0)
					{
						this.m_HashBytes = this.m_hashAlgorithm.ComputeHash(this.m_BufferForHash, 0, num2);
						spchunkedStream.Write(this.m_HashBytes, 0, this.m_HashBytes.Length);
						num += (long)num2;
					}
				}
				if (num > (long)this.m_BufferForHash.Length)
				{
					text = this.SQLBinaryHash(spchunkedStream);
				}
				else
				{
					spchunkedStream.Seek(0L, SeekOrigin.Begin);
					spchunkedStream.Read(this.m_HashBytes, 0, this.m_HashBytes.Length);
					if (this.m_HashBytes != null)
					{
						text = SPUtility.HexStringFromBytes(this.m_HashBytes);
					}
				}
			}
			return text;
		}

		// Token: 0x060140A5 RID: 82085 RVA: 0x007C3928 File Offset: 0x007C1B28
		public void Dispose()
		{
			if (this.m_hashAlgorithm != null)
			{
				this.m_hashAlgorithm.Dispose();
				this.m_BufferForHash = null;
				this.m_HashBytes = null;
				this.m_hashAlgorithm = null;
			}
		}

		// Token: 0x0400D1C5 RID: 53701
		private byte[] m_BufferForHash;

		// Token: 0x0400D1C6 RID: 53702
		private byte[] m_HashBytes;

		// Token: 0x0400D1C7 RID: 53703
		private MD5 m_hashAlgorithm;
	}
}
