using System;
using System.Security;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x02001028 RID: 4136
	internal sealed class SPApplicationPrincipalCredential
	{
		// Token: 0x0600A729 RID: 42793 RVA: 0x0043BAEB File Offset: 0x00439CEB
		private SPApplicationPrincipalCredential(SPApplicationPrincipalCredentialType credentialType, object credentialValue, DateTime notBefore, DateTime notAfter)
		{
			this.m_CredentialType = credentialType;
			this.m_CredentialValue = credentialValue;
			this.m_NotBefore = notBefore;
			this.m_NotAfter = notAfter;
		}

		// Token: 0x0600A72A RID: 42794 RVA: 0x0043BB10 File Offset: 0x00439D10
		internal static SPApplicationPrincipalCredential CreateFromSymmetricKey(SecureString symmetricKey, DateTime notBefore, DateTime notAfter)
		{
			if (symmetricKey == null)
			{
				throw new ArgumentNullException("symmetricKey");
			}
			return new SPApplicationPrincipalCredential(SPApplicationPrincipalCredentialType.Symmetric, symmetricKey, notBefore, notAfter);
		}

		// Token: 0x0600A72B RID: 42795 RVA: 0x0043BB2C File Offset: 0x00439D2C
		internal static SPApplicationPrincipalCredential CreateFromKeyGroup(Guid keyGroupIdentifier)
		{
			return new SPApplicationPrincipalCredential(SPApplicationPrincipalCredentialType.KeyGroupIdentifier, keyGroupIdentifier, default(DateTime), default(DateTime));
		}

		// Token: 0x170032CE RID: 13006
		// (get) Token: 0x0600A72C RID: 42796 RVA: 0x0043BB57 File Offset: 0x00439D57
		internal SPApplicationPrincipalCredentialType CredentialType
		{
			get
			{
				return this.m_CredentialType;
			}
		}

		// Token: 0x170032CF RID: 13007
		// (get) Token: 0x0600A72D RID: 42797 RVA: 0x0043BB5F File Offset: 0x00439D5F
		internal DateTime NotBefore
		{
			get
			{
				return this.m_NotBefore;
			}
		}

		// Token: 0x170032D0 RID: 13008
		// (get) Token: 0x0600A72E RID: 42798 RVA: 0x0043BB67 File Offset: 0x00439D67
		internal DateTime NotAfter
		{
			get
			{
				return this.m_NotAfter;
			}
		}

		// Token: 0x0600A72F RID: 42799 RVA: 0x0043BB6F File Offset: 0x00439D6F
		internal SecureString AsSymmetricKey()
		{
			if (this.m_CredentialType != SPApplicationPrincipalCredentialType.Symmetric)
			{
				throw new InvalidOperationException();
			}
			return (SecureString)this.m_CredentialValue;
		}

		// Token: 0x0600A730 RID: 42800 RVA: 0x0043BB8A File Offset: 0x00439D8A
		internal Guid AsKeyGroupIdentifier()
		{
			if (this.m_CredentialType != SPApplicationPrincipalCredentialType.KeyGroupIdentifier)
			{
				throw new InvalidOperationException();
			}
			return (Guid)this.m_CredentialValue;
		}

		// Token: 0x0400609C RID: 24732
		private SPApplicationPrincipalCredentialType m_CredentialType;

		// Token: 0x0400609D RID: 24733
		private object m_CredentialValue;

		// Token: 0x0400609E RID: 24734
		private DateTime m_NotBefore;

		// Token: 0x0400609F RID: 24735
		private DateTime m_NotAfter;
	}
}
