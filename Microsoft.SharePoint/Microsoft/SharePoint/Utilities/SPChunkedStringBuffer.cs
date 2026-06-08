using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026FF RID: 9983
	internal class SPChunkedStringBuffer : SPChunkedArrayList<char>, IDisposable
	{
		// Token: 0x0601809B RID: 98459 RVA: 0x0091796A File Offset: 0x00915B6A
		public SPChunkedStringBuffer()
			: base(4096)
		{
		}

		// Token: 0x0601809C RID: 98460 RVA: 0x00917977 File Offset: 0x00915B77
		public SPChunkedStringBuffer(int size)
			: base(size)
		{
		}

		// Token: 0x0601809D RID: 98461 RVA: 0x00917980 File Offset: 0x00915B80
		public SPChunkedStringBuffer(string str)
			: base(str.Length)
		{
			this.Append(str);
		}

		// Token: 0x0601809E RID: 98462 RVA: 0x00917995 File Offset: 0x00915B95
		public void Dispose()
		{
			if (this.m_disposed)
			{
				return;
			}
			this.m_disposed = true;
		}

		// Token: 0x0601809F RID: 98463 RVA: 0x009179A7 File Offset: 0x00915BA7
		internal unsafe static void Vmemcpy(byte* dst, byte* src, int len)
		{
			if (len == 0)
			{
				return;
			}
			SPChunkedStringBuffer.memcpyimpl(src, dst, len);
		}

		// Token: 0x060180A0 RID: 98464 RVA: 0x009179B5 File Offset: 0x00915BB5
		internal unsafe static void Vmemcpystr(char* dst, char* src, int cch)
		{
			SPChunkedStringBuffer.memcpyimpl((byte*)src, (byte*)dst, 2 * cch);
		}

		// Token: 0x060180A1 RID: 98465 RVA: 0x009179C4 File Offset: 0x00915BC4
		internal unsafe static void VmemMoveCharsInArray(char[] chars, int isrc, int idst, int count)
		{
			if (idst == isrc || count == 0)
			{
				return;
			}
			if (idst < 0 || count < 0 || isrc < 0 || idst + count > chars.Length || isrc + count > chars.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			fixed (char* ptr = chars)
			{
				if (idst > isrc)
				{
					if (isrc + count <= idst)
					{
						SPChunkedStringBuffer.Vmemcpystr(ptr + idst, ptr + isrc, count);
					}
					else
					{
						char* ptr2 = ptr + isrc + count - 1;
						char* ptr3 = ptr + idst + count - 1;
						while (count > 0)
						{
							*(ptr3--) = *(ptr2--);
							count--;
						}
					}
				}
				else if (idst + count <= isrc)
				{
					SPChunkedStringBuffer.Vmemcpystr(ptr + idst, ptr + isrc, count);
				}
				else
				{
					char* ptr4 = ptr + isrc;
					char* ptr5 = ptr + idst;
					while (count > 0)
					{
						*(ptr5++) = *(ptr4++);
						count--;
					}
				}
			}
		}

		// Token: 0x060180A2 RID: 98466 RVA: 0x00917AC0 File Offset: 0x00915CC0
		internal unsafe static void memcpyimpl(byte* src, byte* dest, int len)
		{
			if (len >= 16)
			{
				do
				{
					*(int*)dest = *(int*)src;
					*(int*)(dest + 4) = *(int*)(src + 4);
					*(int*)(dest + 8) = *(int*)(src + 8);
					*(int*)(dest + 12) = *(int*)(src + 12);
					dest += 16;
					src += 16;
				}
				while ((len -= 16) >= 16);
			}
			if (len > 0)
			{
				if ((len & 8) != 0)
				{
					*(int*)dest = *(int*)src;
					*(int*)(dest + 4) = *(int*)(src + 4);
					dest += 8;
					src += 8;
				}
				if ((len & 4) != 0)
				{
					*(int*)dest = *(int*)src;
					dest += 4;
					src += 4;
				}
				if ((len & 2) != 0)
				{
					*(short*)dest = *(short*)src;
					dest += 2;
					src += 2;
				}
				if ((len & 1) != 0)
				{
					*(dest++) = *(src++);
				}
			}
		}

		// Token: 0x060180A3 RID: 98467 RVA: 0x00917B74 File Offset: 0x00915D74
		internal unsafe static int xtow(uint val, char* buf, uint radix, bool is_neg)
		{
			char* ptr = buf;
			if (is_neg)
			{
				*(ptr++) = '-';
				val = -val;
			}
			char* ptr2 = ptr;
			do
			{
				uint num = val % radix;
				val /= radix;
				if (num > 9U)
				{
					*(ptr++) = (char)(num - 10U + 97U);
				}
				else
				{
					*(ptr++) = (char)(num + 48U);
				}
			}
			while (val > 0U);
			int num2 = (int)((long)(ptr - buf));
			*(ptr--) = '\0';
			do
			{
				char c = *ptr;
				*ptr = *ptr2;
				*ptr2 = c;
				ptr--;
				ptr2++;
			}
			while (ptr2 < ptr);
			return num2;
		}

		// Token: 0x060180A4 RID: 98468 RVA: 0x00917BEF File Offset: 0x00915DEF
		private static bool IsAsciiLetter(char c)
		{
			return ('A' <= c && c <= 'Z') || ('a' <= c && c <= 'z');
		}

		// Token: 0x060180A5 RID: 98469 RVA: 0x00917C0C File Offset: 0x00915E0C
		private static bool IsAsciiDigit(char c)
		{
			return '0' <= c && c <= '9';
		}

		// Token: 0x060180A6 RID: 98470 RVA: 0x00917C1D File Offset: 0x00915E1D
		internal unsafe static int itow(int i, char* pBuf, uint radix)
		{
			return SPChunkedStringBuffer.xtow((uint)i, pBuf, radix, i < 0);
		}

		// Token: 0x060180A7 RID: 98471 RVA: 0x00917C2B File Offset: 0x00915E2B
		private static bool IsHexDigit(char c)
		{
			return SPChunkedStringBuffer.IsAsciiDigit(c) || ('a' <= c && c <= 'f') || ('A' <= c && c <= 'F');
		}

		// Token: 0x060180A8 RID: 98472 RVA: 0x00917C50 File Offset: 0x00915E50
		private static bool IsXmlEscapeSequence(string s, int index)
		{
			return index + 6 < s.Length && s[index] == '_' && s[index + 1] == 'x' && SPChunkedStringBuffer.IsHexDigit(s[index + 2]) && SPChunkedStringBuffer.IsHexDigit(s[index + 3]) && SPChunkedStringBuffer.IsHexDigit(s[index + 4]) && SPChunkedStringBuffer.IsHexDigit(s[index + 5]) && s[index + 6] == '_';
		}

		// Token: 0x060180A9 RID: 98473 RVA: 0x00917CCF File Offset: 0x00915ECF
		public void Clear()
		{
			base.SetLength(0);
		}

		// Token: 0x060180AA RID: 98474 RVA: 0x00917CD8 File Offset: 0x00915ED8
		public void Truncate(int cchLen)
		{
			if (base.Length > cchLen)
			{
				base.SetLength(cchLen);
			}
		}

		// Token: 0x060180AB RID: 98475 RVA: 0x00917CEC File Offset: 0x00915EEC
		public unsafe void NullTerminate()
		{
			base.EnsureSize(base.Length + 1);
			int indexAndUpdateCurrentChunk = base.GetIndexAndUpdateCurrentChunk(base.Length + 1);
			fixed (char* arrayChunk = base.CurrentChunk.ArrayChunk)
			{
				arrayChunk[indexAndUpdateCurrentChunk] = '0';
			}
		}

		// Token: 0x060180AC RID: 98476 RVA: 0x00917D44 File Offset: 0x00915F44
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(base.Length);
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				stringBuilder.Append(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060180AD RID: 98477 RVA: 0x00917DB0 File Offset: 0x00915FB0
		public string Substring(int start, int cchLen)
		{
			if (start < 0 || cchLen < 0 || start + cchLen > base.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (cchLen == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(cchLen);
			int i = SPChunkingUtililty.GetChunkIndex(start, SPChunkedArray<char>.ChunkSizeBitShift);
			int offsetInChunk = SPChunkingUtililty.GetOffsetInChunk(start, SPChunkedArray<char>.ChunkSize);
			int chunkIndex = SPChunkingUtililty.GetChunkIndex(start + cchLen - 1, SPChunkedArray<char>.ChunkSizeBitShift);
			SPChunkingUtililty.GetOffsetInChunk(start + cchLen - 1, SPChunkedArray<char>.ChunkSize);
			SPArrayChunk<char> sparrayChunk = base.GetChunk(i);
			int num;
			if (i == chunkIndex)
			{
				num = cchLen;
			}
			else
			{
				num = sparrayChunk.Length - offsetInChunk;
			}
			stringBuilder.Append(sparrayChunk.ArrayChunk, offsetInChunk, num);
			i++;
			while (i < chunkIndex)
			{
				sparrayChunk = base.GetChunk(i++);
				stringBuilder.Append(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
				num += sparrayChunk.ArrayChunk.Length;
			}
			if (i == chunkIndex)
			{
				sparrayChunk = base.GetChunk(i);
				stringBuilder.Append(sparrayChunk.ArrayChunk, 0, cchLen - num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060180AE RID: 98478 RVA: 0x00917EAD File Offset: 0x009160AD
		public void Append(string str)
		{
			this.Append(str, 0, str.Length);
		}

		// Token: 0x060180AF RID: 98479 RVA: 0x00917EC0 File Offset: 0x009160C0
		public unsafe void Append(string str, int start, int cchLen)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (start < 0 || cchLen < 0 || start + cchLen > str.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			fixed (char* ptr = str)
			{
				this.Append(ptr + start, cchLen);
			}
		}

		// Token: 0x060180B0 RID: 98480 RVA: 0x00917F14 File Offset: 0x00916114
		public unsafe void Append(char* wz, int cchLen)
		{
			base.EnsureSize(base.Length + cchLen);
			int i = 0;
			int num = base.GetIndexAndUpdateCurrentChunk(base.Length);
			while (i < cchLen)
			{
				int num2 = Math.Min(cchLen - i, SPChunkedArrayList<char>.ChunkSize - num);
				fixed (char* arrayChunk = base.CurrentChunk.ArrayChunk)
				{
					SPChunkedStringBuffer.Vmemcpystr(arrayChunk + num, wz + i, num2);
				}
				i += num2;
				num += num2;
				base.Length += num2;
				if (num >= SPChunkedArrayList<char>.ChunkSize)
				{
					num -= SPChunkedArrayList<char>.ChunkSize;
					base.MoveNext();
				}
			}
		}

		// Token: 0x060180B1 RID: 98481 RVA: 0x00917FBC File Offset: 0x009161BC
		public unsafe int AppendBase10(int i)
		{
			base.EnsureSize(base.Length + 64);
			char[] array = new char[64];
			fixed (char* ptr = array)
			{
				int num = SPChunkedStringBuffer.itow(i, ptr, 10U);
				this.Append(ptr, num);
				return num;
			}
		}

		// Token: 0x060180B2 RID: 98482 RVA: 0x00918014 File Offset: 0x00916214
		public unsafe int AppendBase16(int i)
		{
			base.EnsureSize(base.Length + 64);
			char[] array = new char[64];
			fixed (char* ptr = array)
			{
				int num = SPChunkedStringBuffer.itow(i, ptr, 16U);
				this.Append(ptr, num);
				return num;
			}
		}

		// Token: 0x060180B3 RID: 98483 RVA: 0x0091806C File Offset: 0x0091626C
		public void Append(SPChunkedStringBuffer buf)
		{
			foreach (SPArrayChunk<char> sparrayChunk in buf.Chunks)
			{
				base.Append(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
			}
		}

		// Token: 0x060180B4 RID: 98484 RVA: 0x009180C8 File Offset: 0x009162C8
		public void Append(SPChunkedStringBuffer buf, int index, int count)
		{
			if (index < 0 || count < 0 || index + count > buf.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			int num = SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<char>.ChunkSizeBitShift);
			int num2 = SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<char>.ChunkSize);
			int i = 0;
			while (i < count)
			{
				SPArrayChunk<char> chunk = buf.GetChunk(num);
				int num3 = Math.Min(chunk.Length - num2, count - i);
				base.Append(chunk.ArrayChunk, num2, num3);
				num2 = 0;
				i += num3;
				num++;
			}
		}

		// Token: 0x060180B5 RID: 98485 RVA: 0x00918144 File Offset: 0x00916344
		public void Insert(int iIndex, string strToInsert)
		{
			if (iIndex > base.Length || iIndex < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (string.IsNullOrEmpty(strToInsert))
			{
				return;
			}
			base.EnsureSize(base.Length + strToInsert.Length);
			if (strToInsert.Length >= SPChunkedArrayList<char>.ChunkSize)
			{
				for (int i = 0; i < strToInsert.Length; i += SPChunkedArrayList<char>.ChunkSize - 1)
				{
					this.InsertShortString(iIndex + i, strToInsert.Substring(i, Math.Min(strToInsert.Length - i, SPChunkedArrayList<char>.ChunkSize - 1)));
				}
				return;
			}
			this.InsertShortString(iIndex, strToInsert);
		}

		// Token: 0x060180B6 RID: 98486 RVA: 0x009181D4 File Offset: 0x009163D4
		internal void InsertShortString(int iIndex, string strToInsert)
		{
			int i = SPChunkingUtililty.GetChunkIndex(iIndex, SPChunkedArray<char>.ChunkSizeBitShift);
			int num = SPChunkingUtililty.GetOffsetInChunk(iIndex, SPChunkedArray<char>.ChunkSize);
			base.EnsureSize(base.Length + strToInsert.Length);
			string text = strToInsert;
			while (i < base.NumberOfChunks)
			{
				SPArrayChunk<char> chunk = base.GetChunk(i);
				text = SPChunkedStringBuffer.InsertInChunk(chunk, num, text);
				num = 0;
				i++;
			}
			base.SetLength(base.Length + strToInsert.Length);
			if (text != null)
			{
				SPArrayChunk<char> chunk2 = base.GetChunk(i);
				text.CopyTo(0, chunk2.ArrayChunk, 0, text.Length);
			}
		}

		// Token: 0x060180B7 RID: 98487 RVA: 0x00918264 File Offset: 0x00916464
		internal static string InsertInChunk(SPArrayChunk<char> chunk, int iIndex, string strToInsert)
		{
			if (strToInsert == null || iIndex < 0 || iIndex > chunk.Length)
			{
				throw new ArgumentException();
			}
			int num;
			int num2;
			string text;
			if (iIndex + strToInsert.Length > chunk.ArrayChunk.Length)
			{
				num = chunk.ArrayChunk.Length - iIndex;
				StringBuilder stringBuilder = new StringBuilder(strToInsert, num, strToInsert.Length - num, strToInsert.Length);
				stringBuilder.Append(chunk.ArrayChunk, iIndex, chunk.Length - iIndex);
				num2 = 0;
				text = stringBuilder.ToString();
			}
			else
			{
				num = strToInsert.Length;
				int num3 = chunk.Length + strToInsert.Length - chunk.ArrayChunk.Length;
				if (num3 > 0)
				{
					text = new string(chunk.ArrayChunk, chunk.Length - num3, num3);
					num2 = chunk.Length - num3 - iIndex;
				}
				else
				{
					num2 = chunk.Length - iIndex;
					text = null;
				}
			}
			SPChunkedStringBuffer.VmemMoveCharsInArray(chunk.ArrayChunk, iIndex, iIndex + num, num2);
			strToInsert.CopyTo(0, chunk.ArrayChunk, iIndex, num);
			return text;
		}

		// Token: 0x060180B8 RID: 98488 RVA: 0x0091834F File Offset: 0x0091654F
		public void Remove(int startIndex, int count)
		{
			if (count > SPChunkedArrayList<char>.ChunkSize - 1)
			{
				while (count > SPChunkedArrayList<char>.ChunkSize - 1)
				{
					this.RemoveShortString(startIndex, SPChunkedArrayList<char>.ChunkSize - 1);
					count -= SPChunkedArrayList<char>.ChunkSize - 1;
				}
			}
			this.RemoveShortString(startIndex, count);
		}

		// Token: 0x060180B9 RID: 98489 RVA: 0x00918388 File Offset: 0x00916588
		internal void RemoveShortString(int startIndex, int count)
		{
			if (startIndex >= base.Length || count == 0)
			{
				return;
			}
			if (startIndex + count > base.Length)
			{
				count = base.Length - startIndex;
			}
			int i = SPChunkingUtililty.GetChunkIndex(startIndex, SPChunkedArray<char>.ChunkSizeBitShift);
			int num = SPChunkingUtililty.GetOffsetInChunk(startIndex, SPChunkedArray<char>.ChunkSize);
			SPArrayChunk<char> sparrayChunk = base.GetChunk(i);
			int num2 = count;
			while (i < base.NumberOfChunks)
			{
				SPArrayChunk<char> chunk = base.GetChunk(++i);
				num2 = SPChunkedStringBuffer.RemoveFromChunk(sparrayChunk, num, num2, chunk);
				num = 0;
				sparrayChunk = chunk;
				if (sparrayChunk == null)
				{
					break;
				}
			}
			base.SetLength(base.Length - count);
		}

		// Token: 0x060180BA RID: 98490 RVA: 0x00918414 File Offset: 0x00916614
		internal static int RemoveFromChunk(SPArrayChunk<char> chunk, int iIndex, int count, SPArrayChunk<char> nextchunk)
		{
			if (iIndex >= chunk.Length)
			{
				return 0;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4;
			if (iIndex + count > chunk.Length)
			{
				num4 = chunk.ArrayChunk.Length - iIndex;
				num3 = iIndex + count - chunk.Length;
			}
			else
			{
				num = chunk.Length - iIndex - count;
				num4 = chunk.ArrayChunk.Length - chunk.Length + count;
			}
			SPChunkedStringBuffer.VmemMoveCharsInArray(chunk.ArrayChunk, iIndex + count, iIndex, num);
			if (nextchunk != null)
			{
				num2 = Math.Min(num4, nextchunk.Length - num3);
				if (num2 > 0)
				{
					Array.Copy(nextchunk.ArrayChunk, num3, chunk.ArrayChunk, chunk.ArrayChunk.Length - num4, num2);
				}
			}
			if (num2 <= 0)
			{
				return num3;
			}
			return num3 + num2;
		}

		// Token: 0x060180BB RID: 98491 RVA: 0x009184C0 File Offset: 0x009166C0
		public unsafe void AppendUTF16String(IntPtr pData, int length)
		{
			if (pData == IntPtr.Zero || length == 0)
			{
				return;
			}
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			char* ptr = (char*)(void*)pData;
			this.Append(ptr, length);
		}

		// Token: 0x060180BC RID: 98492 RVA: 0x009184F8 File Offset: 0x009166F8
		public unsafe int AppendHTMLText(string str, bool bPreserveSpaces)
		{
			IntPtr intPtr2;
			IntPtr intPtr = (intPtr2 = str);
			if (intPtr != 0)
			{
				intPtr2 = (IntPtr)((int)intPtr + RuntimeHelpers.OffsetToStringData);
			}
			char* ptr = intPtr2;
			int num;
			if (bPreserveSpaces)
			{
				num = this.AppendHTMLTextOpt(ptr, str.Length);
			}
			else
			{
				num = this.AppendHTMLTextOptNoPreserve(ptr, str.Length);
			}
			return num;
		}

		// Token: 0x060180BD RID: 98493 RVA: 0x00918538 File Offset: 0x00916738
		public unsafe int AppendHTMLTextOpt(string str)
		{
			IntPtr intPtr2;
			IntPtr intPtr = (intPtr2 = str);
			if (intPtr != 0)
			{
				intPtr2 = (IntPtr)((int)intPtr + RuntimeHelpers.OffsetToStringData);
			}
			char* ptr = intPtr2;
			return this.AppendHTMLTextOpt(ptr, str.Length);
		}

		// Token: 0x060180BE RID: 98494 RVA: 0x00918564 File Offset: 0x00916764
		public unsafe int AppendHTMLTextOpt(char* pwzBuf, int cchLen)
		{
			int length = base.Length;
			char* ptr = pwzBuf;
			bool flag = true;
			char c = *pwzBuf;
			while (cchLen-- != 0)
			{
				c = *pwzBuf;
				if (c < '@' && SPChunkedStringBuffer.rgcharMapPreserve[(int)c] != null && (c != ' ' || (flag = flag && c == ' ' && ptr == pwzBuf) || (pwzBuf[1] == ' ' && cchLen > 0)))
				{
					fixed (char* ptr2 = SPChunkedStringBuffer.rgcharMapPreserve[(int)c])
					{
						int num = (int)((long)(pwzBuf - ptr));
						this.Append(ptr, num);
						int length2 = SPChunkedStringBuffer.rgcharMapPreserve[(int)c].Length;
						this.Append(ptr2, length2);
						flag = flag || c == '\n';
						pwzBuf = (ptr = pwzBuf + 1);
					}
				}
				else
				{
					pwzBuf++;
				}
			}
			if (pwzBuf != ptr)
			{
				this.Append(ptr, (int)((long)(pwzBuf - ptr)));
			}
			return base.Length - length;
		}

		// Token: 0x060180BF RID: 98495 RVA: 0x00918650 File Offset: 0x00916850
		public unsafe int AppendHTMLTextOptNoPreserve(string str)
		{
			IntPtr intPtr2;
			IntPtr intPtr = (intPtr2 = str);
			if (intPtr != 0)
			{
				intPtr2 = (IntPtr)((int)intPtr + RuntimeHelpers.OffsetToStringData);
			}
			char* ptr = intPtr2;
			return this.AppendHTMLTextOptNoPreserve(ptr, str.Length);
		}

		// Token: 0x060180C0 RID: 98496 RVA: 0x0091867C File Offset: 0x0091687C
		public unsafe int AppendHTMLTextOptNoPreserve(char* pwzBuf, int cchLen)
		{
			int length = base.Length;
			while (cchLen-- > 0)
			{
				char c = *pwzBuf;
				if (c < '@' && SPChunkedStringBuffer.rgcharMap[(int)c] != null)
				{
					fixed (char* ptr = SPChunkedStringBuffer.rgcharMap[(int)c])
					{
						int length2 = SPChunkedStringBuffer.rgcharMap[(int)c].Length;
						this.Append(ptr, length2);
						pwzBuf++;
					}
				}
				else
				{
					base.Append(*(pwzBuf++));
				}
			}
			return base.Length - length;
		}

		// Token: 0x060180C1 RID: 98497 RVA: 0x009186FC File Offset: 0x009168FC
		public void AppendXmlNameEncode(string valueToEncode)
		{
			if (valueToEncode == null || valueToEncode.Length == 0)
			{
				return;
			}
			int length = valueToEncode.Length;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < length; i++)
			{
				char c = valueToEncode[i];
				if (SPChunkedStringBuffer.IsAsciiLetter(c) || SPChunkedStringBuffer.IsAsciiDigit(c) || (c == '_' && !SPChunkedStringBuffer.IsXmlEscapeSequence(valueToEncode, i)) || c == '-' || c == '.')
				{
					num2++;
				}
				else
				{
					if (num2 > 0)
					{
						this.Append(valueToEncode, num, num2);
						num2 = 0;
					}
					num = i + 1;
					this.Append("_x");
					int num3 = (int)c;
					if (num3 < 4096)
					{
						base.Append('0');
					}
					if (num3 < 256)
					{
						base.Append('0');
					}
					if (num3 < 16)
					{
						base.Append('0');
					}
					this.AppendBase16(num3);
					this.Append("_");
				}
			}
			if (num < length)
			{
				this.Append(valueToEncode, num, length - num);
			}
		}

		// Token: 0x060180C2 RID: 98498 RVA: 0x009187E4 File Offset: 0x009169E4
		public void AppendXmlValueEncode(string valueToEncode, bool removeInvalidXmlChars)
		{
			if (valueToEncode == null || valueToEncode.Length == 0)
			{
				return;
			}
			int length = valueToEncode.Length;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < length; i++)
			{
				bool flag = false;
				int num3 = (int)valueToEncode[i];
				short num4;
				if (num3 < 63)
				{
					if (num3 < 32 && removeInvalidXmlChars && SPHttpUtility.XML1_0ValidCharMap[num3] != 1)
					{
						flag = true;
						num4 = 7;
					}
					else
					{
						num4 = (short)SPHttpUtility.XMLCharMapAttrValue[num3];
					}
				}
				else if ((num3 >= 32 && num3 < 55295) || (num3 >= 57344 && num3 < 65533) || (num3 >= 65536 && num3 < 1114111))
				{
					num4 = 0;
				}
				else if (num3 >= 55296 && num3 <= 56319)
				{
					num4 = -1;
				}
				else
				{
					num4 = 3;
				}
				if (num4 != 0)
				{
					if (num2 > 0)
					{
						this.Append(valueToEncode, num, num2);
						num2 = 0;
					}
					if (!flag)
					{
						if (num4 == -1)
						{
							if (length > i + 1)
							{
								int num5 = (int)valueToEncode[i + 1];
								if (num5 >= 56320 && num5 <= 57343)
								{
									num3 = (num3 - 55296) * 1024 + (num5 - 56320) + 65536;
									i++;
								}
								this.Append("&#");
								this.AppendBase10(num3);
								base.Append(';');
							}
						}
						else if (num4 == 3)
						{
							this.Append("&#");
							this.AppendBase10(num3);
							base.Append(';');
						}
						else
						{
							this.Append(SPHttpUtility.HTMLData[(int)num4]);
						}
					}
					num = i + 1;
				}
				else
				{
					num2++;
				}
			}
			if (num < length)
			{
				this.Append(valueToEncode, num, length - num);
			}
		}

		// Token: 0x060180C3 RID: 98499 RVA: 0x0091897A File Offset: 0x00916B7A
		public void AppendXmlValueEncode(string valueToEncode)
		{
			this.AppendXmlValueEncode(valueToEncode, false);
		}

		// Token: 0x060180C4 RID: 98500 RVA: 0x00918984 File Offset: 0x00916B84
		public int IndexOf(string value)
		{
			return this.IndexOf(value, 0);
		}

		// Token: 0x060180C5 RID: 98501 RVA: 0x00918990 File Offset: 0x00916B90
		public int IndexOf(string value, int index)
		{
			int chunkIndex = SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<char>.ChunkSizeBitShift);
			int offsetInChunk = SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<char>.ChunkSize);
			return this.IndexOf(value, chunkIndex, offsetInChunk);
		}

		// Token: 0x060180C6 RID: 98502 RVA: 0x009189C0 File Offset: 0x00916BC0
		public unsafe int IndexOf(string value, int ixRow, int ixCol)
		{
			if (value.Length > SPChunkedArrayList<char>.ChunkSize)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.Length == 0)
			{
				return 0;
			}
			if (value.Length + ixRow * SPChunkedArrayList<char>.ChunkSize + ixCol > base.Length)
			{
				return -1;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (ixRow < base.NumberOfChunks)
			{
				SPArrayChunk<char> chunk = base.GetChunk(ixRow);
				fixed (char* ptr = value)
				{
					fixed (char* arrayChunk = chunk.ArrayChunk)
					{
						char* ptr2 = arrayChunk + ixCol;
						char* ptr3 = null;
						while (ixCol < chunk.Length && num3 < value.Length)
						{
							if (*ptr2 != ptr[num3])
							{
								if (num3 > 0)
								{
									num3 = 0;
									ixCol = num2;
									if (ixRow != num)
									{
										ixRow = num;
										ixCol++;
										break;
									}
									ptr2 = ptr3;
								}
							}
							else
							{
								if (num3 == 0)
								{
									ptr3 = ptr2;
									num2 = ixCol;
									num = ixRow;
								}
								num3++;
							}
							ixCol++;
							ptr2++;
						}
						if (num3 == value.Length)
						{
							return ixRow * SPChunkedArrayList<char>.ChunkSize + (ixCol - num3);
						}
					}
					ixRow++;
					ixCol = 0;
				}
			}
			return -1;
		}

		// Token: 0x060180C7 RID: 98503 RVA: 0x00918AF0 File Offset: 0x00916CF0
		public int LastIndexOf(string value)
		{
			return this.LastIndexOf(value, base.Length - 1);
		}

		// Token: 0x060180C8 RID: 98504 RVA: 0x00918B01 File Offset: 0x00916D01
		public int LastIndexOf(string value, int index)
		{
			return this.LastIndexOf(value, SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<char>.ChunkSizeBitShift), SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<char>.ChunkSize));
		}

		// Token: 0x060180C9 RID: 98505 RVA: 0x00918B20 File Offset: 0x00916D20
		public unsafe int LastIndexOf(string value, int ixRow, int ixCol)
		{
			if (value.Length > SPChunkedArrayList<char>.ChunkSize)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.Length == 0)
			{
				return 0;
			}
			int num = value.Length - 1;
			int num2 = 0;
			int num3 = 0;
			if (ixRow > base.NumberOfChunks - 1)
			{
				ixRow = base.NumberOfChunks - 1;
			}
			int num4 = num;
			while (ixRow >= 0)
			{
				SPArrayChunk<char> chunk = base.GetChunk(ixRow);
				int length = chunk.Length;
				fixed (char* ptr = value)
				{
					fixed (char* arrayChunk = chunk.ArrayChunk)
					{
						char* ptr2 = arrayChunk + ixCol;
						char* ptr3 = null;
						while (ixCol >= 0 && num4 >= 0)
						{
							if (*ptr2 != ptr[num4])
							{
								if (num4 < num)
								{
									num4 = num;
									ixCol = num3;
									if (ixRow != num2)
									{
										ixRow = num2;
										ixCol--;
										break;
									}
									ptr2 = ptr3;
								}
							}
							else
							{
								if (num4 == num)
								{
									ptr3 = ptr2;
									num3 = ixCol;
									num2 = ixRow;
								}
								num4--;
							}
							ixCol--;
							ptr2--;
						}
						if (num4 == -1)
						{
							return ixRow * SPChunkedArrayList<char>.ChunkSize + ixCol + 1;
						}
					}
				}
				ixRow--;
				ixCol = SPChunkedArrayList<char>.ChunkSize - 1;
			}
			return -1;
		}

		// Token: 0x060180CA RID: 98506 RVA: 0x00918C54 File Offset: 0x00916E54
		internal XmlDocument CreateXmlDoc()
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.None;
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(this.ToString()), xmlReaderSettings))
			{
				xmlDocument.Load(xmlReader);
			}
			return xmlDocument;
		}

		// Token: 0x060180CB RID: 98507 RVA: 0x00918CAC File Offset: 0x00916EAC
		internal void WriteValue(XmlWriter w)
		{
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				w.WriteValue(new string(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length));
			}
		}

		// Token: 0x060180CC RID: 98508 RVA: 0x00918D0C File Offset: 0x00916F0C
		internal void WriteString(XmlWriter w)
		{
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				w.WriteString(new string(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length));
			}
		}

		// Token: 0x060180CD RID: 98509 RVA: 0x00918D6C File Offset: 0x00916F6C
		internal void WriteRaw(XmlWriter w)
		{
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				w.WriteRaw(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
			}
		}

		// Token: 0x060180CE RID: 98510 RVA: 0x00918DC8 File Offset: 0x00916FC8
		internal void WriteTo(TextWriter w)
		{
			foreach (SPArrayChunk<char> sparrayChunk in base.Chunks)
			{
				w.Write(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
			}
		}

		// Token: 0x060180CF RID: 98511 RVA: 0x00918E24 File Offset: 0x00917024
		internal void WriteTo(TextWriter w, int bufferPosition, int count)
		{
			if (bufferPosition > base.Length || bufferPosition < 0)
			{
				throw new ArgumentOutOfRangeException("bufferPosition");
			}
			if (bufferPosition + count > base.Length || count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count == 0 || bufferPosition == base.Length || base.Length == 0)
			{
				return;
			}
			int num = SPChunkingUtililty.GetChunkIndex(bufferPosition, SPChunkedArray<char>.ChunkSizeBitShift);
			int offsetInChunk = SPChunkingUtililty.GetOffsetInChunk(bufferPosition, SPChunkedArray<char>.ChunkSize);
			SPArrayChunk<char> sparrayChunk = base.GetChunk(num);
			int num2 = Math.Min(sparrayChunk.Length - offsetInChunk, count);
			w.Write(sparrayChunk.ArrayChunk, offsetInChunk, num2);
			count -= num2;
			num++;
			int i;
			for (i = SPChunkedArray<char>.GetNumberOfChunks(count); i > 1; i--)
			{
				sparrayChunk = base.GetChunk(num++);
				w.Write(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
				count -= sparrayChunk.Length;
			}
			if (i > 0)
			{
				sparrayChunk = base.GetChunk(num);
				num2 = Math.Min(sparrayChunk.Length, count);
				w.Write(sparrayChunk.ArrayChunk, 0, num2);
			}
		}

		// Token: 0x060180D0 RID: 98512 RVA: 0x00918F24 File Offset: 0x00917124
		public Stream CreateUTF8ReadonlyStream()
		{
			return new SPChunkedStringBuffer.UTF8ReadonlyStream(this);
		}

		// Token: 0x060180D1 RID: 98513 RVA: 0x00918F2C File Offset: 0x0091712C
		internal SPBstrPtr ToSPBstrPtr()
		{
			SPBstrPtr spbstrPtr = new SPBstrPtr(base.Length);
			for (int i = 0; i < base.NumberOfChunks; i++)
			{
				SPArrayChunk<char> chunk = base.GetChunk(i);
				spbstrPtr.AppendChars(chunk.ArrayChunk, chunk.Length);
			}
			spbstrPtr.AppendInt16(0);
			return spbstrPtr;
		}

		// Token: 0x060180D2 RID: 98514 RVA: 0x00918F78 File Offset: 0x00917178
		// Note: this type is marked as 'beforefieldinit'.
		static SPChunkedStringBuffer()
		{
			string[] array = new string[64];
			array[34] = "&quot;";
			array[38] = "&amp;";
			array[39] = "&#39;";
			array[60] = "&lt;";
			array[62] = "&gt;";
			SPChunkedStringBuffer.rgcharMap = array;
			string[] array2 = new string[64];
			array2[10] = "<br />";
			array2[13] = " ";
			array2[32] = "&#160;";
			array2[34] = "&quot;";
			array2[38] = "&amp;";
			array2[39] = "&#39;";
			array2[60] = "&lt;";
			array2[62] = "&gt;";
			SPChunkedStringBuffer.rgcharMapPreserve = array2;
		}

		// Token: 0x0400F4F4 RID: 62708
		private bool m_disposed;

		// Token: 0x0400F4F5 RID: 62709
		internal static string[] rgcharMap;

		// Token: 0x0400F4F6 RID: 62710
		internal static string[] rgcharMapPreserve;

		// Token: 0x02002700 RID: 9984
		private class UTF8ReadonlyStream : Stream
		{
			// Token: 0x060180D3 RID: 98515 RVA: 0x00919018 File Offset: 0x00917218
			public UTF8ReadonlyStream(SPChunkedStringBuffer sb)
			{
				if (sb == null)
				{
					throw new ArgumentNullException("sb");
				}
				this.m_chunkStringBuffer = sb;
				this.m_chunkSize = Math.Min(this.m_chunkStringBuffer.Length, this.m_chunkSize);
				this.m_numSmallerChunks = ((this.m_chunkStringBuffer.Length == 0 || this.m_chunkSize == 0) ? 0 : ((this.m_chunkStringBuffer.Length - 1) / this.m_chunkSize + 1));
				this.m_chars = new char[this.m_chunkSize + 1];
				this.m_byteLength = -1L;
			}

			// Token: 0x17007413 RID: 29715
			// (get) Token: 0x060180D4 RID: 98516 RVA: 0x009190B8 File Offset: 0x009172B8
			public override bool CanRead
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17007414 RID: 29716
			// (get) Token: 0x060180D5 RID: 98517 RVA: 0x009190BB File Offset: 0x009172BB
			public override bool CanWrite
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17007415 RID: 29717
			// (get) Token: 0x060180D6 RID: 98518 RVA: 0x009190BE File Offset: 0x009172BE
			public override bool CanSeek
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17007416 RID: 29718
			// (get) Token: 0x060180D7 RID: 98519 RVA: 0x009190C4 File Offset: 0x009172C4
			public override long Length
			{
				get
				{
					if (this.m_byteLength < 0L)
					{
						int i = 0;
						int num = this.m_chunkSize + 1;
						long num2 = 0L;
						while (i < this.m_chunkStringBuffer.Length)
						{
							int num3 = this.m_chunkStringBuffer.Read(this.m_chars, 0, i, num);
							if (num3 == 0)
							{
								break;
							}
							int num4;
							if (num3 == num)
							{
								if (char.IsSurrogatePair(this.m_chars[num3 - 2], this.m_chars[num3 - 1]))
								{
									num4 = num3;
									num = this.m_chunkSize;
								}
								else
								{
									num4 = num3 - 1;
									num = this.m_chunkSize + 1;
								}
							}
							else
							{
								num4 = num3;
								num = this.m_chunkSize + 1;
							}
							num2 += (long)Encoding.UTF8.GetByteCount(this.m_chars, 0, num4);
							i += num4;
						}
						this.m_byteLength = num2;
					}
					return this.m_byteLength;
				}
			}

			// Token: 0x060180D8 RID: 98520 RVA: 0x0091918F File Offset: 0x0091738F
			public override void SetLength(long value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060180D9 RID: 98521 RVA: 0x00919196 File Offset: 0x00917396
			public override long Seek(long offset, SeekOrigin origin)
			{
				throw new NotSupportedException();
			}

			// Token: 0x17007417 RID: 29719
			// (get) Token: 0x060180DA RID: 98522 RVA: 0x0091919D File Offset: 0x0091739D
			// (set) Token: 0x060180DB RID: 98523 RVA: 0x009191A4 File Offset: 0x009173A4
			public override long Position
			{
				get
				{
					throw new NotSupportedException();
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x060180DC RID: 98524 RVA: 0x009191AB File Offset: 0x009173AB
			public override void Flush()
			{
			}

			// Token: 0x060180DD RID: 98525 RVA: 0x009191B0 File Offset: 0x009173B0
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
				if (buffer.Length - offset < count)
				{
					throw new ArgumentException("buffer is null");
				}
				if (this.m_chunkStringBuffer == null)
				{
					throw new InvalidOperationException();
				}
				if (this.m_chunkIndex >= this.m_numSmallerChunks)
				{
					return 0;
				}
				int num = 0;
				while (count > 0 && this.m_chunkIndex < this.m_numSmallerChunks)
				{
					if (this.m_bytes == null)
					{
						this.GetCurrentChunkBytes();
					}
					if (this.m_pos < this.m_bytes.Length)
					{
						int num2 = this.m_bytes.Length - this.m_pos;
						if (num2 > count)
						{
							num2 = count;
						}
						Buffer.BlockCopy(this.m_bytes, this.m_pos, buffer, offset, num2);
						count -= num2;
						num += num2;
						offset += num2;
						this.m_pos += num2;
					}
					if (this.m_pos >= this.m_bytes.Length)
					{
						this.m_pos = 0;
						this.m_chunkIndex++;
						this.m_bytes = null;
					}
				}
				return num;
			}

			// Token: 0x060180DE RID: 98526 RVA: 0x009192C8 File Offset: 0x009174C8
			public override int ReadByte()
			{
				while (this.m_chunkIndex < this.m_numSmallerChunks)
				{
					if (this.m_bytes == null)
					{
						this.GetCurrentChunkBytes();
						this.m_pos = 0;
					}
					if (this.m_pos < this.m_bytes.Length)
					{
						return (int)this.m_bytes[this.m_pos++];
					}
					this.m_pos = 0;
					this.m_chunkIndex++;
					this.m_bytes = null;
				}
				return -1;
			}

			// Token: 0x060180DF RID: 98527 RVA: 0x00919340 File Offset: 0x00917540
			private void GetCurrentChunkBytes()
			{
				if (this.m_chunkIndex >= this.m_numSmallerChunks)
				{
					throw new InvalidOperationException();
				}
				int num = this.m_chunkSize * this.m_chunkIndex;
				int num2 = this.m_chunkSize;
				if (this.m_isCurrentChunkEndSurrogate)
				{
					num++;
				}
				else
				{
					num2++;
				}
				int num3 = this.m_chunkStringBuffer.Read(this.m_chars, 0, num, num2);
				if (num3 == 0)
				{
					return;
				}
				if (num3 != num2)
				{
					this.m_isCurrentChunkEndSurrogate = false;
					this.m_bytes = Encoding.UTF8.GetBytes(this.m_chars, 0, num3);
					return;
				}
				if (char.IsSurrogatePair(this.m_chars[num3 - 2], this.m_chars[num3 - 1]))
				{
					this.m_isCurrentChunkEndSurrogate = true;
					this.m_bytes = Encoding.UTF8.GetBytes(this.m_chars, 0, num3);
					return;
				}
				this.m_isCurrentChunkEndSurrogate = false;
				this.m_bytes = Encoding.UTF8.GetBytes(this.m_chars, 0, num3 - 1);
			}

			// Token: 0x060180E0 RID: 98528 RVA: 0x00919421 File Offset: 0x00917621
			public override void Write(byte[] buffer, int offset, int count)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060180E1 RID: 98529 RVA: 0x00919428 File Offset: 0x00917628
			public override void WriteByte(byte value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060180E2 RID: 98530 RVA: 0x0091942F File Offset: 0x0091762F
			protected override void Dispose(bool disposing)
			{
				if (disposing)
				{
					this.m_chunkStringBuffer = null;
				}
				base.Dispose(disposing);
			}

			// Token: 0x0400F4F7 RID: 62711
			private SPChunkedStringBuffer m_chunkStringBuffer;

			// Token: 0x0400F4F8 RID: 62712
			private long m_byteLength;

			// Token: 0x0400F4F9 RID: 62713
			private int m_chunkIndex;

			// Token: 0x0400F4FA RID: 62714
			private int m_pos;

			// Token: 0x0400F4FB RID: 62715
			private byte[] m_bytes;

			// Token: 0x0400F4FC RID: 62716
			private char[] m_chars;

			// Token: 0x0400F4FD RID: 62717
			private bool m_isCurrentChunkEndSurrogate;

			// Token: 0x0400F4FE RID: 62718
			private int m_chunkSize = SPChunkedArrayList<char>.ChunkSize / 2;

			// Token: 0x0400F4FF RID: 62719
			private int m_numSmallerChunks;
		}
	}
}
