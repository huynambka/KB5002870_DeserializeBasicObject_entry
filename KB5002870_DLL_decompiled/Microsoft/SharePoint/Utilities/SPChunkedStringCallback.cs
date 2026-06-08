using System;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class SPChunkedStringCallback : ISPDataCallback
{
	private SPChunkedStringBuffer m_chunkedBuf;

	public SPChunkedStringCallback(SPChunkedStringBuffer buf)
	{
		if (buf == null)
		{
			throw new ArgumentNullException();
		}
		m_chunkedBuf = buf;
	}

	public void SetUTF8String(IntPtr pData, int nLength)
	{
		if (!(pData == IntPtr.Zero) && nLength != 0)
		{
			char[] rgchOutput;
			int num = SPStringCallback.ConvertNativeUTF8String(pData, nLength, out rgchOutput);
			if (num != 0 && rgchOutput != null && rgchOutput.Length >= num)
			{
				m_chunkedBuf.Append(rgchOutput, 0, num);
			}
		}
	}

	public void SetUTF16String(IntPtr pData, int nLength)
	{
		if (!(pData == IntPtr.Zero) && nLength != 0)
		{
			m_chunkedBuf.AppendUTF16String(pData, nLength);
		}
	}
}
