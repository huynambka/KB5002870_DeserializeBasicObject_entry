using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026FC RID: 9980
	internal class SPChunkedCharArray : SPChunkedArray<char>
	{
		// Token: 0x0601807E RID: 98430 RVA: 0x009174AA File Offset: 0x009156AA
		public SPChunkedCharArray(long size)
			: base(size)
		{
		}

		// Token: 0x0601807F RID: 98431 RVA: 0x009174B3 File Offset: 0x009156B3
		public SPChunkedCharArray(char[] chars)
			: this((long)chars.Length)
		{
			SPChunkedArray<char>.Copy(chars, 0, this, 0, chars.Length);
		}

		// Token: 0x06018080 RID: 98432 RVA: 0x009174CC File Offset: 0x009156CC
		public SPChunkedCharArray(string s)
			: this((long)s.Length)
		{
			int num = 0;
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				s.CopyTo(num, sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
				num += sparrayChunk.Length;
			}
		}

		// Token: 0x06018081 RID: 98433 RVA: 0x00917540 File Offset: 0x00915740
		public SPChunkedCharArray(IntPtr pData, int length)
			: this((long)length)
		{
			this.SetUTF16String(pData, length);
		}

		// Token: 0x06018082 RID: 98434 RVA: 0x00917554 File Offset: 0x00915754
		public void WriteTo(TextWriter writer)
		{
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				writer.Write(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
			}
		}

		// Token: 0x06018083 RID: 98435 RVA: 0x009175B0 File Offset: 0x009157B0
		public void AppendTo(StringBuilder sb)
		{
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				sb.Append(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
			}
		}

		// Token: 0x06018084 RID: 98436 RVA: 0x0091760C File Offset: 0x0091580C
		public override string ToString()
		{
			if (base.Length == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(base.Length);
			this.AppendTo(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06018085 RID: 98437 RVA: 0x00917640 File Offset: 0x00915840
		private unsafe void SetUTF16String(IntPtr pData, int nLength)
		{
			char* ptr = (char*)(void*)pData;
			int num = 0;
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				Marshal.Copy((IntPtr)((void*)ptr), sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
				ptr += sparrayChunk.Length;
				num += sparrayChunk.Length;
			}
		}
	}
}
