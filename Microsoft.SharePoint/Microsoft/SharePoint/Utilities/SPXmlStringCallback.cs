using System;
using System.Xml;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020A8 RID: 8360
	internal class SPXmlStringCallback : ISPDataCallback
	{
		// Token: 0x06014895 RID: 84117 RVA: 0x007F3D27 File Offset: 0x007F1F27
		public SPXmlStringCallback(XmlTextWriter xtw)
		{
			if (xtw == null)
			{
				throw new ArgumentNullException();
			}
			this.m_xtw = xtw;
		}

		// Token: 0x06014896 RID: 84118 RVA: 0x007F3D40 File Offset: 0x007F1F40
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
				this.m_xtw.WriteRaw(array, 0, num);
			}
		}

		// Token: 0x06014897 RID: 84119 RVA: 0x007F3D84 File Offset: 0x007F1F84
		public void SetUTF16String(IntPtr pData, int nLength)
		{
			if (pData == IntPtr.Zero || nLength == 0)
			{
				return;
			}
			SPXmlTextWriter spxmlTextWriter = this.m_xtw as SPXmlTextWriter;
			if (spxmlTextWriter != null)
			{
				spxmlTextWriter.WriteRawUtf16String(pData, nLength);
				return;
			}
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer(nLength);
			spchunkedStringBuffer.AppendUTF16String(pData, nLength);
			foreach (SPArrayChunk<char> sparrayChunk in spchunkedStringBuffer.Chunks)
			{
				this.m_xtw.WriteRaw(sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
			}
		}

		// Token: 0x0400D69B RID: 54939
		private XmlTextWriter m_xtw;
	}
}
