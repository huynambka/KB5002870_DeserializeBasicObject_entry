using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Server.Data;

internal class SPChunkedStringBuffer : SPChunkedArrayList<char>, IDisposable
{
	private class UTF8ReadonlyStream : Stream
	{
		private SPChunkedStringBuffer m_chunkStringBuffer;

		private long m_byteLength;

		private int m_chunkIndex;

		private int m_pos;

		private byte[] m_bytes;

		private char[] m_chars;

		private bool m_isCurrentChunkEndSurrogate;

		private int m_chunkSize = SPChunkedArrayList<char>.ChunkSize / 2;

		private int m_numSmallerChunks;

		public override bool CanRead => true;

		public override bool CanWrite => false;

		public override bool CanSeek => false;

		public override long Length
		{
			get
			{
				checked
				{
					if (m_byteLength < 0)
					{
						int i = 0;
						int num = m_chunkSize + 1;
						int num2 = 0;
						long num3 = 0L;
						int num4 = 0;
						for (; i < m_chunkStringBuffer.Length; i += num2)
						{
							num4 = m_chunkStringBuffer.Read(m_chars, 0, i, num);
							if (num4 == 0)
							{
								break;
							}
							if (num4 == num)
							{
								if (char.IsSurrogatePair(m_chars[num4 - 2], m_chars[num4 - 1]))
								{
									num2 = num4;
									num = m_chunkSize;
								}
								else
								{
									num2 = num4 - 1;
									num = m_chunkSize + 1;
								}
							}
							else
							{
								num2 = num4;
								num = m_chunkSize + 1;
							}
							num3 += Encoding.UTF8.GetByteCount(m_chars, 0, num2);
						}
						m_byteLength = num3;
					}
					return m_byteLength;
				}
			}
		}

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

		public UTF8ReadonlyStream(SPChunkedStringBuffer sb)
		{
			if (sb == null)
			{
				throw new ArgumentNullException("sb");
			}
			m_chunkStringBuffer = sb;
			m_chunkSize = Math.Min(m_chunkStringBuffer.Length, m_chunkSize);
			checked
			{
				m_numSmallerChunks = ((m_chunkStringBuffer.Length != 0 && m_chunkSize != 0) ? (unchecked(checked(m_chunkStringBuffer.Length - 1) / m_chunkSize) + 1) : 0);
				m_chars = new char[m_chunkSize + 1];
				m_byteLength = -1L;
			}
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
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
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			checked
			{
				if (buffer.Length - offset < count)
				{
					throw new ArgumentException("buffer is null");
				}
				if (m_chunkStringBuffer == null)
				{
					throw new InvalidOperationException();
				}
				if (m_chunkIndex >= m_numSmallerChunks)
				{
					return 0;
				}
				int num = 0;
				while (count > 0 && m_chunkIndex < m_numSmallerChunks)
				{
					if (m_bytes == null)
					{
						GetCurrentChunkBytes();
					}
					if (m_pos < m_bytes.Length)
					{
						int num2 = m_bytes.Length - m_pos;
						if (num2 > count)
						{
							num2 = count;
						}
						Buffer.BlockCopy(m_bytes, m_pos, buffer, offset, num2);
						count -= num2;
						num += num2;
						offset += num2;
						m_pos += num2;
					}
					if (m_pos >= m_bytes.Length)
					{
						m_pos = 0;
						m_chunkIndex++;
						m_bytes = null;
					}
				}
				return num;
			}
		}

		public override int ReadByte()
		{
			checked
			{
				while (m_chunkIndex < m_numSmallerChunks)
				{
					if (m_bytes == null)
					{
						GetCurrentChunkBytes();
						m_pos = 0;
					}
					if (m_pos < m_bytes.Length)
					{
						return m_bytes[m_pos++];
					}
					m_pos = 0;
					m_chunkIndex++;
					m_bytes = null;
				}
				return -1;
			}
		}

