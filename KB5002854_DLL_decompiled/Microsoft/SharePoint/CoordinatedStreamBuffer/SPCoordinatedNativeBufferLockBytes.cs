using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedNativeBufferLockBytes : SPCoordinatedLockBytesBase, ILockBytes, IClose
{
	private SPCoordinatedNativeBufferStream m_cnbs;

	internal SPCoordinatedNativeBufferLockBytes(SPCoordinatedNativeBufferStream cnbs)
		: base(cnbs)
	{
		m_cnbs = cnbs;
	}

	internal unsafe override void ReadAtInternal(long offset, byte* data, uint cb, out uint cbRead)
	{
		int num = (int)((cb > int.MaxValue) ? int.MaxValue : cb);
		if (offset > m_cnbs.Length || offset > int.MaxValue)
		{
			cbRead = 0u;
			return;
		}
		if (offset + num > m_cnbs.Length)
		{
			num = (int)(m_cnbs.Length - offset);
		}
		MemoryStream memoryStream = m_cnbs.MemoryStream;
		if (memoryStream == null)
		{
			byte* bytes = m_cnbs.Bytes;
			SPChunkedStringBuffer.Vmemcpy(data, bytes + offset, num);
		}
		else
		{
			byte[] buffer = memoryStream.GetBuffer();
			Marshal.Copy(buffer, (int)offset, (IntPtr)data, num);
		}
		cbRead = (uint)num;
	}

	internal unsafe override void WriteAtInternal(long offset, byte* data, uint cb, out uint cbWritten)
	{
		if (offset > int.MaxValue)
		{
			throw SPUtility.GetStandardArgumentException("offset");
		}
		if (offset + cb > int.MaxValue)
		{
			throw SPUtility.GetStandardArgumentException("cb");
		}
		MemoryStream memoryStream = m_cnbs.EnsureMemoryStream();
		if (offset + cb > memoryStream.Length)
		{
			SetSize(offset + cb);
		}
		byte[] buffer = memoryStream.GetBuffer();
		Marshal.Copy((IntPtr)data, buffer, (int)offset, (int)cb);
		cbWritten = cb;
	}
}
