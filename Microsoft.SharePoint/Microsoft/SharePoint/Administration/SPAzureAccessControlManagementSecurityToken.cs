using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000388 RID: 904
	internal sealed class SPAzureAccessControlManagementSecurityToken
	{
		// Token: 0x06002AAC RID: 10924 RVA: 0x001ED834 File Offset: 0x001EBA34
		internal SPAzureAccessControlManagementSecurityToken(string tokenValue, DateTime validTo)
		{
			if (string.IsNullOrEmpty(tokenValue))
			{
				throw new ArgumentNullException("tokenValue");
			}
			if (default(DateTime) == validTo)
			{
				throw new ArgumentOutOfRangeException("validTo");
			}
			this.m_TokenValue = tokenValue;
			this.m_ValidTo = validTo;
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06002AAD RID: 10925 RVA: 0x001ED884 File Offset: 0x001EBA84
		internal string TokenValue
		{
			get
			{
				return this.m_TokenValue;
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002AAE RID: 10926 RVA: 0x001ED88C File Offset: 0x001EBA8C
		internal DateTime ValidTo
		{
			get
			{
				return this.m_ValidTo;
			}
		}

		// Token: 0x04001FB1 RID: 8113
		private string m_TokenValue;

		// Token: 0x04001FB2 RID: 8114
		private DateTime m_ValidTo;
	}
}
