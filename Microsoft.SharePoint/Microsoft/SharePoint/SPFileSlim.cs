using System;
using System.IO;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x02001448 RID: 5192
	internal class SPFileSlim
	{
		// Token: 0x17003FA9 RID: 16297
		// (get) Token: 0x0600D168 RID: 53608 RVA: 0x005350B5 File Offset: 0x005332B5
		internal string DatabaseName
		{
			get
			{
				return this.m_databaseName;
			}
		}

		// Token: 0x17003FAA RID: 16298
		// (get) Token: 0x0600D169 RID: 53609 RVA: 0x005350BD File Offset: 0x005332BD
		internal Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
		}

		// Token: 0x17003FAB RID: 16299
		// (get) Token: 0x0600D16A RID: 53610 RVA: 0x005350C5 File Offset: 0x005332C5
		internal Guid DocId
		{
			get
			{
				return this.m_docId;
			}
		}

		// Token: 0x17003FAC RID: 16300
		// (get) Token: 0x0600D16B RID: 53611 RVA: 0x005350CD File Offset: 0x005332CD
		internal SPFileLevel Level
		{
			get
			{
				return this.m_level;
			}
		}

		// Token: 0x17003FAD RID: 16301
		// (get) Token: 0x0600D16C RID: 53612 RVA: 0x005350D5 File Offset: 0x005332D5
		internal int HistVersion
		{
			get
			{
				return this.m_histVer;
			}
		}

		// Token: 0x17003FAE RID: 16302
		// (get) Token: 0x0600D16D RID: 53613 RVA: 0x005350DD File Offset: 0x005332DD
		[PoundPercentUnsafe(ID = "777b5f11-a87f-4d10-b575-ac01ded2de6e", AlternateNotImplemented = true)]
		internal string ServerRelativeUrl
		{
			get
			{
				return this.m_fileUrl;
			}
		}

		// Token: 0x0600D16E RID: 53614 RVA: 0x005350E5 File Offset: 0x005332E5
		internal SPFileSlim(string databaseName, Guid siteId, Guid docId, string fileUrl, SPFileLevel level, int histVersion)
		{
			this.m_databaseName = databaseName;
			this.m_siteId = siteId;
			this.m_docId = docId;
			this.m_fileUrl = fileUrl;
			this.m_level = level;
			this.m_histVer = histVersion;
		}

		// Token: 0x0600D16F RID: 53615 RVA: 0x0053511C File Offset: 0x0053331C
		public Stream OpenBinaryStream(OpenBinaryFlags options)
		{
			SPVirusCheckStatus spvirusCheckStatus;
			string text;
			return SPFile.GetAnyFileStream(this.m_siteId, this.m_fileUrl, this.m_docId, (byte)this.m_level, this.m_histVer, options, false, out spvirusCheckStatus, out text);
		}

		// Token: 0x04008572 RID: 34162
		private Guid m_siteId;

		// Token: 0x04008573 RID: 34163
		private Guid m_docId;

		// Token: 0x04008574 RID: 34164
		private string m_fileUrl;

		// Token: 0x04008575 RID: 34165
		private SPFileLevel m_level;

		// Token: 0x04008576 RID: 34166
		private int m_histVer;

		// Token: 0x04008577 RID: 34167
		private string m_databaseName;
	}
}
