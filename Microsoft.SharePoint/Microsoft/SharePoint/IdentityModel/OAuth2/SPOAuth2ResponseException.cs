using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D4C RID: 7500
	[Serializable]
	internal class SPOAuth2ResponseException : Exception
	{
		// Token: 0x060128F8 RID: 76024 RVA: 0x0071E84C File Offset: 0x0071CA4C
		public SPOAuth2ResponseException()
		{
		}

		// Token: 0x060128F9 RID: 76025 RVA: 0x0071E854 File Offset: 0x0071CA54
		public SPOAuth2ResponseException(string error, string errorDescription, string claims)
			: base(errorDescription)
		{
			this.Error = error;
			this.ErrorDescription = errorDescription;
			this.Claims = claims;
		}

		// Token: 0x060128FA RID: 76026 RVA: 0x0071E872 File Offset: 0x0071CA72
		public SPOAuth2ResponseException(string error, string errorDescription, string claims, Exception innerException)
			: base(errorDescription, innerException)
		{
			this.Error = error;
			this.ErrorDescription = errorDescription;
			this.Claims = claims;
		}

		// Token: 0x060128FB RID: 76027 RVA: 0x0071E892 File Offset: 0x0071CA92
		protected SPOAuth2ResponseException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x17005A14 RID: 23060
		// (get) Token: 0x060128FC RID: 76028 RVA: 0x0071E89C File Offset: 0x0071CA9C
		// (set) Token: 0x060128FD RID: 76029 RVA: 0x0071E8A4 File Offset: 0x0071CAA4
		public string Error { get; private set; }

		// Token: 0x17005A15 RID: 23061
		// (get) Token: 0x060128FE RID: 76030 RVA: 0x0071E8AD File Offset: 0x0071CAAD
		// (set) Token: 0x060128FF RID: 76031 RVA: 0x0071E8B5 File Offset: 0x0071CAB5
		public string ErrorDescription { get; private set; }

		// Token: 0x17005A16 RID: 23062
		// (get) Token: 0x06012900 RID: 76032 RVA: 0x0071E8BE File Offset: 0x0071CABE
		// (set) Token: 0x06012901 RID: 76033 RVA: 0x0071E8C6 File Offset: 0x0071CAC6
		public string Claims { get; private set; }
	}
}