		private void GetCurrentChunkBytes()
		{
			if (m_chunkIndex >= m_numSmallerChunks)
			{
				throw new InvalidOperationException();
			}
			checked
			{
				int num = m_chunkSize * m_chunkIndex;
				int num2 = m_chunkSize;
				if (m_isCurrentChunkEndSurrogate)
				{
					num++;
				}
				else
				{
					num2++;
				}
				int num3 = m_chunkStringBuffer.Read(m_chars, 0, num, num2);
				if (num3 == 0)
				{
					return;
				}
				if (num3 == num2)
				{
					if (char.IsSurrogatePair(m_chars[num3 - 2], m_chars[num3 - 1]))
					{
						m_isCurrentChunkEndSurrogate = true;
						m_bytes = Encoding.UTF8.GetBytes(m_chars, 0, num3);
					}
					else
					{
						m_isCurrentChunkEndSurrogate = false;
						m_bytes = Encoding.UTF8.GetBytes(m_chars, 0, num3 - 1);
					}
				}
				else
				{
					m_isCurrentChunkEndSurrogate = false;
					m_bytes = Encoding.UTF8.GetBytes(m_chars, 0, num3);
				}
			}
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		public override void WriteByte(byte value)
		{
			throw new NotSupportedException();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				m_chunkStringBuffer = null;
			}
			base.Dispose(disposing);
		}
	}

	private bool m_disposed;

	internal static string[] rgcharMap;

	internal static string[] rgcharMapPreserve;

	public SPChunkedStringBuffer()
		: base(4096)
	{
	}

	public SPChunkedStringBuffer(int size)
		: base(size)
	{
	}

