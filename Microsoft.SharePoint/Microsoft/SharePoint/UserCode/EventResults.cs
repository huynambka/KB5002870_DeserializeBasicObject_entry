using System;
using System.Collections;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F58 RID: 8024
	[Serializable]
	internal class EventResults
	{
		// Token: 0x17005FBB RID: 24507
		// (get) Token: 0x06013D8F RID: 81295 RVA: 0x007B0F35 File Offset: 0x007AF135
		// (set) Token: 0x06013D90 RID: 81296 RVA: 0x007B0F3D File Offset: 0x007AF13D
		public SPEventReceiverStatus Status
		{
			get
			{
				return this.status;
			}
			set
			{
				this.status = value;
			}
		}

		// Token: 0x17005FBC RID: 24508
		// (get) Token: 0x06013D91 RID: 81297 RVA: 0x007B0F46 File Offset: 0x007AF146
		// (set) Token: 0x06013D92 RID: 81298 RVA: 0x007B0F4E File Offset: 0x007AF14E
		public Hashtable ChangedProperties
		{
			get
			{
				return this.changedProperties;
			}
			set
			{
				this.changedProperties = value;
			}
		}

		// Token: 0x17005FBD RID: 24509
		// (get) Token: 0x06013D93 RID: 81299 RVA: 0x007B0F57 File Offset: 0x007AF157
		// (set) Token: 0x06013D94 RID: 81300 RVA: 0x007B0F5F File Offset: 0x007AF15F
		public string ErrorMessage
		{
			get
			{
				return this.errorMessage;
			}
			set
			{
				this.errorMessage = value;
			}
		}

		// Token: 0x17005FBE RID: 24510
		// (get) Token: 0x06013D95 RID: 81301 RVA: 0x007B0F68 File Offset: 0x007AF168
		// (set) Token: 0x06013D96 RID: 81302 RVA: 0x007B0F70 File Offset: 0x007AF170
		public string RedirectUrl
		{
			get
			{
				return this.redirectUrl;
			}
			set
			{
				this.redirectUrl = value;
			}
		}

		// Token: 0x06013D97 RID: 81303 RVA: 0x007B0F79 File Offset: 0x007AF179
		public EventResults(SPEventReceiverStatus status)
			: this(status, null)
		{
		}

		// Token: 0x06013D98 RID: 81304 RVA: 0x007B0F83 File Offset: 0x007AF183
		public EventResults(SPEventReceiverStatus status, Hashtable changedProperties)
		{
			this.status = status;
			this.changedProperties = changedProperties;
		}

		// Token: 0x0400CFA6 RID: 53158
		private SPEventReceiverStatus status;

		// Token: 0x0400CFA7 RID: 53159
		private Hashtable changedProperties;

		// Token: 0x0400CFA8 RID: 53160
		private string errorMessage;

		// Token: 0x0400CFA9 RID: 53161
		private string redirectUrl;
	}
}
