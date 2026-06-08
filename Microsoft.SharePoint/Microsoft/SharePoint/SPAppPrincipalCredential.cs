using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200126A RID: 4714
	[ClientCallableType(Name = "AppPrincipalCredential", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "{9c0b9f8a-d87b-431d-bc10-d0f0b4afc79c}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipalCredential
	{
		// Token: 0x0600BAAF RID: 47791 RVA: 0x004BCA12 File Offset: 0x004BAC12
		[ClientCallableMethod]
		public static SPAppPrincipalCredential CreateFromKeyGroup(Guid keyGroupIdentifier)
		{
			return new SPAppPrincipalCredential(SPAppPrincipalCredentialType.KeyGroup, keyGroupIdentifier);
		}

		// Token: 0x0600BAB0 RID: 47792 RVA: 0x004BCA20 File Offset: 0x004BAC20
		public static SPAppPrincipalCredential CreateFromSymmetricKey(SecureString symmetricKey, DateTime notBefore, DateTime notAfter)
		{
			if (symmetricKey == null)
			{
				throw new ArgumentNullException("symmetricKey");
			}
			if (default(DateTime) == notBefore)
			{
				throw new ArgumentOutOfRangeException("notBefore");
			}
			if (default(DateTime) == notAfter)
			{
				throw new ArgumentOutOfRangeException("notAfter");
			}
			return new SPAppPrincipalCredential(SPAppPrincipalCredentialType.Symmetric, symmetricKey)
			{
				m_NotBefore = notBefore,
				m_NotAfter = notAfter
			};
		}

		// Token: 0x0600BAB1 RID: 47793 RVA: 0x004BCA8C File Offset: 0x004BAC8C
		[ClientCallableMethod]
		internal static SPAppPrincipalCredential CreateFromSymmetricKey(string symmetricKey, DateTime notBefore, DateTime notAfter)
		{
			if (symmetricKey == null)
			{
				throw new ArgumentNullException("symmetricKey");
			}
			SecureString secureString = new SecureString();
			foreach (char c in symmetricKey)
			{
				secureString.AppendChar(c);
			}
			return SPAppPrincipalCredential.CreateFromSymmetricKey(secureString, notBefore, notAfter);
		}

		// Token: 0x0600BAB2 RID: 47794 RVA: 0x004BCAD7 File Offset: 0x004BACD7
		private SPAppPrincipalCredential(SPAppPrincipalCredentialType credentialType, object credentialValue)
		{
			this.m_CredentialType = credentialType;
			this.m_CredentialValue = credentialValue;
		}

		// Token: 0x170037C9 RID: 14281
		// (get) Token: 0x0600BAB3 RID: 47795 RVA: 0x004BCAED File Offset: 0x004BACED
		internal SPAppPrincipalCredentialType CredentialType
		{
			get
			{
				return this.m_CredentialType;
			}
		}

		// Token: 0x170037CA RID: 14282
		// (get) Token: 0x0600BAB4 RID: 47796 RVA: 0x004BCAF5 File Offset: 0x004BACF5
		internal DateTime NotBefore
		{
			get
			{
				return this.m_NotBefore;
			}
		}

		// Token: 0x170037CB RID: 14283
		// (get) Token: 0x0600BAB5 RID: 47797 RVA: 0x004BCAFD File Offset: 0x004BACFD
		internal DateTime NotAfter
		{
			get
			{
				return this.m_NotAfter;
			}
		}

		// Token: 0x0600BAB6 RID: 47798 RVA: 0x004BCB05 File Offset: 0x004BAD05
		internal Guid AsKeyGroupIdentifier()
		{
			if (this.m_CredentialType != SPAppPrincipalCredentialType.KeyGroup)
			{
				throw new InvalidOperationException();
			}
			return (Guid)this.m_CredentialValue;
		}

		// Token: 0x0600BAB7 RID: 47799 RVA: 0x004BCB20 File Offset: 0x004BAD20
		internal SecureString AsSymmetricKey()
		{
			if (SPAppPrincipalCredentialType.Symmetric != this.m_CredentialType)
			{
				throw new InvalidOperationException();
			}
			return (SecureString)this.m_CredentialValue;
		}

		// Token: 0x04006E03 RID: 28163
		private SPAppPrincipalCredentialType m_CredentialType;

		// Token: 0x04006E04 RID: 28164
		private object m_CredentialValue;

		// Token: 0x04006E05 RID: 28165
		private DateTime m_NotBefore;

		// Token: 0x04006E06 RID: 28166
		private DateTime m_NotAfter;
	}
}
