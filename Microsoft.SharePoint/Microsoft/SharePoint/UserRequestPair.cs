using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011BA RID: 4538
	internal sealed class UserRequestPair
	{
		// Token: 0x0600B5BA RID: 46522 RVA: 0x0048FAC4 File Offset: 0x0048DCC4
		internal UserRequestPair(SPUser user, SPListItem request)
		{
			this.user = user;
			this.request = request;
		}

		// Token: 0x170036CE RID: 14030
		// (get) Token: 0x0600B5BB RID: 46523 RVA: 0x0048FADA File Offset: 0x0048DCDA
		// (set) Token: 0x0600B5BC RID: 46524 RVA: 0x0048FAE2 File Offset: 0x0048DCE2
		internal SPUser User
		{
			get
			{
				return this.user;
			}
			set
			{
				this.user = value;
			}
		}

		// Token: 0x170036CF RID: 14031
		// (get) Token: 0x0600B5BD RID: 46525 RVA: 0x0048FAEB File Offset: 0x0048DCEB
		// (set) Token: 0x0600B5BE RID: 46526 RVA: 0x0048FAF3 File Offset: 0x0048DCF3
		internal SPListItem Request
		{
			get
			{
				return this.request;
			}
			set
			{
				this.request = value;
			}
		}

		// Token: 0x04006A92 RID: 27282
		private SPUser user;

		// Token: 0x04006A93 RID: 27283
		private SPListItem request;
	}
}
