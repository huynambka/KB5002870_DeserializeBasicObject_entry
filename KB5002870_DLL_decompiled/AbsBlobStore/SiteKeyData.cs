using System;
using System.Globalization;

namespace AbsBlobStore;

public class SiteKeyData : IEquatable<SiteKeyData>
{
	public const string EmptySiteKeyID = "a";

	public const string InitSiteKeyID = "b";

	public string KeyId { get; private set; }

	public DecryptionInfo KeyValue { get; private set; }

	public SiteKeyData(string keyId, DecryptionInfo decryptionInfo)
	{
		if (string.IsNullOrWhiteSpace(keyId))
		{
			throw new ArgumentNullException("keyId");
		}
		if (keyId.Equals("a", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("keyId 'a' is reserved for empty SiteKeyId", "keyId");
		}
		if (decryptionInfo == null || decryptionInfo.KEY == null || decryptionInfo.IV == null)
		{
			throw new ArgumentNullException("decryptionInfo");
		}
		KeyId = keyId;
		KeyValue = decryptionInfo;
	}

	public bool Equals(SiteKeyData other)
	{
		if (other != null && KeyId == other.KeyId)
		{
			return KeyValue.Equals(other.KeyValue);
		}
		return false;
	}

	internal static string GetNextSiteKeyId(string siteKeyId)
	{
		if (string.IsNullOrWhiteSpace(siteKeyId))
		{
			return "b";
		}
		if (siteKeyId.Length != 1)
		{
			throw new ArgumentException("siteKeyId is only allowed to be single character", "siteKeyId");
		}
		return ((char)checked((ushort)("b"[0] + unchecked(checked(1 + siteKeyId[0] - "b"[0]) % 25)))).ToString(CultureInfo.InvariantCulture);
	}

	internal static char GetSiteKeyId(string siteKeyId)
	{
		if (string.IsNullOrWhiteSpace(siteKeyId) || siteKeyId.Length != 1)
		{
			throw new ArgumentException("siteKeyId is only allowed to be single character", "siteKeyId");
		}
		return siteKeyId[0];
	}
}
