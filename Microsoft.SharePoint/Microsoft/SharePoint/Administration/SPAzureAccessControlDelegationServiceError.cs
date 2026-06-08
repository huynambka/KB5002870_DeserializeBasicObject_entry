using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200037F RID: 895
	internal sealed class SPAzureAccessControlDelegationServiceError
	{
		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06002A8B RID: 10891 RVA: 0x001ED2D5 File Offset: 0x001EB4D5
		// (set) Token: 0x06002A8C RID: 10892 RVA: 0x001ED2DD File Offset: 0x001EB4DD
		public string Error
		{
			get
			{
				return this.m_Error;
			}
			set
			{
				this.m_Error = value;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06002A8D RID: 10893 RVA: 0x001ED2E6 File Offset: 0x001EB4E6
		// (set) Token: 0x06002A8E RID: 10894 RVA: 0x001ED2EE File Offset: 0x001EB4EE
		public string Error_Description
		{
			get
			{
				return this.m_ErrorDescription;
			}
			set
			{
				this.m_ErrorDescription = value;
			}
		}

		// Token: 0x04001FA3 RID: 8099
		private string m_Error;

		// Token: 0x04001FA4 RID: 8100
		private string m_ErrorDescription;
	}
}
