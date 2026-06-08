using System;
using System.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.ServiceModel.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.SecurityTokenService;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPSymmetricKeyClaim
{
	private const int EncryptionKeySize = 2048;

	private byte[] m_SymmetricKey;

	private X509EncryptingCredentials m_Credentials;

	internal byte[] SymmetricKey
	{
		get
		{
			return m_SymmetricKey;
		}
		set
		{
			m_SymmetricKey = value;
		}
	}

	internal string SymmetricKeyString => Convert.ToBase64String(m_SymmetricKey);

	internal X509EncryptingCredentials EncryptingCredentials
	{
		get
		{
			return m_Credentials;
		}
		private set
		{
			m_Credentials = value;
		}
	}

	private string EncryptedValue => BuildEncryptedValue();

	public SPSymmetricKeyClaim(byte[] symmetricKey, X509EncryptingCredentials encryptingCredentials)
	{
		SymmetricKey = symmetricKey;
		EncryptingCredentials = encryptingCredentials;
	}

	private string BuildEncryptedValue()
	{
		if (EncryptingCredentials == null)
		{
			throw new InvalidOperationException("EncryptingCredentials cannot be null");
		}
		if (SymmetricKey == null)
		{
			throw new InvalidOperationException("SymmetricKey cannot be ull");
		}
		RSACryptoServiceProvider rSACryptoServiceProvider = EncryptingCredentials.Certificate.PrivateKey as RSACryptoServiceProvider;
		CspParameters cspParameters = new CspParameters();
		cspParameters.ProviderType = 24;
		cspParameters.KeyContainerName = rSACryptoServiceProvider.CspKeyContainerInfo.KeyContainerName;
		cspParameters.KeyNumber = (int)rSACryptoServiceProvider.CspKeyContainerInfo.KeyNumber;
		if (rSACryptoServiceProvider.CspKeyContainerInfo.MachineKeyStore)
		{
			cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
		}
		using RSACryptoServiceProvider rSACryptoServiceProvider2 = new RSACryptoServiceProvider(2048, cspParameters);
		byte[] inArray = rSACryptoServiceProvider2.Encrypt(SymmetricKey, fOAEP: true);
		return Convert.ToBase64String(inArray);
	}

	public static SPSymmetricKeyClaim Decrypt(string value, X509EncryptingCredentials encryptingCredentials)
	{
		if (encryptingCredentials == null)
		{
			throw new ArgumentNullException("encryptingCredentials");
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException(null, "value");
		}
		RSACryptoServiceProvider rSACryptoServiceProvider = encryptingCredentials.Certificate.PrivateKey as RSACryptoServiceProvider;
		CspParameters cspParameters = new CspParameters();
		cspParameters.ProviderType = 24;
		cspParameters.KeyContainerName = rSACryptoServiceProvider.CspKeyContainerInfo.KeyContainerName;
		cspParameters.KeyNumber = (int)rSACryptoServiceProvider.CspKeyContainerInfo.KeyNumber;
		if (rSACryptoServiceProvider.CspKeyContainerInfo.MachineKeyStore)
		{
			cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
		}
		using RSACryptoServiceProvider rSACryptoServiceProvider2 = new RSACryptoServiceProvider(2048, cspParameters);
		byte[] symmetricKey = rSACryptoServiceProvider2.Decrypt(Convert.FromBase64String(value), fOAEP: true);
		return new SPSymmetricKeyClaim(symmetricKey, encryptingCredentials);
	}

	public SecurityKeyIdentifierClause CreateIdentifierClause()
	{
		return new BinarySecretKeyIdentifierClause(SymmetricKey);
	}

	public SigningCredentials CreateSigningCredentials()
	{
		return new SigningCredentials(new InMemorySymmetricSecurityKey(SymmetricKey), "http://www.w3.org/2001/04/xmldsig-more#hmac-sha256", "http://www.w3.org/2001/04/xmlenc#sha256");
	}

	public Claim CreateClaim()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new Claim("prf", EncryptedValue);
	}
}
