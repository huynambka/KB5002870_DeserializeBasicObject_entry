using System;
using System.Collections.Generic;
using System.Globalization;
using AbsBlobStore.AzureStorage;

namespace AbsBlobStore;

public class StorageAccountInfo : IEquatable<StorageAccountInfo>
{
	public string Name { get; private set; }

	public string PrimaryKey { get; private set; }

	public string SecondaryKey { get; private set; }

	public GeoAndManagementInfo GeoInfo { get; private set; }

	public StorageAccountInfo(GeoAndManagementInfo geoInfo, string name, string primaryKey, string secondaryKey)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrWhiteSpace(primaryKey))
		{
			throw new ArgumentNullException("primaryKey");
		}
		if (string.IsNullOrWhiteSpace(secondaryKey))
		{
			throw new ArgumentNullException("secondaryKey");
		}
		if (geoInfo == null)
		{
			throw new ArgumentNullException("geoInfo");
		}
		GeoInfo = geoInfo;
		Name = name;
		PrimaryKey = primaryKey;
		SecondaryKey = secondaryKey;
	}

	public bool Equals(StorageAccountInfo other)
	{
		if (other != null)
		{
			return string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is StorageAccountInfo)
		{
			return Equals((StorageAccountInfo)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Name.GetHashCode();
	}

	public Uri GetSASUri(SharedAccessAccountPolicy policy, bool useSecondaryKey)
	{
		string text;
		if (policy.Services == SharedAccessAccountServices.Blob)
		{
			text = Utils.GetAzureBlobEndpointSuffix(GeoInfo.ServiceType);
		}
		else
		{
			if (policy.Services != SharedAccessAccountServices.Queue)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported service", new object[1] { policy.Services }), "policy");
			}
			text = Utils.GetAzureQueueEndpointSuffix(GeoInfo.ServiceType);
		}
		string schemeName = ((policy.Protocols == SharedAccessProtocol.HttpsOnly) ? "https" : "http");
		UriBuilder uriBuilder = new UriBuilder(schemeName, string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
		{
			Name,
			text.ToLowerInvariant()
		}));
		string key = (useSecondaryKey ? SecondaryKey : PrimaryKey);
		uriBuilder.Query = GetSharedAccessSignature(policy, key);
		return uriBuilder.Uri;
	}

	protected virtual string GetSharedAccessSignature(SharedAccessAccountPolicy policy, string key)
	{
		return AccountSasHelper.GetSharedAccessSignature(Name, Convert.FromBase64String(key), policy);
	}

	public static Tuple<IList<StorageAccountInfo>, IList<StorageAccountInfo>> CreateSortedStorageAccountPoolPair(IEnumerable<StorageAccountInfo> accountInfos, string primaryStorageAccountPoolPattern, string drStorageAccountPoolPattern)
	{
		if (string.Equals(primaryStorageAccountPoolPattern, drStorageAccountPoolPattern, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("drStorageAccountPoolPattern is same as primaryStorageAccountPoolPattern", "drStorageAccountPoolPattern");
		}
		List<StorageAccountInfo> list = new List<StorageAccountInfo>();
		List<StorageAccountInfo> list2 = new List<StorageAccountInfo>();
		foreach (StorageAccountInfo accountInfo in accountInfos)
		{
			string accountLocatorPrefix = Utils.GetAccountLocatorPrefix(accountInfo.Name);
			if (string.Equals(accountLocatorPrefix, primaryStorageAccountPoolPattern, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(accountInfo);
			}
			else if (string.Equals(accountLocatorPrefix, drStorageAccountPoolPattern, StringComparison.OrdinalIgnoreCase))
			{
				list2.Add(accountInfo);
			}
		}
		if (list.Count == 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Did not find any account matching [Pattern={0}]", new object[1] { primaryStorageAccountPoolPattern }));
		}
		if (list2.Count == 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Did not find any account matching [Pattern={0}]", new object[1] { drStorageAccountPoolPattern }));
		}
		if (list.Count != list2.Count)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Paired storage account pools do not match for [Pattern={0}] [PrimaryAccountCount={1}] [DRAccountCount={2}]", new object[3] { primaryStorageAccountPoolPattern, list.Count, list2.Count }));
		}
		list.Sort((StorageAccountInfo acc1, StorageAccountInfo acc2) => acc1.Name.CompareTo(acc2.Name));
		list2.Sort((StorageAccountInfo acc1, StorageAccountInfo acc2) => acc1.Name.CompareTo(acc2.Name));
		return new Tuple<IList<StorageAccountInfo>, IList<StorageAccountInfo>>(list, list2);
	}
}
