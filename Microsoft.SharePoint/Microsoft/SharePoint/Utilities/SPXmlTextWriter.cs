using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020DF RID: 8415
	internal class SPXmlTextWriter : XmlTextWriter
	{
		// Token: 0x06014A48 RID: 84552 RVA: 0x007FCCCB File Offset: 0x007FAECB
		public SPXmlTextWriter(SPTextWriter tw)
			: base(tw)
		{
			this.m_tw = tw;
		}

		// Token: 0x06014A49 RID: 84553 RVA: 0x007FCCDB File Offset: 0x007FAEDB
		public SPXmlTextWriter(SPChunkedStringBuffer buf)
			: this(new SPTextWriter(buf, CultureInfo.InvariantCulture))
		{
			this.m_createdWriter = true;
		}

		// Token: 0x06014A4A RID: 84554 RVA: 0x007FCCF5 File Offset: 0x007FAEF5
		protected override void Dispose(bool disposing)
		{
			if (this.m_disposed)
			{
				return;
			}
			if (disposing)
			{
				if (this.m_tw != null && this.m_createdWriter)
				{
					this.m_tw.Dispose();
				}
				this.m_tw = null;
				this.m_disposed = true;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06014A4B RID: 84555 RVA: 0x007FCD33 File Offset: 0x007FAF33
		public void WriteRawUtf16String(IntPtr pData, int nLength)
		{
			this.m_tw.WriteUtf16String(pData, nLength);
		}

		// Token: 0x170062C5 RID: 25285
		// (get) Token: 0x06014A4C RID: 84556 RVA: 0x007FCD42 File Offset: 0x007FAF42
		internal SPChunkedStringBuffer Buffer
		{
			get
			{
				return this.m_tw.Buffer;
			}
		}

		// Token: 0x0400D765 RID: 55141
		private SPTextWriter m_tw;

		// Token: 0x0400D766 RID: 55142
		private bool m_createdWriter;

		// Token: 0x0400D767 RID: 55143
		private bool m_disposed;
	}
}
