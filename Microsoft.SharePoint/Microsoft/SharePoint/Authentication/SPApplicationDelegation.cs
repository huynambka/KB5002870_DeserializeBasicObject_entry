using System;
using System.Globalization;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x0200101C RID: 4124
	internal sealed class SPApplicationDelegation
	{
		// Token: 0x0600A6EB RID: 42731 RVA: 0x0043B1C4 File Offset: 0x004393C4
		internal SPApplicationDelegation(string authorizationCode, SPApplicationDelegationUserPrincipal userPrincipal, SPApplicationDelegationApplicationPrincipal applicationPrincipal, Uri redirectAddress)
		{
			if (userPrincipal == null)
			{
				throw new ArgumentNullException("userPrincipal");
			}
			if (applicationPrincipal == null)
			{
				throw new ArgumentNullException("applicationPrincipal");
			}
			this.m_AuthorizationCode = authorizationCode;
			this.m_UserPrincipal = userPrincipal;
			this.m_ApplicationPrincipal = applicationPrincipal;
			this.m_RedirectAddress = redirectAddress;
		}

		// Token: 0x170032AC RID: 12972
		// (get) Token: 0x0600A6EC RID: 42732 RVA: 0x0043B210 File Offset: 0x00439410
		internal string AuthorizationCode
		{
			get
			{
				return this.m_AuthorizationCode;
			}
		}

		// Token: 0x170032AD RID: 12973
		// (get) Token: 0x0600A6ED RID: 42733 RVA: 0x0043B218 File Offset: 0x00439418
		internal SPApplicationDelegationUserPrincipal UserPrincipal
		{
			get
			{
				return this.m_UserPrincipal;
			}
		}

		// Token: 0x170032AE RID: 12974
		// (get) Token: 0x0600A6EE RID: 42734 RVA: 0x0043B220 File Offset: 0x00439420
		internal SPApplicationDelegationApplicationPrincipal ApplicationPrincipal
		{
			get
			{
				return this.m_ApplicationPrincipal;
			}
		}

		// Token: 0x170032AF RID: 12975
		// (get) Token: 0x0600A6EF RID: 42735 RVA: 0x0043B228 File Offset: 0x00439428
		internal Uri RedirectAddress
		{
			get
			{
				return this.m_RedirectAddress;
			}
		}

		// Token: 0x170032B0 RID: 12976
		// (get) Token: 0x0600A6F0 RID: 42736 RVA: 0x0043B230 File Offset: 0x00439430
		internal string DiagnosticString
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "AuthorizationCode: '{0}', ApplicationPrincipal: '{1}', UserPrincipal: [{2}], RedirectAddress: '{3}'", new object[]
				{
					this.m_AuthorizationCode,
					this.m_ApplicationPrincipal.ToString(),
					this.m_UserPrincipal.DiagnosticString,
					this.m_RedirectAddress.ToString()
				});
			}
		}

		// Token: 0x04006070 RID: 24688
		private string m_AuthorizationCode;

		// Token: 0x04006071 RID: 24689
		private SPApplicationDelegationUserPrincipal m_UserPrincipal;

		// Token: 0x04006072 RID: 24690
		private SPApplicationDelegationApplicationPrincipal m_ApplicationPrincipal;

		// Token: 0x04006073 RID: 24691
		private Uri m_RedirectAddress;
	}
}