	public SPChunkedStringBuffer(string str)
		: base(str.Length)
	{
		Append(str);
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			m_disposed = true;
		}
	}

	internal unsafe static void Vmemcpy(byte* dst, byte* src, int len)
	{
		if (len != 0)
		{
			memcpyimpl(src, dst, len);
		}
	}

	internal unsafe static void Vmemcpystr(char* dst, char* src, int cch)
	{
		memcpyimpl((byte*)src, (byte*)dst, checked(2 * cch));
	}

	internal unsafe static void VmemMoveCharsInArray(char[] chars, int isrc, int idst, int count)
	{
		if (idst == isrc || count == 0)
		{
			return;
		}
		if (checked(idst < 0 || count < 0 || isrc < 0 || idst + count > chars.Length || isrc + count > chars.Length))
		{
			throw new ArgumentOutOfRangeException();
		}
		fixed (char* ptr = chars)
		{
			if (idst > isrc)
			{
				if (checked(isrc + count) <= idst)
				{
					Vmemcpystr((char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)idst) * (nint)2))), (char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)isrc) * (nint)2))), count);
					return;
				}
				char* ptr2 = (char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)isrc) * (nint)2)) + unchecked((nuint)checked(unchecked((nint)count) * (nint)2)) - 2);
				char* ptr3 = (char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)idst) * (nint)2)) + unchecked((nuint)checked(unchecked((nint)count) * (nint)2)) - 2);
				checked
				{
					while (count > 0)
					{
						*(ptr3--) = *(ptr2--);
						count--;
					}
				}
			}
			else if (checked(idst + count) <= isrc)
			{
				Vmemcpystr((char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)idst) * (nint)2))), (char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)isrc) * (nint)2))), count);
			}
			else
			{
				char* ptr4 = (char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)isrc) * (nint)2)));
				char* ptr5 = (char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)idst) * (nint)2)));
				checked
				{
					while (count > 0)
					{
						*(ptr5++) = *(ptr4++);
						count--;
					}
				}
			}
		}
	}

	internal unsafe static void memcpyimpl(byte* src, byte* dest, int len)
	{
		if (len >= 16)
		{
			do
			{
				*(int*)dest = *(int*)src;
				((int*)dest)[1] = ((int*)src)[1];
				((int*)dest)[2] = ((int*)src)[2];
				((int*)dest)[3] = ((int*)src)[3];
				dest = (byte*)checked(unchecked((nuint)dest) + (nuint)16u);
				src = (byte*)checked(unchecked((nuint)src) + (nuint)16u);
			}
			while ((len = checked(len - 16)) >= 16);
		}
		if (len > 0)
		{
			if ((len & 8) != 0)
			{
				*(int*)dest = *(int*)src;
				((int*)dest)[1] = ((int*)src)[1];
				dest = (byte*)checked(unchecked((nuint)dest) + (nuint)8u);
				src = (byte*)checked(unchecked((nuint)src) + (nuint)8u);
			}
			if ((len & 4) != 0)
			{
				*(int*)dest = *(int*)src;
				dest = (byte*)checked(unchecked((nuint)dest) + (nuint)4u);
				src = (byte*)checked(unchecked((nuint)src) + (nuint)4u);
			}
			if ((len & 2) != 0)
			{
				*(short*)dest = *(short*)src;
				dest = (byte*)checked(unchecked((nuint)dest) + (nuint)2u);
				src = (byte*)checked(unchecked((nuint)src) + (nuint)2u);
			}
			checked
			{
				if ((len & 1) != 0)
				{
					*(dest++) = *(src++);
				}
			}
		}
	}

	internal unsafe static int xtow(uint val, char* buf, uint radix, bool is_neg)
	{
		char* ptr = buf;
		char* ptr2;
		checked
		{
			if (is_neg)
			{
				*(ptr++) = '-';
				val = (uint)(-(int)val);
			}
			ptr2 = ptr;
		}
		do
		{
			uint num = val % radix;
			val /= radix;
			if (num > 9)
			{
				*checked(ptr++) = (char)checked((ushort)(num - 10 + 97));
			}
			else
			{
				*checked(ptr++) = (char)checked((ushort)(num + 48));
			}
		}
		while (val != 0);
		int result;
		checked
		{
			result = (int)(ptr - buf);
			*(ptr--) = '\0';
		}
		do
		{
			char c = *ptr;
			*ptr = *ptr2;
			*ptr2 = c;
			ptr = (char*)checked(unchecked((nuint)ptr) - (nuint)2u);
			ptr2 = (char*)checked(unchecked((nuint)ptr2) + (nuint)2u);
		}
		while (ptr2 < ptr);
		return result;
	}

	private static bool IsAsciiLetter(char c)
	{
		if ('A' > c || c > 'Z')
		{
			if ('a' <= c)
			{
				return c <= 'z';
			}
			return false;
		}
		return true;
	}

	private static bool IsAsciiDigit(char c)
	{
		if ('0' <= c)
		{
			return c <= '9';
		}
		return false;
	}

	internal unsafe static int itow(int i, char* pBuf, uint radix)
	{
		return xtow(checked((uint)i), pBuf, radix, i < 0);
	}

	private static bool IsHexDigit(char c)
	{
		if (!IsAsciiDigit(c) && ('a' > c || c > 'f'))
		{
			if ('A' <= c)
			{
				return c <= 'F';
			}
			return false;
		}
		return true;
	}

	private static bool IsXmlEscapeSequence(string s, int index)
	{
		checked
		{
			if (index + 6 < s.Length && s[index] == '_' && s[index + 1] == 'x' && IsHexDigit(s[index + 2]) && IsHexDigit(s[index + 3]) && IsHexDigit(s[index + 4]) && IsHexDigit(s[index + 5]))
			{
				return s[index + 6] == '_';
			}
			return false;
		}
	}

	public void Clear()
	{
		SetLength(0);
	}

	public void Truncate(int cchLen)
	{
		if (base.Length > cchLen)
		{
			SetLength(cchLen);
		}
	}

	public unsafe void NullTerminate()
	{
		int indexAndUpdateCurrentChunk;
		checked
		{
			EnsureSize(base.Length + 1);
			indexAndUpdateCurrentChunk = GetIndexAndUpdateCurrentChunk(base.Length + 1);
		}
		fixed (char* arrayChunk = base.CurrentChunk.ArrayChunk)
		{
			*(short*)checked(unchecked((nuint)arrayChunk) + unchecked((nuint)checked(unchecked((nint)indexAndUpdateCurrentChunk) * (nint)2))) = 48;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(base.Length);
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			stringBuilder.Append(chunk.ArrayChunk, 0, chunk.Length);
		}
		return stringBuilder.ToString();
	}

	public string Substring(int start, int cchLen)
	{
		checked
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
			int chunkIndex = SPChunkingUtililty.GetChunkIndex(start, SPChunkedArray<char>.ChunkSizeBitShift);
			int offsetInChunk = SPChunkingUtililty.GetOffsetInChunk(start, SPChunkedArray<char>.ChunkSize);
			int chunkIndex2 = SPChunkingUtililty.GetChunkIndex(start + cchLen - 1, SPChunkedArray<char>.ChunkSizeBitShift);
			SPChunkingUtililty.GetOffsetInChunk(start + cchLen - 1, SPChunkedArray<char>.ChunkSize);
			SPArrayChunk<char> chunk = GetChunk(chunkIndex);
			int num = ((chunkIndex != chunkIndex2) ? (chunk.Length - offsetInChunk) : cchLen);
			stringBuilder.Append(chunk.ArrayChunk, offsetInChunk, num);
			chunkIndex++;
			while (chunkIndex < chunkIndex2)
			{
				chunk = GetChunk(chunkIndex++);
				stringBuilder.Append(chunk.ArrayChunk, 0, chunk.Length);
				num += chunk.ArrayChunk.Length;
			}
			if (chunkIndex == chunkIndex2)
			{
				chunk = GetChunk(chunkIndex);
				stringBuilder.Append(chunk.ArrayChunk, 0, cchLen - num);
			}
			return stringBuilder.ToString();
		}
	}

	public void Append(string str)
	{
		Append(str, 0, str.Length);
	}

	public unsafe void Append(string str, int start, int cchLen)
	{
		if (str == null)
		{
			throw new ArgumentNullException("str");
		}
		if (start < 0 || cchLen < 0 || checked(start + cchLen) > str.Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		fixed (char* ptr = str)
		{
			Append((char*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)start) * (nint)2))), cchLen);
		}
	}

	public unsafe void Append(char* wz, int cchLen)
	{
		checked
		{
			EnsureSize(base.Length + cchLen);
			int num = 0;
			int num2 = GetIndexAndUpdateCurrentChunk(base.Length);
			while (num < cchLen)
			{
				int num3 = Math.Min(cchLen - num, SPChunkedArrayList<char>.ChunkSize - num2);
				unchecked
				{
					fixed (char* arrayChunk = base.CurrentChunk.ArrayChunk)
					{
						Vmemcpystr((char*)checked(unchecked((nuint)arrayChunk) + unchecked((nuint)checked(unchecked((nint)num2) * (nint)2))), (char*)checked(unchecked((nuint)wz) + unchecked((nuint)checked(unchecked((nint)num) * (nint)2))), num3);
					}
				}
				num += num3;
				num2 += num3;
				base.Length += num3;
				if (num2 >= SPChunkedArrayList<char>.ChunkSize)
				{
					num2 -= SPChunkedArrayList<char>.ChunkSize;
					MoveNext();
				}
			}
		}
	}

	public unsafe int AppendBase10(int i)
	{
		EnsureSize(checked(base.Length + 64));
		fixed (char* ptr = new char[64])
		{
			int num = itow(i, ptr, 10u);
			Append(ptr, num);
			return num;
		}
	}

	public unsafe int AppendBase16(int i)
	{
		EnsureSize(checked(base.Length + 64));
		fixed (char* ptr = new char[64])
		{
			int num = itow(i, ptr, 16u);
			Append(ptr, num);
			return num;
		}
	}

	public void Append(SPChunkedStringBuffer buf)
	{
		foreach (SPArrayChunk<char> chunk in buf.Chunks)
		{
			Append(chunk.ArrayChunk, 0, chunk.Length);
		}
	}

	public void Append(SPChunkedStringBuffer buf, int index, int count)
	{
		checked
		{
			if (index < 0 || count < 0 || index + count > buf.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			int num = SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<char>.ChunkSizeBitShift);
			int num2 = SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<char>.ChunkSize);
			int num3 = 0;
			while (num3 < count)
			{
				SPArrayChunk<char> chunk = buf.GetChunk(num);
				int num4 = Math.Min(chunk.Length - num2, count - num3);
				Append(chunk.ArrayChunk, num2, num4);
				num2 = 0;
				num3 += num4;
				num++;
			}
		}
	}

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
		checked
		{
			EnsureSize(base.Length + strToInsert.Length);
			if (strToInsert.Length >= SPChunkedArrayList<char>.ChunkSize)
			{
				for (int i = 0; i < strToInsert.Length; i += SPChunkedArrayList<char>.ChunkSize - 1)
				{
					InsertShortString(iIndex + i, strToInsert.Substring(i, Math.Min(strToInsert.Length - i, SPChunkedArrayList<char>.ChunkSize - 1)));
				}
			}
			else
			{
				InsertShortString(iIndex, strToInsert);
			}
		}
	}

	internal void InsertShortString(int iIndex, string strToInsert)
	{
		int i = SPChunkingUtililty.GetChunkIndex(iIndex, SPChunkedArray<char>.ChunkSizeBitShift);
		int iIndex2 = SPChunkingUtililty.GetOffsetInChunk(iIndex, SPChunkedArray<char>.ChunkSize);
		checked
		{
			EnsureSize(base.Length + strToInsert.Length);
			string text = strToInsert;
			for (; i < base.NumberOfChunks; i++)
			{
				SPArrayChunk<char> chunk = GetChunk(i);
				text = InsertInChunk(chunk, iIndex2, text);
				iIndex2 = 0;
			}
			SetLength(base.Length + strToInsert.Length);
			if (text != null)
			{
				SPArrayChunk<char> chunk2 = GetChunk(i);
				text.CopyTo(0, chunk2.ArrayChunk, 0, text.Length);
			}
		}
	}

	internal static string InsertInChunk(SPArrayChunk<char> chunk, int iIndex, string strToInsert)
	{
		if (strToInsert == null || iIndex < 0 || iIndex > chunk.Length)
		{
			throw new ArgumentException();
		}
		checked
		{
			int num;
			int count;
			string result;
			if (iIndex + strToInsert.Length > chunk.ArrayChunk.Length)
			{
				num = chunk.ArrayChunk.Length - iIndex;
				StringBuilder stringBuilder = new StringBuilder(strToInsert, num, strToInsert.Length - num, strToInsert.Length);
				stringBuilder.Append(chunk.ArrayChunk, iIndex, chunk.Length - iIndex);
				count = 0;
				result = stringBuilder.ToString();
			}
			else
			{
				num = strToInsert.Length;
				int num2 = chunk.Length + strToInsert.Length - chunk.ArrayChunk.Length;
				if (num2 > 0)
				{
					result = new string(chunk.ArrayChunk, chunk.Length - num2, num2);
					count = chunk.Length - num2 - iIndex;
				}
				else
				{
					count = chunk.Length - iIndex;
					result = null;
				}
			}
			VmemMoveCharsInArray(chunk.ArrayChunk, iIndex, iIndex + num, count);
			strToInsert.CopyTo(0, chunk.ArrayChunk, iIndex, num);
			return result;
		}
	}

	public void Remove(int startIndex, int count)
	{
		checked
		{
			if (count > SPChunkedArrayList<char>.ChunkSize - 1)
			{
				while (count > SPChunkedArrayList<char>.ChunkSize - 1)
				{
					RemoveShortString(startIndex, SPChunkedArrayList<char>.ChunkSize - 1);
					count -= SPChunkedArrayList<char>.ChunkSize - 1;
				}
			}
			RemoveShortString(startIndex, count);
		}
	}

	internal void RemoveShortString(int startIndex, int count)
	{
		if (startIndex >= base.Length || count == 0)
		{
			return;
		}
		checked
		{
			if (startIndex + count > base.Length)
			{
				count = base.Length - startIndex;
			}
			int num = SPChunkingUtililty.GetChunkIndex(startIndex, SPChunkedArray<char>.ChunkSizeBitShift);
			int iIndex = SPChunkingUtililty.GetOffsetInChunk(startIndex, SPChunkedArray<char>.ChunkSize);
			SPArrayChunk<char> sPArrayChunk = GetChunk(num);
			int count2 = count;
			while (num < base.NumberOfChunks)
			{
				SPArrayChunk<char> chunk = GetChunk(++num);
				count2 = RemoveFromChunk(sPArrayChunk, iIndex, count2, chunk);
				iIndex = 0;
				sPArrayChunk = chunk;
				if (sPArrayChunk == null)
				{
					break;
				}
			}
			SetLength(base.Length - count);
		}
	}

	internal static int RemoveFromChunk(SPArrayChunk<char> chunk, int iIndex, int count, SPArrayChunk<char> nextchunk)
	{
		if (iIndex >= chunk.Length)
		{
			return 0;
		}
		int count2 = 0;
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3;
			if (iIndex + count > chunk.Length)
			{
				num3 = chunk.ArrayChunk.Length - iIndex;
				num2 = iIndex + count - chunk.Length;
			}
			else
			{
				count2 = chunk.Length - iIndex - count;
				num3 = chunk.ArrayChunk.Length - chunk.Length + count;
			}
			VmemMoveCharsInArray(chunk.ArrayChunk, iIndex + count, iIndex, count2);
			if (nextchunk != null)
			{
				num = Math.Min(num3, nextchunk.Length - num2);
				if (num > 0)
				{
					Array.Copy(nextchunk.ArrayChunk, num2, chunk.ArrayChunk, chunk.ArrayChunk.Length - num3, num);
				}
			}
			if (num <= 0)
			{
				return num2;
			}
			return num2 + num;
		}
	}

	public unsafe void AppendUTF16String(IntPtr pData, int length)
	{
		if (!(pData == IntPtr.Zero) && length != 0)
		{
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			char* wz = (char*)(void*)pData;
			Append(wz, length);
		}
	}

	public unsafe int AppendHTMLText(string str, bool bPreserveSpaces)
	{
		fixed (char* pwzBuf = str)
		{
			if (bPreserveSpaces)
			{
				return AppendHTMLTextOpt(pwzBuf, str.Length);
			}
			return AppendHTMLTextOptNoPreserve(pwzBuf, str.Length);
		}
	}

	public unsafe int AppendHTMLTextOpt(string str)
	{
		fixed (char* pwzBuf = str)
		{
			return AppendHTMLTextOpt(pwzBuf, str.Length);
		}
	}

	public unsafe int AppendHTMLTextOpt(char* pwzBuf, int cchLen)
	{
		checked
		{
			_ = cchLen * 6;
			int length = base.Length;
			char* ptr = pwzBuf;
			bool flag = true;
			char c = *pwzBuf;
			while (cchLen-- != 0)
			{
				c = *pwzBuf;
				unchecked
				{
					if (c < '@' && rgcharMapPreserve[(uint)c] != null && (c != ' ' || (flag = flag && c == ' ' && ptr == pwzBuf) || (pwzBuf[1] == ' ' && cchLen > 0)))
					{
						fixed (char* wz = rgcharMapPreserve[(uint)c])
						{
							int cchLen2 = checked((int)(pwzBuf - ptr));
							Append(ptr, cchLen2);
							int length2 = rgcharMapPreserve[(uint)c].Length;
							Append(wz, length2);
							flag = flag || c == '\n';
							ptr = (pwzBuf = (char*)checked(unchecked((nuint)pwzBuf) + (nuint)2u));
						}
					}
					else
					{
						pwzBuf = (char*)checked(unchecked((nuint)pwzBuf) + (nuint)2u);
					}
				}
			}
			if (pwzBuf != ptr)
			{
				Append(ptr, (int)(pwzBuf - ptr));
			}
			return base.Length - length;
		}
	}

	public unsafe int AppendHTMLTextOptNoPreserve(string str)
	{
		fixed (char* pwzBuf = str)
		{
			return AppendHTMLTextOptNoPreserve(pwzBuf, str.Length);
		}
	}

	public unsafe int AppendHTMLTextOptNoPreserve(char* pwzBuf, int cchLen)
	{
		checked
		{
			_ = cchLen * 6;
			int length = base.Length;
			while (cchLen-- > 0)
			{
				char c = *pwzBuf;
				unchecked
				{
					if (c < '@' && rgcharMap[(uint)c] != null)
					{
						fixed (char* wz = rgcharMap[(uint)c])
						{
							int length2 = rgcharMap[(uint)c].Length;
							Append(wz, length2);
							pwzBuf = (char*)checked(unchecked((nuint)pwzBuf) + (nuint)2u);
						}
					}
					else
					{
						Append(*checked(pwzBuf++));
					}
				}
			}
			return base.Length - length;
		}
	}

	public void AppendXmlNameEncode(string valueToEncode)
	{
		if (valueToEncode == null || valueToEncode.Length == 0)
		{
			return;
		}
		int length = valueToEncode.Length;
		int num = 0;
		int num2 = 0;
		checked
		{
			for (int i = 0; i < length; i++)
			{
				char c = valueToEncode[i];
				if (IsAsciiLetter(c) || IsAsciiDigit(c) || (c == '_' && !IsXmlEscapeSequence(valueToEncode, i)) || c == '-' || c == '.')
				{
					num2++;
					continue;
				}
				if (num2 > 0)
				{
					Append(valueToEncode, num, num2);
					num2 = 0;
				}
				num = i + 1;
				Append("_x");
				int num3 = c;
				if (num3 < 4096)
				{
					Append('0');
				}
				if (num3 < 256)
				{
					Append('0');
				}
				if (num3 < 16)
				{
					Append('0');
				}
				AppendBase16(num3);
				Append("_");
			}
			if (num < length)
			{
				Append(valueToEncode, num, length - num);
			}
		}
	}

	public int IndexOf(string value)
	{
		return IndexOf(value, 0);
	}

	public int IndexOf(string value, int index)
	{
		int chunkIndex = SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<char>.ChunkSizeBitShift);
		int offsetInChunk = SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<char>.ChunkSize);
		return IndexOf(value, chunkIndex, offsetInChunk);
	}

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
		checked
		{
			if (value.Length + ixRow * SPChunkedArrayList<char>.ChunkSize + ixCol > base.Length)
			{
				return -1;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (ixRow < base.NumberOfChunks)
			{
				SPArrayChunk<char> chunk = GetChunk(ixRow);
				fixed (char* ptr = value)
				{
					fixed (char* arrayChunk = chunk.ArrayChunk)
					{
						unchecked
						{
							char* ptr2 = (char*)checked(unchecked((nuint)arrayChunk) + unchecked((nuint)checked(unchecked((nint)ixCol) * (nint)2)));
							char* ptr3 = null;
							while (ixCol < chunk.Length && num3 < value.Length)
							{
								if (*ptr2 != *(ushort*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)num3) * (nint)2))))
								{
									if (num3 > 0)
									{
										num3 = 0;
										ixCol = num2;
										if (ixRow != num)
										{
											ixRow = num;
											ixCol = checked(ixCol + 1);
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
									num3 = checked(num3 + 1);
								}
								ixCol = checked(ixCol + 1);
								ptr2 = (char*)checked(unchecked((nuint)ptr2) + (nuint)2u);
							}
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
	}

	public int LastIndexOf(string value)
	{
		return LastIndexOf(value, checked(base.Length - 1));
	}

	public int LastIndexOf(string value, int index)
	{
		return LastIndexOf(value, SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<char>.ChunkSizeBitShift), SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<char>.ChunkSize));
	}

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
		checked
		{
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
				SPArrayChunk<char> chunk = GetChunk(ixRow);
				_ = chunk.Length - 1;
				fixed (char* ptr = value)
				{
					fixed (char* arrayChunk = chunk.ArrayChunk)
					{
						unchecked
						{
							char* ptr2 = (char*)checked(unchecked((nuint)arrayChunk) + unchecked((nuint)checked(unchecked((nint)ixCol) * (nint)2)));
							char* ptr3 = null;
							while (ixCol >= 0 && num4 >= 0)
							{
								if (*ptr2 != *(ushort*)checked(unchecked((nuint)ptr) + unchecked((nuint)checked(unchecked((nint)num4) * (nint)2))))
								{
									if (num4 < num)
									{
										num4 = num;
										ixCol = num3;
										if (ixRow != num2)
										{
											ixRow = num2;
											ixCol = checked(ixCol - 1);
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
									num4 = checked(num4 - 1);
								}
								ixCol = checked(ixCol - 1);
								ptr2 = (char*)checked(unchecked((nuint)ptr2) - (nuint)2u);
							}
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
	}

	internal XmlDocument CreateXmlDoc()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.None;
		using XmlReader reader = XmlReader.Create(new StringReader(ToString()), xmlReaderSettings);
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	internal void WriteValue(XmlWriter w)
	{
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			w.WriteValue(new string(chunk.ArrayChunk, 0, chunk.Length));
		}
	}

	internal void WriteString(XmlWriter w)
	{
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			w.WriteString(new string(chunk.ArrayChunk, 0, chunk.Length));
		}
	}

	internal void WriteRaw(XmlWriter w)
	{
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			w.WriteRaw(chunk.ArrayChunk, 0, chunk.Length);
		}
	}

	internal void WriteTo(TextWriter w)
	{
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			w.Write(chunk.ArrayChunk, 0, chunk.Length);
		}
	}

	internal void WriteTo(TextWriter w, int bufferPosition, int count)
	{
		if (bufferPosition > base.Length || bufferPosition < 0)
		{
			throw new ArgumentOutOfRangeException("bufferPosition");
		}
		checked
		{
			if (bufferPosition + count > base.Length || count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count != 0 && bufferPosition != base.Length && base.Length != 0)
			{
				int chunkIndex = SPChunkingUtililty.GetChunkIndex(bufferPosition, SPChunkedArray<char>.ChunkSizeBitShift);
				int offsetInChunk = SPChunkingUtililty.GetOffsetInChunk(bufferPosition, SPChunkedArray<char>.ChunkSize);
				SPArrayChunk<char> chunk = GetChunk(chunkIndex);
				int num = Math.Min(chunk.Length - offsetInChunk, count);
				w.Write(chunk.ArrayChunk, offsetInChunk, num);
				count -= num;
				chunkIndex++;
				int num2;
				for (num2 = SPChunkedArray<char>.GetNumberOfChunks(count); num2 > 1; num2--)
				{
					chunk = GetChunk(chunkIndex++);
					w.Write(chunk.ArrayChunk, 0, chunk.Length);
					count -= chunk.Length;
				}
				if (num2 > 0)
				{
					chunk = GetChunk(chunkIndex);
					num = Math.Min(chunk.Length, count);
					w.Write(chunk.ArrayChunk, 0, num);
				}
			}
		}
	}

	public Stream CreateUTF8ReadonlyStream()
	{
		return new UTF8ReadonlyStream(this);
	}

	internal SPBstrPtr ToSPBstrPtr()
	{
		SPBstrPtr sPBstrPtr = new SPBstrPtr(base.Length);
		for (int i = 0; i < base.NumberOfChunks; i = checked(i + 1))
		{
			SPArrayChunk<char> chunk = GetChunk(i);
			sPBstrPtr.AppendChars(chunk.ArrayChunk, chunk.Length);
		}
		sPBstrPtr.AppendInt16(0);
		return sPBstrPtr;
	}

	static SPChunkedStringBuffer()
	{
		string[] array = new string[64];
		array[34] = "&quot;";
		array[38] = "&amp;";
		array[39] = "&#39;";
		array[60] = "&lt;";
		array[62] = "&gt;";
		rgcharMap = array;
		string[] array2 = new string[64];
		array2[10] = "<br />";
		array2[13] = " ";
		array2[32] = "&#160;";
		array2[34] = "&quot;";
		array2[38] = "&amp;";
		array2[39] = "&#39;";
		array2[60] = "&lt;";
		array2[62] = "&gt;";
		rgcharMapPreserve = array2;
	}
}
