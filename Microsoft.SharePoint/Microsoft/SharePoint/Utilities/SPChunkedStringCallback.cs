using System;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020A7 RID: 8359
	internal class SPChunkedStringCallback : ISPDataCallback
	{
		// Token: 0x06014892 RID: 84114 RVA: 0x007F3CAB File Offset: 0x007F1EAB
		public SPChunkedStringCallback(SPChunkedStringBuffer buf)
		{
			if (buf == null)
			{
				throw new ArgumentNullException();
			}
			this.m_chunkedBuf = buf;
		}

		// Token: 0x06014893 RID: 84115 RVA: 0x007F3CC4 File Offset: 0x007F1EC4
		public void SetUTF8String(IntPtr pData, int nLength)
		{
			if (pData == IntPtr.Zero || nLength == 0)
			{
				return;
			}
			char[] array;
			int num = SPStringCallback.ConvertNativeUTF8String(pData, nLength, out array);
			if (num != 0 && array != null && array.Length >= num)
			{
				this.m_chunkedBuf.Append(array, 0, num);
			}
		}

		// Token: 0x06014894 RID: 84116 RVA: 0x007F3D07 File Offset: 0x007F1F07
		public void SetUTF16String(IntPtr pData, int nLength)
		{
			if (pData == IntPtr.Zero || nLength == 0)
			{
				return;
			}
			this.m_chunkedBuf.AppendUTF16String(pData, nLength);
		}

		// Token: 0x0400D69A RID: 54938
		private SPChunkedStringBuffer m_chunkedBuf;
	}
}
