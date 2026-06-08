using System;
using System.Xml;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020DE RID: 8414
	internal class SPXmlTextReader : XmlTextReader
	{
		// Token: 0x06014A45 RID: 84549 RVA: 0x007FCC5A File Offset: 0x007FAE5A
		public SPXmlTextReader(SPTextReader tr)
			: base(tr)
		{
			base.DtdProcessing = DtdProcessing.Prohibit;
			this.m_tr = tr;
		}

		// Token: 0x06014A46 RID: 84550 RVA: 0x007FCC71 File Offset: 0x007FAE71
		public SPXmlTextReader(SPChunkedStringBuffer buf)
			: this(new SPTextReader(buf))
		{
			base.DtdProcessing = DtdProcessing.Prohibit;
			this.m_createdReader = true;
		}

		// Token: 0x06014A47 RID: 84551 RVA: 0x007FCC8D File Offset: 0x007FAE8D
		protected override void Dispose(bool disposing)
		{
			if (this.m_disposed)
			{
				return;
			}
			if (disposing)
			{
				if (this.m_tr != null && this.m_createdReader)
				{
					this.m_tr.Dispose();
				}
				this.m_tr = null;
				this.m_disposed = true;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0400D762 RID: 55138
		private SPTextReader m_tr;

		// Token: 0x0400D763 RID: 55139
		private bool m_createdReader;

		// Token: 0x0400D764 RID: 55140
		private bool m_disposed;
	}
}
