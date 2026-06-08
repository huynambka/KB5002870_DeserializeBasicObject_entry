using System;
using System.Text;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class SPStringCallback : ISPDataCallback
{
	private string m_str;

	public string StringResult => m_str;

	public void SetUTF8String(IntPtr pData, int nLength)
	{
		if (pData == IntPtr.Zero || nLength == 0)
		{
			m_str = string.Empty;
		}
		else
		{
			m_str = ConvertNativeUTF8String(pData, nLength);
		}
	}

	public unsafe void SetUTF16String(IntPtr pData, int nLength)
	{
		if (pData == IntPtr.Zero || nLength == 0)
		{
			m_str = string.Empty;
		}
		else
		{
			m_str = new string((char*)(void*)pData, 0, nLength);
		}
	}

	internal static string ConvertNativeUTF8String(IntPtr pvData, int cchData)
	{
		char[] rgchOutput;
		int num = ConvertNativeUTF8String(pvData, cchData, out rgchOutput);
		if (num != 0 && rgchOutput != null)
		{
			return new string(rgchOutput, 0, num);
		}
		return string.Empty;
	}

	internal unsafe static int ConvertNativeUTF8String(IntPtr pvData, int cchData, out char[] rgchOutput)
	{
		if (pvData != IntPtr.Zero && cchData > 0)
		{
			byte* bytes = (byte*)(void*)pvData;
			UTF8Encoding uTF8Encoding = (UTF8Encoding)Encoding.UTF8;
			int maxCharCount = uTF8Encoding.GetMaxCharCount(cchData);
			rgchOutput = new char[maxCharCount];
			fixed (char* chars = rgchOutput)
			{
				return uTF8Encoding.GetChars(bytes, cchData, chars, maxCharCount);
			}
		}
		rgchOutput = null;
		return 0;
	}
}
