using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001244 RID: 4676
	internal sealed class CachedSenderInformation
	{
		// Token: 0x0600B94B RID: 47435 RVA: 0x004B541E File Offset: 0x004B361E
		internal CachedSenderInformation()
		{
		}

		// Token: 0x0600B94C RID: 47436 RVA: 0x004B5426 File Offset: 0x004B3626
		internal void CacheSenderInfo(string fullName, string pictureUrl)
		{
			this.senderFullName = fullName;
			this.senderPictureUrl = pictureUrl;
			this.senderInfoCached = true;
		}

		// Token: 0x17003770 RID: 14192
		// (get) Token: 0x0600B94D RID: 47437 RVA: 0x004B543D File Offset: 0x004B363D
		internal bool SenderInfoCached
		{
			get
			{
				return this.senderInfoCached;
			}
		}

		// Token: 0x17003771 RID: 14193
		// (get) Token: 0x0600B94E RID: 47438 RVA: 0x004B5445 File Offset: 0x004B3645
		internal string SenderFullName
		{
			get
			{
				return this.senderFullName;
			}
		}

		// Token: 0x17003772 RID: 14194
		// (get) Token: 0x0600B94F RID: 47439 RVA: 0x004B544D File Offset: 0x004B364D
		internal string SenderPictureUrl
		{
			get
			{
				return this.senderPictureUrl;
			}
		}

		// Token: 0x04006D8F RID: 28047
		private string senderFullName;

		// Token: 0x04006D90 RID: 28048
		private string senderPictureUrl;

		// Token: 0x04006D91 RID: 28049
		private bool senderInfoCached;
	}
}
