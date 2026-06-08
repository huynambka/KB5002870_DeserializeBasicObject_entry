using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Azure.Storage.Core;

namespace AbsBlobStore.AzureStorage;

public static class AccountSasHelper
{
	private static class SasConstants
	{
		public const string SignedVersion = "sv";

		public const string SignedKey = "sk";

		public const string Signature = "sig";

		public const string SignedProtocols = "spr";

		public const string SignedIP = "sip";

		public const string SignedStart = "st";

		public const string SignedExpiry = "se";

		public const string TargetStorageVersion = "2016-05-31";

		public const string SignedResourceTypes = "srt";

		public const string SignedServices = "ss";

		public const string SignedPermissions = "sp";
	}

	public static string GetSharedAccessSignature(string accName, byte[] key, SharedAccessAccountPolicy policy)
	{
		string hash = GetHash(policy, accName, "2016-05-31", key);
		UriQueryBuilder signature = GetSignature(policy, hash, null, "2016-05-31");
		return ((object)signature).ToString();
	}

	private static string GetHash(SharedAccessAccountPolicy policy, string accountName, string sasVersion, byte[] keyValue)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "{0}\n{1}\n{2}\n{3}\n{4}\n{5}\n{6}\n{7}\n{8}\n", accountName, policy.PermissionsString, policy.ServicesString, policy.ResourceTypesString, GetDateTimeOrEmpty(policy.SharedAccessStartTime), GetDateTimeOrEmpty(policy.SharedAccessExpiryTime), string.Empty, policy.ProtocolString, sasVersion);
		return ComputeHMAC256(keyValue, message);
	}

	private static string ComputeHMAC256(byte[] key, string message)
	{
		using HashAlgorithm hashAlgorithm = new HMACSHA256(key);
		byte[] bytes = Encoding.UTF8.GetBytes(message);
		return Convert.ToBase64String(hashAlgorithm.ComputeHash(bytes));
	}

	private static UriQueryBuilder GetSignature(SharedAccessAccountPolicy policy, string signature, string accountKeyName, string sasVersion)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		UriQueryBuilder val = new UriQueryBuilder();
		AddIfNotNull(val, "sv", sasVersion);
		AddIfNotNull(val, "sk", accountKeyName);
		AddIfNotNull(val, "sig", signature);
		AddIfNotNull(val, "spr", policy.ProtocolString);
		AddIfNotNull(val, "st", GetDateTimeOrNull(policy.SharedAccessStartTime));
		AddIfNotNull(val, "se", GetDateTimeOrNull(policy.SharedAccessExpiryTime));
		AddIfNotNull(val, "srt", policy.ResourceTypesString);
		AddIfNotNull(val, "ss", policy.ServicesString);
		AddIfNotNull(val, "sp", policy.PermissionsString);
		return val;
	}

	private static void AddIfNotNull(UriQueryBuilder builder, string name, string value)
	{
		if (value != null)
		{
			builder.Add(name, value);
		}
	}

	private static string GetDateTimeOrEmpty(DateTimeOffset? value)
	{
		return GetDateTimeOrNull(value) ?? string.Empty;
	}

	private static string GetDateTimeOrNull(DateTimeOffset? value)
	{
		if (!value.HasValue)
		{
			return null;
		}
		return value.Value.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
	}
}
