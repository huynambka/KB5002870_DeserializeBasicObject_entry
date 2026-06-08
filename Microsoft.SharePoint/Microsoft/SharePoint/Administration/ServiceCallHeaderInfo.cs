using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B52 RID: 2898
	[Serializable]
	public abstract class ServiceCallHeaderInfo
	{
		// Token: 0x17002406 RID: 9222
		// (get) Token: 0x06007BDE RID: 31710 RVA: 0x0038E3DC File Offset: 0x0038C5DC
		internal virtual Guid CorrelationId
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17002407 RID: 9223
		// (get) Token: 0x06007BDF RID: 31711 RVA: 0x0038E3E3 File Offset: 0x0038C5E3
		internal virtual string CorrelationVector
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17002408 RID: 9224
		// (get) Token: 0x06007BE0 RID: 31712 RVA: 0x0038E3EA File Offset: 0x0038C5EA
		internal virtual int ULSTraceOverrideLevel
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17002409 RID: 9225
		// (get) Token: 0x06007BE1 RID: 31713 RVA: 0x0038E3ED File Offset: 0x0038C5ED
		internal virtual bool DeveloperDashboardIsEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700240A RID: 9226
		// (get) Token: 0x06007BE2 RID: 31714 RVA: 0x0038E3F0 File Offset: 0x0038C5F0
		internal virtual long ScopeId
		{
			get
			{
				return -1L;
			}
		}
	}
}
