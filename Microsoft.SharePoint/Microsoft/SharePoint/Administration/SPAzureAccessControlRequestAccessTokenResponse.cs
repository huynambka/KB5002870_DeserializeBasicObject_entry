using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000383 RID: 899
	internal sealed class SPAzureAccessControlRequestAccessTokenResponse
	{
		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x001ED37D File Offset: 0x001EB57D
		// (set) Token: 0x06002AA0 RID: 10912 RVA: 0x001ED385 File Offset: 0x001EB585
		public string Access_Token
		{
			get
			{
				return this.m_AccessToken;
			}
			set
			{
				this.m_AccessToken = value;
			}
		}

		// Token: 0x04001FAB RID: 8107
		private string m_AccessToken;
	}
}
