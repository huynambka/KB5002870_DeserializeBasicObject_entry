using System;

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x02001FF8 RID: 8184
	[Serializable]
	internal class RssGuid
	{
		// Token: 0x17006123 RID: 24867
		// (get) Token: 0x0601430E RID: 82702 RVA: 0x007D02ED File Offset: 0x007CE4ED
		// (set) Token: 0x0601430F RID: 82703 RVA: 0x007D02F5 File Offset: 0x007CE4F5
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17006124 RID: 24868
		// (get) Token: 0x06014310 RID: 82704 RVA: 0x007D02FE File Offset: 0x007CE4FE
		// (set) Token: 0x06014311 RID: 82705 RVA: 0x007D0306 File Offset: 0x007CE506
		public bool IsPermaLink
		{
			get
			{
				return this.m_IsPermaLink;
			}
			set
			{
				this.m_IsPermaLink = value;
			}
		}

		// Token: 0x0400D399 RID: 54169
		private string m_Name = string.Empty;

		// Token: 0x0400D39A RID: 54170
		private bool m_IsPermaLink = true;
	}
}
