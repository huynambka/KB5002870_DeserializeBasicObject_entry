using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001B70 RID: 7024
	[DataContract(Name = "SecurityTokenService", Namespace = "http://schemas.microsoft.com/sharepoint/securitytokenservice")]
	internal sealed class SPSecurityTokenServiceHeaderInfo
	{
		// Token: 0x06011798 RID: 71576 RVA: 0x006CACF3 File Offset: 0x006C8EF3
		private SPSecurityTokenServiceHeaderInfo(Guid correlationId)
		{
			this.m_CorrelationId = correlationId;
		}

		// Token: 0x06011799 RID: 71577 RVA: 0x006CAD04 File Offset: 0x006C8F04
		internal static SPSecurityTokenServiceHeaderInfo Create()
		{
			SPSecurityTokenServiceHeaderInfo spsecurityTokenServiceHeaderInfo;
			try
			{
				spsecurityTokenServiceHeaderInfo = new SPSecurityTokenServiceHeaderInfo(ULS.CorrelationGet());
			}
			catch (Exception ex)
			{
				spsecurityTokenServiceHeaderInfo = null;
				ULS.SendTraceTag(1050081U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Exception while trying ULS.CorrelationGet() in the SPSecurityTokenServiceInfoHeader Create: {0}", new object[] { ex });
			}
			return spsecurityTokenServiceHeaderInfo;
		}

		// Token: 0x1700557B RID: 21883
		// (get) Token: 0x0601179A RID: 71578 RVA: 0x006CAD58 File Offset: 0x006C8F58
		public Guid CorrelationId
		{
			get
			{
				return this.m_CorrelationId;
			}
		}

		// Token: 0x0400B7D2 RID: 47058
		internal const string HeaderName = "SecurityTokenService";

		// Token: 0x0400B7D3 RID: 47059
		internal const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/securitytokenservice";

		// Token: 0x0400B7D4 RID: 47060
		[DataMember(Name = "correlationId")]
		private Guid m_CorrelationId;
	}
}
