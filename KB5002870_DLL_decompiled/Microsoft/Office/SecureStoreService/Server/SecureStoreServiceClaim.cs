using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceClaim
{
	private const int maxClaimTypeLength = 2048;

	private const int maxClaimIssuerLength = 2048;

	private const int maxClaimValueLength = 2048;

	private const string SystemClaimType = "Sharepoint";

	private const string SystemClaimIssuer = "SecureStoreService";

	private const string SystemClaimValue = "Sharepoint\\SYSTEM";

	private static readonly string claimsSeparator = new string('\u001e', 1);

	private static readonly SecureStoreServiceClaim systemClaim = new SecureStoreServiceClaim("Sharepoint", "SecureStoreService", "Sharepoint\\SYSTEM");

	private string claimType;

	private string claimIssuer;

	private string claimValue;

	public static string ClaimsSeparator => claimsSeparator;

	public static int MaxClaimTypeLength => 2048;

	public static int MaxClaimIssuerLength => 2048;

	public static int MaxClaimValueLength => 2048;

	public string ClaimType
	{
		get
		{
			return claimType;
		}
		set
		{
			Helper.ValidateString(value, MaxClaimTypeLength, "Claims_ClaimTypeTooLong", doNullCheck: true, "value");
			claimType = value;
		}
	}

	public string ClaimIssuer
	{
		get
		{
			return claimIssuer;
		}
		set
		{
			Helper.ValidateString(value, MaxClaimIssuerLength, "Claims_ClaimTypeTooLong", doNullCheck: true, "value");
			claimIssuer = value;
		}
	}

	public string ClaimValue
	{
		get
		{
			return claimValue;
		}
		set
		{
			Helper.ValidateString(value, MaxClaimValueLength, "Claims_ClaimValueTooLong", doNullCheck: false, "value");
			claimValue = value;
		}
	}

	public static SecureStoreServiceClaim SystemClaim => systemClaim;

	public SecureStoreServiceClaim(string claimType, string claimIssuer, string claimValue)
	{
		Helper.ValidateString(claimType, MaxClaimTypeLength, "Claims_ClaimValueTooLong", doNullCheck: true, "claimType");
		Helper.ValidateString(claimIssuer, MaxClaimIssuerLength, "Claims_ClaimIssuerTooLong", doNullCheck: true, "claimIssuer");
		Helper.ValidateString(claimValue, MaxClaimValueLength, "Claims_ClaimValueTooLong", doNullCheck: false, "claimValue");
		this.claimType = claimType;
		this.claimIssuer = claimIssuer;
		this.claimValue = claimValue;
	}

	public SecureStoreServiceClaim(Claim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		Helper.ValidateString(claim.ClaimType, MaxClaimTypeLength, "Claims_ClaimTypeTooLong", doNullCheck: true, "claim.ClaimType");
		if (claim.OriginalIssuer == null)
		{
			string message = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Claims_InvalidClaimIssuer"));
			throw new ArgumentException(message, "claim");
		}
		Helper.ValidateString(claim.OriginalIssuer, MaxClaimIssuerLength, "Claims_ClaimIssuerTooLong", doNullCheck: true, "claim.OriginalIssuer");
		Helper.ValidateString(claim.Value, MaxClaimValueLength, "Claims_ClaimValueTooLong", doNullCheck: false, "claim.Value");
		claimType = claim.ClaimType;
		claimIssuer = claim.OriginalIssuer;
		claimValue = claim.Value;
	}

	public SecureStoreServiceClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		Helper.ValidateString(claim.ClaimType, MaxClaimTypeLength, "Claims_ClaimTypeTooLong", doNullCheck: true, "claim.ClaimType");
		if (claim.OriginalIssuer == null)
		{
			string message = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Claims_InvalidClaimIssuer"));
			throw new ArgumentException(message, "claim");
		}
		Helper.ValidateString(claim.OriginalIssuer, MaxClaimIssuerLength, "Claims_ClaimIssuerTooLong", doNullCheck: true, "claim.OriginalIssuer");
		Helper.ValidateString(claim.Value, MaxClaimValueLength, "Claims_ClaimValueTooLong", doNullCheck: false, "claim.Value");
		claimType = claim.ClaimType;
		claimIssuer = claim.OriginalIssuer;
		claimValue = claim.Value;
	}

	internal SecureStoreServiceClaim(SerializationInfo info, StreamingContext context)
	{
		if (info != null)
		{
			claimType = info.GetString("claimType");
			claimIssuer = info.GetString("claimIssuer");
			claimValue = info.GetString("claimValue");
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info != null)
		{
			info.AddValue("claimType", claimType);
			info.AddValue("claimIssuer", claimIssuer);
			info.AddValue("claimValue", claimValue);
		}
	}

	public static bool IsSystemClaim(SecureStoreServiceClaim claim)
	{
		return Compare(claim, SystemClaim);
	}

	internal static bool Compare(SecureStoreServiceClaim claim1, SecureStoreServiceClaim claim2)
	{
		if (string.Equals(claim1.ClaimIssuer, claim2.ClaimIssuer, StringComparison.OrdinalIgnoreCase) && string.Equals(claim1.ClaimType, claim2.ClaimType, StringComparison.OrdinalIgnoreCase) && string.Equals(claim1.ClaimValue, claim2.ClaimValue, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static bool ValidateEncryptedClaimHash(ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey, SecureStoreServiceClaim claim, byte[] encryptedHash, string hashPrefix)
	{
		if (claim == null || encryptedHash == null || cryptoProvider == null || secureKey == null)
		{
			return false;
		}
		if (!cryptoProvider.Decrypt(secureKey, encryptedHash, out var plainText))
		{
			return false;
		}
		return ValidateClaimHash(cryptoProvider, claim, plainText, hashPrefix);
	}

	internal static bool ValidateClaimHash(ISecureStoreCryptoProvider cryptoProvider, SecureStoreServiceClaim claim, byte[] hash, string hashPrefix)
	{
		bool result = false;
		byte[] hash2 = claim.GetHash(cryptoProvider, hashPrefix);
		if (hash2 != null && hash != null && hash2.Length == hash.Length)
		{
			for (int i = 0; i < hash2.Length; i++)
			{
				if (hash2[i] != hash[i])
				{
					return result;
				}
			}
			result = true;
		}
		return result;
	}

	internal byte[] GetEncryptedHash(ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey, string prefix)
	{
		return cryptoProvider.Encrypt(secureKey, GetHash(cryptoProvider, prefix));
	}

	internal byte[] GetHash(ISecureStoreCryptoProvider cryptoProvider, string prefix)
	{
		return cryptoProvider.GetHash256(GetEncodedString(prefix));
	}

	internal string GetEncodedString(string prefix)
	{
		int num = 0;
		if (prefix != null)
		{
			num = prefix.Length;
		}
		StringBuilder stringBuilder = new StringBuilder(num + ClaimType.Length + ClaimValue.Length + ClaimIssuer.Length + 3);
		if (prefix != null)
		{
			stringBuilder.Append(prefix);
			stringBuilder.Append(ClaimsSeparator);
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{3}{1}{3}{2}", ClaimType.ToUpperInvariant(), ClaimValue.ToUpperInvariant(), ClaimIssuer.ToUpperInvariant(), ClaimsSeparator);
		return stringBuilder.ToString();
	}
}
