using System;
using System.Xml;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class SPXmlStringCallback : ISPDataCallback
{
	private XmlTextWriter m_xtw;

	public SPXmlStringCallback(XmlTextWriter xtw)
	{
		if (xtw == null)
		{
			throw new ArgumentNullException();
		}
		m_xtw = xtw;
	}

	public void SetUTF8String(IntPtr pData, int nLength)
	{
		if (!(pData == IntPtr.Zero) && nLength != 0)
		{
			char[] rgchOutput;
			int num = SPStringCallback.ConvertNativeUTF8String(pData, nLength, out rgchOutput);
			if (num != 0 && rgchOutput != null && rgchOutput.Length >= num)
			{
				m_xtw.WriteRaw(rgchOutput, 0, num);
			}
		}
	}

	public void SetUTF16String(IntPtr pData, int nLength)
	{
		if (pData == IntPtr.Zero || nLength == 0)
		{
			return;
		}
		if (m_xtw is SPXmlTextWriter sPXmlTextWriter)
		{
			sPXmlTextWriter.WriteRawUtf16String(pData, nLength);
			return;
		}
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer(nLength);
		sPChunkedStringBuffer.AppendUTF16String(pData, nLength);
		foreach (SPArrayChunk<char> chunk in sPChunkedStringBuffer.Chunks)
		{
			m_xtw.WriteRaw(chunk.ArrayChunk, 0, chunk.Length);
		}
	}
}
