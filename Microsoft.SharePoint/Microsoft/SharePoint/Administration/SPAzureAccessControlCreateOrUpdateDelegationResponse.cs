using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000380 RID: 896
	internal sealed class SPAzureAccessControlCreateOrUpdateDelegationResponse
	{
		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06002A90 RID: 10896 RVA: 0x001ED2FF File Offset: 0x001EB4FF
		// (set) Token: 0x06002A91 RID: 10897 RVA: 0x001ED307 File Offset: 0x001EB507
		public string Code
		{
			get
			{
				return this.m_Code;
			}
			set
			{
				this.m_Code = value;
			}
		}

		// Token: 0x04001FA5 RID: 8101
		private string m_Code;
	}
}
