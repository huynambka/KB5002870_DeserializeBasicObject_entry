using System;
using System.Text;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020A6 RID: 8358
	internal class SPStringCallback : ISPDataCallback
	{
		// Token: 0x0601488C RID: 84108 RVA: 0x007F3B9F File Offset: 0x007F1D9F
		public void SetUTF8String(IntPtr pData, int nLength)
		{
			if (pData == IntPtr.Zero || nLength == 0)
			{
				this.m_str = string.Empty;
				return;
			}
			this.m_str = SPStringCallback.ConvertNativeUTF8String(pData, nLength);
		}

		// Token: 0x0601488D RID: 84109 RVA: 0x007F3BCA File Offset: 0x007F1DCA
		public unsafe void SetUTF16String(IntPtr pData, int nLength)
		{
			if (pData == IntPtr.Zero || nLength == 0)
			{
				this.m_str = string.Empty;
				return;
			}
			this.m_str = new string((char*)(void*)pData, 0, nLength);
		}

		// Token: 0x0601488E RID: 84110 RVA: 0x007F3BFC File Offset: 0x007F1DFC
		internal static string ConvertNativeUTF8String(IntPtr pvData, int cchData)
		{
			char[] array;
			int num = SPStringCallback.ConvertNativeUTF8String(pvData, cchData, out array);
			if (num != 0 && array != null)
			{
				return new string(array, 0, num);
			}
			return string.Empty;
		}

		// Token: 0x0601488F RID: 84111 RVA: 0x007F3C28 File Offset: 0x007F1E28
		internal unsafe static int ConvertNativeUTF8String(IntPtr pvData, int cchData, out char[] rgchOutput)
		{
			if (pvData != IntPtr.Zero && cchData > 0)
			{
				byte* ptr = (byte*)(void*)pvData;
				UTF8Encoding utf8Encoding = (UTF8Encoding)Encoding.UTF8;
				int maxCharCount = utf8Encoding.GetMaxCharCount(cchData);
				rgchOutput = new char[maxCharCount];
				fixed (char* ptr2 = rgchOutput)
				{
					return utf8Encoding.GetChars(ptr, cchData, ptr2, maxCharCount);
				}
			}
			rgchOutput = null;
			return 0;
		}

		// Token: 0x1700626B RID: 25195
		// (get) Token: 0x06014890 RID: 84112 RVA: 0x007F3C9B File Offset: 0x007F1E9B
		public string StringResult
		{
			get
			{
				return this.m_str;
			}
		}

		// Token: 0x0400D699 RID: 54937
		private string m_str;
	}
}
