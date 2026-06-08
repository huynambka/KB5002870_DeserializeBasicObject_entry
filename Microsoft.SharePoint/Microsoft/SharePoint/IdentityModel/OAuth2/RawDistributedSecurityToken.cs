using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D46 RID: 7494
	[Serializable]
	internal class RawDistributedSecurityToken
	{
		// Token: 0x060128C6 RID: 75974 RVA: 0x0071C60C File Offset: 0x0071A80C
		public RawDistributedSecurityToken(string rawToken, DateTime validFrom, DateTime validTo)
		{
			this._rawToken = rawToken;
			this._validFrom = validFrom;
			this._validTo = validTo;
			this._correlationId = ULS.CorrelationGet().ToString("D");
		}

		// Token: 0x17005A0A RID: 23050
		// (get) Token: 0x060128C7 RID: 75975 RVA: 0x0071C64C File Offset: 0x0071A84C
		public DateTime ValidFrom
		{
			get
			{
				return this._validFrom;
			}
		}

		// Token: 0x17005A0B RID: 23051
		// (get) Token: 0x060128C8 RID: 75976 RVA: 0x0071C654 File Offset: 0x0071A854
		public DateTime ValidTo
		{
			get
			{
				return this._validTo;
			}
		}

		// Token: 0x17005A0C RID: 23052
		// (get) Token: 0x060128C9 RID: 75977 RVA: 0x0071C65C File Offset: 0x0071A85C
		public string Value
		{
			get
			{
				return this._rawToken;
			}
		}

		// Token: 0x17005A0D RID: 23053
		// (get) Token: 0x060128CA RID: 75978 RVA: 0x0071C664 File Offset: 0x0071A864
		public string OriginalCorrelationId
		{
			get
			{
				return this._correlationId;
			}
		}

		// Token: 0x0400C375 RID: 50037
		private string _rawToken;

		// Token: 0x0400C376 RID: 50038
		private DateTime _validFrom;

		// Token: 0x0400C377 RID: 50039
		private DateTime _validTo;

		// Token: 0x0400C378 RID: 50040
		private string _correlationId;
	}
}
