using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x02001FF7 RID: 8183
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class RssEnclosure
	{
		// Token: 0x17006120 RID: 24864
		// (get) Token: 0x06014307 RID: 82695 RVA: 0x007D02A0 File Offset: 0x007CE4A0
		// (set) Token: 0x06014308 RID: 82696 RVA: 0x007D02A8 File Offset: 0x007CE4A8
		public string Url
		{
			get
			{
				return this.m_Url;
			}
			set
			{
				this.m_Url = value;
			}
		}

		// Token: 0x17006121 RID: 24865
		// (get) Token: 0x06014309 RID: 82697 RVA: 0x007D02B1 File Offset: 0x007CE4B1
		// (set) Token: 0x0601430A RID: 82698 RVA: 0x007D02B9 File Offset: 0x007CE4B9
		public int Length
		{
			get
			{
				return this.m_Length;
			}
			set
			{
				this.m_Length = value;
			}
		}

		// Token: 0x17006122 RID: 24866
		// (get) Token: 0x0601430B RID: 82699 RVA: 0x007D02C2 File Offset: 0x007CE4C2
		// (set) Token: 0x0601430C RID: 82700 RVA: 0x007D02CA File Offset: 0x007CE4CA
		public string Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x0400D396 RID: 54166
		private string m_Url = "";

		// Token: 0x0400D397 RID: 54167
		private int m_Length = -1;

		// Token: 0x0400D398 RID: 54168
		private string m_Type = "";
	}
}
