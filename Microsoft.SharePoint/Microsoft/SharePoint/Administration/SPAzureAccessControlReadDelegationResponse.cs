using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000381 RID: 897
	internal sealed class SPAzureAccessControlReadDelegationResponse
	{
		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x001ED318 File Offset: 0x001EB518
		// (set) Token: 0x06002A94 RID: 10900 RVA: 0x001ED320 File Offset: 0x001EB520
		public List<SPAzureAccessControlDelegation> Delegation
		{
			get
			{
				return this.m_Delegation;
			}
			set
			{
				this.m_Delegation = value;
			}
		}

		// Token: 0x04001FA6 RID: 8102
		private List<SPAzureAccessControlDelegation> m_Delegation;
	}
}
