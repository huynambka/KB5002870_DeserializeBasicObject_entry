using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal class SPChunkedCharArray : SPChunkedArray<char>
{
	public SPChunkedCharArray(long size)
		: base(size)
	{
	}

	public SPChunkedCharArray(char[] chars)
		: this(chars.Length)
	{
		SPChunkedArray<char>.Copy(chars, 0, this, 0, chars.Length);
	}

	public SPChunkedCharArray(string s)
		: this(s.Length)
	{
		int num = 0;
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			s.CopyTo(num, chunk.ArrayChunk, 0, chunk.Length);
			num += chunk.Length;
		}
	}

	public SPChunkedCharArray(IntPtr pData, int length)
		: this(length)
	{
		SetUTF16String(pData, length);
	}

	public void WriteTo(TextWriter writer)
	{
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			writer.Write(chunk.ArrayChunk, 0, chunk.Length);
		}
	}

	public void AppendTo(StringBuilder sb)
	{
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			sb.Append(chunk.ArrayChunk, 0, chunk.Length);
		}
	}

	public override string ToString()
	{
		if (base.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(base.Length);
		AppendTo(stringBuilder);
		return stringBuilder.ToString();
	}

	private unsafe void SetUTF16String(IntPtr pData, int nLength)
	{
		char* ptr = (char*)(void*)pData;
		int num = 0;
		foreach (SPArrayChunk<char> chunk in base.Chunks)
		{
			Marshal.Copy((IntPtr)ptr, chunk.ArrayChunk, 0, chunk.Length);
			ptr += chunk.Length;
			num += chunk.Length;
		}
	}
}
