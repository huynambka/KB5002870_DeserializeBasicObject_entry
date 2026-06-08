using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003A2 RID: 930
	internal sealed class SPAzureAccessControlServiceDiscoveryConfiguration : SPAutoSerializingObject
	{
		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06002CCB RID: 11467 RVA: 0x001F10EC File Offset: 0x001EF2EC
		// (set) Token: 0x06002CCC RID: 11468 RVA: 0x001F10F4 File Offset: 0x001EF2F4
		public string SecurityTokenServiceName
		{
			get
			{
				return this.m_SecurityTokenServiceName;
			}
			set
			{
				this.m_SecurityTokenServiceName = value;
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06002CCD RID: 11469 RVA: 0x001F10FD File Offset: 0x001EF2FD
		// (set) Token: 0x06002CCE RID: 11470 RVA: 0x001F1105 File Offset: 0x001EF305
		public Uri OAuthS2SEndpointUri
		{
			get
			{
				return this.m_OAuthS2SEndpointUri;
			}
			set
			{
				this.m_OAuthS2SEndpointUri = value;
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06002CCF RID: 11471 RVA: 0x001F110E File Offset: 0x001EF30E
		// (set) Token: 0x06002CD0 RID: 11472 RVA: 0x001F1116 File Offset: 0x001EF316
		public Uri DelegationManagementServiceEndpointUri
		{
			get
			{
				return this.m_DelegationManagementServiceEndpointUri;
			}
			set
			{
				this.m_DelegationManagementServiceEndpointUri = value;
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06002CD1 RID: 11473 RVA: 0x001F111F File Offset: 0x001EF31F
		// (set) Token: 0x06002CD2 RID: 11474 RVA: 0x001F1127 File Offset: 0x001EF327
		public Uri DelegationTokenIssuanceEndpointUri
		{
			get
			{
				return this.m_DelegationTokenIssuanceEndpointUri;
			}
			set
			{
				this.m_DelegationTokenIssuanceEndpointUri = value;
			}
		}

		// Token: 0x04002092 RID: 8338
		[Persisted]
		private string m_SecurityTokenServiceName;

		// Token: 0x04002093 RID: 8339
		[Persisted]
		private Uri m_OAuthS2SEndpointUri;

		// Token: 0x04002094 RID: 8340
		[Persisted]
		private Uri m_DelegationManagementServiceEndpointUri;

		// Token: 0x04002095 RID: 8341
		[Persisted]
		private Uri m_DelegationTokenIssuanceEndpointUri;
	}
}
