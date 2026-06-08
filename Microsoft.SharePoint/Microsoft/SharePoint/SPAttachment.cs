using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200129A RID: 4762
	internal class SPAttachment
	{
		// Token: 0x0600BCA2 RID: 48290 RVA: 0x004C7F17 File Offset: 0x004C6117
		internal SPAttachment(byte[] byteROWID, SPResourcePath FileName, byte[] data)
		{
			if (byteROWID == null)
			{
				this.m_guidROWID = Guid.Empty;
			}
			else
			{
				this.m_guidROWID = new Guid(byteROWID);
			}
			this.m_strFileName = FileName;
			this.m_data = data;
		}

		// Token: 0x1700386C RID: 14444
		// (get) Token: 0x0600BCA3 RID: 48291 RVA: 0x004C7F49 File Offset: 0x004C6149
		internal SPResourcePath FileName
		{
			get
			{
				return this.m_strFileName;
			}
		}

		// Token: 0x1700386D RID: 14445
		// (get) Token: 0x0600BCA4 RID: 48292 RVA: 0x004C7F51 File Offset: 0x004C6151
		internal Guid ROWID
		{
			get
			{
				return this.m_guidROWID;
			}
		}

		// Token: 0x1700386E RID: 14446
		// (get) Token: 0x0600BCA5 RID: 48293 RVA: 0x004C7F59 File Offset: 0x004C6159
		internal byte[] Data
		{
			get
			{
				return this.m_data;
			}
		}

		// Token: 0x04006F4C RID: 28492
		internal const string ATTACHMENTS_FOLDERNAME = "Attachments";

		// Token: 0x04006F4D RID: 28493
		private Guid m_guidROWID;

		// Token: 0x04006F4E RID: 28494
		private SPResourcePath m_strFileName;

		// Token: 0x04006F4F RID: 28495
		private byte[] m_data;
	}
}
