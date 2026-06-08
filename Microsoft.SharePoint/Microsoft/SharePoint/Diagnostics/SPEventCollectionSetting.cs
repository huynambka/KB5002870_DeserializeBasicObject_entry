using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001995 RID: 6549
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPEventCollectionSetting : SPAutoSerializingObject
	{
		// Token: 0x1700523A RID: 21050
		// (get) Token: 0x060108E1 RID: 67809 RVA: 0x0065A9C9 File Offset: 0x00658BC9
		// (set) Token: 0x060108E2 RID: 67810 RVA: 0x0065A9D1 File Offset: 0x00658BD1
		public Guid ProviderId
		{
			get
			{
				return this.m_ProviderId;
			}
			set
			{
				this.m_ProviderId = value;
			}
		}

		// Token: 0x1700523B RID: 21051
		// (get) Token: 0x060108E3 RID: 67811 RVA: 0x0065A9DA File Offset: 0x00658BDA
		// (set) Token: 0x060108E4 RID: 67812 RVA: 0x0065A9E2 File Offset: 0x00658BE2
		public ulong MatchAnyKeywords
		{
			get
			{
				return this.m_MatchAnyKeywords;
			}
			set
			{
				this.m_MatchAnyKeywords = value;
			}
		}

		// Token: 0x1700523C RID: 21052
		// (get) Token: 0x060108E5 RID: 67813 RVA: 0x0065A9EB File Offset: 0x00658BEB
		// (set) Token: 0x060108E6 RID: 67814 RVA: 0x0065A9F3 File Offset: 0x00658BF3
		public byte Level
		{
			get
			{
				return this.m_Level;
			}
			set
			{
				this.m_Level = value;
			}
		}

		// Token: 0x1700523D RID: 21053
		// (get) Token: 0x060108E7 RID: 67815 RVA: 0x0065A9FC File Offset: 0x00658BFC
		// (set) Token: 0x060108E8 RID: 67816 RVA: 0x0065AA04 File Offset: 0x00658C04
		public bool IsEnabled
		{
			get
			{
				return this.m_IsEnabled;
			}
			set
			{
				this.m_IsEnabled = value;
			}
		}

		// Token: 0x060108E9 RID: 67817 RVA: 0x0065AA0D File Offset: 0x00658C0D
		public SPEventCollectionSetting(Guid providerId, ulong matchAnyKeywords, byte level, bool isEnabled)
		{
			this.m_ProviderId = providerId;
			this.m_MatchAnyKeywords = matchAnyKeywords;
			this.m_Level = level;
			this.m_IsEnabled = isEnabled;
		}

		// Token: 0x060108EA RID: 67818 RVA: 0x0065AA32 File Offset: 0x00658C32
		public SPEventCollectionSetting()
		{
		}

		// Token: 0x0400A928 RID: 43304
		[Persisted]
		private Guid m_ProviderId;

		// Token: 0x0400A929 RID: 43305
		[Persisted]
		private ulong m_MatchAnyKeywords;

		// Token: 0x0400A92A RID: 43306
		[Persisted]
		private byte m_Level;

		// Token: 0x0400A92B RID: 43307
		[Persisted]
		private bool m_IsEnabled;
	}
}
