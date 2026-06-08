using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000903 RID: 2307
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHtmlTransformSettings : SPAutoSerializingObject
	{
		// Token: 0x17001AD5 RID: 6869
		// (get) Token: 0x06005FD1 RID: 24529 RVA: 0x002D8D09 File Offset: 0x002D6F09
		// (set) Token: 0x06005FD2 RID: 24530 RVA: 0x002D8D11 File Offset: 0x002D6F11
		public bool Enabled
		{
			get
			{
				return this.m_Enabled;
			}
			set
			{
				this.m_Enabled = value;
			}
		}

		// Token: 0x17001AD6 RID: 6870
		// (get) Token: 0x06005FD3 RID: 24531 RVA: 0x002D8D1A File Offset: 0x002D6F1A
		// (set) Token: 0x06005FD4 RID: 24532 RVA: 0x002D8D22 File Offset: 0x002D6F22
		public string ServerLocation
		{
			get
			{
				return this.m_ServerLocation;
			}
			set
			{
				this.m_ServerLocation = value;
			}
		}

		// Token: 0x17001AD7 RID: 6871
		// (get) Token: 0x06005FD5 RID: 24533 RVA: 0x002D8D2B File Offset: 0x002D6F2B
		// (set) Token: 0x06005FD6 RID: 24534 RVA: 0x002D8D33 File Offset: 0x002D6F33
		public int MaximumCacheSize
		{
			get
			{
				return this.m_MaximumCacheSize;
			}
			set
			{
				this.m_MaximumCacheSize = value;
			}
		}

		// Token: 0x17001AD8 RID: 6872
		// (get) Token: 0x06005FD7 RID: 24535 RVA: 0x002D8D3C File Offset: 0x002D6F3C
		// (set) Token: 0x06005FD8 RID: 24536 RVA: 0x002D8D44 File Offset: 0x002D6F44
		public int MaximumFileSize
		{
			get
			{
				return this.m_MaximumFileSize;
			}
			set
			{
				this.m_MaximumFileSize = value;
			}
		}

		// Token: 0x17001AD9 RID: 6873
		// (get) Token: 0x06005FD9 RID: 24537 RVA: 0x002D8D4D File Offset: 0x002D6F4D
		// (set) Token: 0x06005FDA RID: 24538 RVA: 0x002D8D5C File Offset: 0x002D6F5C
		public TimeSpan Timeout
		{
			get
			{
				return new TimeSpan(0, 0, this.m_Timeout);
			}
			set
			{
				this.m_Timeout = (int)value.TotalSeconds;
			}
		}

		// Token: 0x04003982 RID: 14722
		[Persisted]
		private bool m_Enabled;

		// Token: 0x04003983 RID: 14723
		[Persisted]
		private string m_ServerLocation = string.Empty;

		// Token: 0x04003984 RID: 14724
		[Persisted]
		private int m_MaximumCacheSize;

		// Token: 0x04003985 RID: 14725
		[Persisted]
		private int m_MaximumFileSize;

		// Token: 0x04003986 RID: 14726
		[Persisted]
		private int m_Timeout = 300;
	}
}
