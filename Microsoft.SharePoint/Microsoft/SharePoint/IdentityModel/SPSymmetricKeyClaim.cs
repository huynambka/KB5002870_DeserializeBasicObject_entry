using System;
using System.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.ServiceModel.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.SecurityTokenService;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B05 RID: 6917
	internal sealed class SPSymmetricKeyClaim
	{
		// Token: 0x0601134E RID: 70478 RVA: 0x006AE274 File Offset: 0x006AC474
		public SPSymmetricKeyClaim(byte[] symmetricKey, Microsoft.IdentityModel.SecurityTokenService.X509EncryptingCredentials encryptingCredentials)
		{
			this.SymmetricKey = symmetricKey;
			this.EncryptingCredentials = encryptingCredentials;
		}

		// Token: 0x1700542F RID: 21551
		// (get) Token: 0x0601134F RID: 70479 RVA: 0x006AE28A File Offset: 0x006AC48A
		// (set) Token: 0x06011350 RID: 70480 RVA: 0x006AE292 File Offset: 0x006AC492
		internal byte[] SymmetricKey
		{
			get
			{
				return this.m_SymmetricKey;
			}
			set
			{
				this.m_SymmetricKey = value;
			}
		}

		// Token: 0x17005430 RID: 21552
		// (get) Token: 0x06011351 RID: 70481 RVA: 0x006AE29B File Offset: 0x006AC49B
		internal string SymmetricKeyString
		{
			get
			{
				return Convert.ToBase64String(this.m_SymmetricKey);
			}
		}

		// Token: 0x17005431 RID: 21553
		// (get) Token: 0x06011352 RID: 70482 RVA: 0x006AE2A8 File Offset: 0x006AC4A8
		// (set) Token: 0x06011353 RID: 70483 RVA: 0x006AE2B0 File Offset: 0x006AC4B0
		internal Microsoft.IdentityModel.SecurityTokenService.X509EncryptingCredentials EncryptingCredentials
		{
			get
			{
				return this.m_Credentials;
			}
			private set
			{
				this.m_Credentials = value;
			}
		}

		// Token: 0x17005432 RID: 21554
		// (get) Token: 0x06011354 RID: 70484 RVA: 0x006AE2B9 File Offset: 0x006AC4B9
		private string EncryptedValue
		{
			get
			{
				return this.BuildEncryptedValue();
			}
		}

		// Token: 0x06011355 RID: 70485 RVA: 0x006AE2C4 File Offset: 0x006AC4C4
		private string BuildEncryptedValue()
		{
			if (this.EncryptingCredentials == null)
			{
				throw new InvalidOperationException("EncryptingCredentials cannot be null");
			}
			if (this.SymmetricKey == null)
			{
				throw new InvalidOperationException("SymmetricKey cannot be ull");
			}
			RSACryptoServiceProvider rsacryptoServiceProvider = this.EncryptingCredentials.Certificate.PrivateKey as RSACryptoServiceProvider;
			CspParameters cspParameters = new CspParameters();
			cspParameters.ProviderType = 24;
			cspParameters.KeyContainerName = rsacryptoServiceProvider.CspKeyContainerInfo.KeyContainerName;
			cspParameters.KeyNumber = (int)rsacryptoServiceProvider.CspKeyContainerInfo.KeyNumber;
			if (rsacryptoServiceProvider.CspKeyContainerInfo.MachineKeyStore)
			{
				cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
			}
			string text;
			using (RSACryptoServiceProvider rsacryptoServiceProvider2 = new RSACryptoServiceProvider(2048, cspParameters))
			{
				byte[] array = rsacryptoServiceProvider2.Encrypt(this.SymmetricKey, true);
				text = Convert.ToBase64String(array);
			}
			return text;
		}

		// Token: 0x06011356 RID: 70486 RVA: 0x006AE394 File Offset: 0x006AC594
		public static SPSymmetricKeyClaim Decrypt(string value, Microsoft.IdentityModel.SecurityTokenService.X509EncryptingCredentials encryptingCredentials)
		{
			if (encryptingCredentials == null)
			{
				throw new ArgumentNullException("encryptingCredentials");
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException(null, "value");
			}
			RSACryptoServiceProvider rsacryptoServiceProvider = encryptingCredentials.Certificate.PrivateKey as RSACryptoServiceProvider;
			CspParameters cspParameters = new CspParameters();
			cspParameters.ProviderType = 24;
			cspParameters.KeyContainerName = rsacryptoServiceProvider.CspKeyContainerInfo.KeyContainerName;
			cspParameters.KeyNumber = (int)rsacryptoServiceProvider.CspKeyContainerInfo.KeyNumber;
			if (rsacryptoServiceProvider.CspKeyContainerInfo.MachineKeyStore)
			{
				cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
			}
			SPSymmetricKeyClaim spsymmetricKeyClaim;
			using (RSACryptoServiceProvider rsacryptoServiceProvider2 = new RSACryptoServiceProvider(2048, cspParameters))
			{
				byte[] array = rsacryptoServiceProvider2.Decrypt(Convert.FromBase64String(value), true);
				spsymmetricKeyClaim = new SPSymmetricKeyClaim(array, encryptingCredentials);
			}
			return spsymmetricKeyClaim;
		}

		// Token: 0x06011357 RID: 70487 RVA: 0x006AE45C File Offset: 0x006AC65C
		public SecurityKeyIdentifierClause CreateIdentifierClause()
		{
			return new BinarySecretKeyIdentifierClause(this.SymmetricKey);
		}

		// Token: 0x06011358 RID: 70488 RVA: 0x006AE469 File Offset: 0x006AC669
		public SigningCredentials CreateSigningCredentials()
		{
			return new SigningCredentials(new InMemorySymmetricSecurityKey(this.SymmetricKey), "http://www.w3.org/2001/04/xmldsig-more#hmac-sha256", "http://www.w3.org/2001/04/xmlenc#sha256");
		}

		// Token: 0x06011359 RID: 70489 RVA: 0x006AE485 File Offset: 0x006AC685
		public Claim CreateClaim()
		{
			return new Claim("prf", this.EncryptedValue);
		}

		// Token: 0x0400B6B4 RID: 46772
		private const int EncryptionKeySize = 2048;

		// Token: 0x0400B6B5 RID: 46773
		private byte[] m_SymmetricKey;

		// Token: 0x0400B6B6 RID: 46774
		private Microsoft.IdentityModel.SecurityTokenService.X509EncryptingCredentials m_Credentials;
	}
}
