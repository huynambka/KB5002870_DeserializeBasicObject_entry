using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003498 RID: 13464
	internal abstract class BaseFeatureChecker : RestrictedFeatureChecker
	{
		// Token: 0x0601F66D RID: 128621
		public abstract bool IsFeatureActive(SPList list, SyncClientInfo clientInfo);

		// Token: 0x1700A1F1 RID: 41457
		// (get) Token: 0x0601F66E RID: 128622 RVA: 0x00ACAC84 File Offset: 0x00AC8E84
		public virtual SyncRestrictedFeatureCheckType Type
		{
			get
			{
				return SyncRestrictedFeatureCheckType.RealTime;
			}
		}

		// Token: 0x1700A1F2 RID: 41458
		// (get) Token: 0x0601F66F RID: 128623
		public abstract Exception Exception { get; }

		// Token: 0x1700A1F3 RID: 41459
		// (get) Token: 0x0601F670 RID: 128624 RVA: 0x00ACAC87 File Offset: 0x00AC8E87
		public virtual Exception MacBetaClientException
		{
			get
			{
				return this.Exception;
			}
		}
	}
}
