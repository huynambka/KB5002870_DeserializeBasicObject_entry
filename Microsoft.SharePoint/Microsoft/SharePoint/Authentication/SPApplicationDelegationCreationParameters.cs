using System;
using System.Globalization;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x0200101F RID: 4127
	internal sealed class SPApplicationDelegationCreationParameters
	{
		// Token: 0x0600A6F6 RID: 42742 RVA: 0x0043B330 File Offset: 0x00439530
		internal SPApplicationDelegationCreationParameters(SPApplicationDelegationUserPrincipal userPrincipal, SPApplicationDelegationApplicationPrincipal applicationPrincipal, Uri redirectAddress)
		{
			if (userPrincipal == null)
			{
				throw new ArgumentNullException("userPrincipal");
			}
			if (applicationPrincipal == null)
			{
				throw new ArgumentNullException("applicationPrincipal");
			}
			if (null == redirectAddress)
			{
				throw new ArgumentNullException("redirectAddress");
			}
			this.m_UserPrincipal = userPrincipal;
			this.m_ApplicationPrincipal = applicationPrincipal;
			this.m_RedirectAddress = redirectAddress;
		}

		// Token: 0x170032B1 RID: 12977
		// (get) Token: 0x0600A6F7 RID: 42743 RVA: 0x0043B388 File Offset: 0x00439588
		internal SPApplicationDelegationUserPrincipal UserPrincipal
		{
			get
			{
				return this.m_UserPrincipal;
			}
		}

		// Token: 0x170032B2 RID: 12978
		// (get) Token: 0x0600A6F8 RID: 42744 RVA: 0x0043B390 File Offset: 0x00439590
		internal SPApplicationDelegationApplicationPrincipal ApplicationPrincipal
		{
			get
			{
				return this.m_ApplicationPrincipal;
			}
		}

		// Token: 0x170032B3 RID: 12979
		// (get) Token: 0x0600A6F9 RID: 42745 RVA: 0x0043B398 File Offset: 0x00439598
		internal Uri RedirectAddress
		{
			get
			{
				return this.m_RedirectAddress;
			}
		}

		// Token: 0x170032B4 RID: 12980
		// (get) Token: 0x0600A6FA RID: 42746 RVA: 0x0043B3A0 File Offset: 0x004395A0
		// (set) Token: 0x0600A6FB RID: 42747 RVA: 0x0043B3A8 File Offset: 0x004395A8
		internal SPApplicationDelegationConsentType Consent
		{
			get
			{
				return this.m_Consent;
			}
			set
			{
				this.m_Consent = value;
			}
		}

		// Token: 0x170032B5 RID: 12981
		// (get) Token: 0x0600A6FC RID: 42748 RVA: 0x0043B3B4 File Offset: 0x004395B4
		internal string DiagnosticString
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "ApplicationPrincipal: '{0}', UserPrincipal: [{1}], RedirectAddress: '{2}', Consent: '{3}'", new object[]
				{
					this.m_ApplicationPrincipal.ToString(),
					this.m_UserPrincipal.DiagnosticString,
					this.m_RedirectAddress.ToString(),
					this.m_Consent.ToString()
				});
			}
		}

		// Token: 0x04006079 RID: 24697
		private SPApplicationDelegationUserPrincipal m_UserPrincipal;

		// Token: 0x0400607A RID: 24698
		private SPApplicationDelegationApplicationPrincipal m_ApplicationPrincipal;

		// Token: 0x0400607B RID: 24699
		private Uri m_RedirectAddress;

		// Token: 0x0400607C RID: 24700
		private SPApplicationDelegationConsentType m_Consent;
	}
}
