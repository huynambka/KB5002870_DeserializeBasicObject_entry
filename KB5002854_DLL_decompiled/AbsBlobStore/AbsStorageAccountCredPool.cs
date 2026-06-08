using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AbsBlobStore.AzureStorage;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class AbsStorageAccountCredPool : IEquatable<AbsStorageAccountCredPool>
{
	private readonly IReadOnlyList<AbsStorageAccountCred> _credentials;

	public SharedAccessAccountPolicy Policy { get; private set; }

	public string LocatorPrefix { get; private set; }

	public IEnumerable<string> AccountNames => _credentials.Select((AbsStorageAccountCred cred) => cred.AccountUri.GetAccountName());

	public AbsStorageAccountCred this[int storageAccountIndex]
	{
		get
		{
			if (storageAccountIndex >= _credentials.Count)
			{
				return null;
			}
			return _credentials[storageAccountIndex];
		}
	}

	public AbsStorageAccountCredPool(SharedAccessAccountPolicy policy, IEnumerable<AbsStorageAccountCred> creds)
	{
		if (policy == null)
		{
			throw new ArgumentNullException("policy");
		}
		if (creds == null)
		{
			throw new ArgumentNullException("creds");
		}
		Policy = policy;
		foreach (AbsStorageAccountCred cred in creds)
		{
			string text = cred.AccountUri.GetAccountName().ToLowerInvariant();
			string accountLocatorPrefix = Utils.GetAccountLocatorPrefix(text);
			if (LocatorPrefix == null)
			{
				LocatorPrefix = accountLocatorPrefix;
			}
			else if (LocatorPrefix != accountLocatorPrefix)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Trying to create pool from two different storage account patterns {0} and {1}. [AccountName={2}]", new object[3] { accountLocatorPrefix, LocatorPrefix, text }));
			}
		}
		Comparer<AbsStorageAccountCred> comparer = Comparer<AbsStorageAccountCred>.Create((AbsStorageAccountCred cred1, AbsStorageAccountCred cred2) => string.Compare(cred1.AccountUri.GetAccountName(), cred2.AccountUri.GetAccountName(), StringComparison.OrdinalIgnoreCase));
		List<AbsStorageAccountCred> list = new List<AbsStorageAccountCred>(creds);
		list.Sort(comparer);
		_credentials = list.AsReadOnly();
	}

	public static AbsStorageAccountCredPool CreatePool(SharedAccessAccountPolicy policy, IList<StorageAccountInfo> accountInfos, bool useSecondaryKeyForLongerExpiry)
	{
		if (policy == null)
		{
			throw new ArgumentNullException("policy");
		}
		if (!policy.SharedAccessExpiryTime.HasValue)
		{
			throw new ArgumentException("policy should have expiry time", "policy");
		}
		List<AbsStorageAccountCred> list = new List<AbsStorageAccountCred>();
		GeoAndManagementInfo geoAndManagementInfo = null;
		for (int i = 0; i < accountInfos.Count; i = checked(i + 1))
		{
			StorageAccountInfo storageAccountInfo = accountInfos[i];
			if (geoAndManagementInfo == null)
			{
				geoAndManagementInfo = storageAccountInfo.GeoInfo;
			}
			else
			{
				GeoAndManagementInfo geoInfo = storageAccountInfo.GeoInfo;
				if (!geoInfo.Equals(geoAndManagementInfo))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "All accountInfos should be from same GeoInfo [Expected={0},{1}] [Nonmatching={2},{3}]", geoAndManagementInfo.ServiceType, geoAndManagementInfo.GeoRegion, geoInfo.ServiceType, geoInfo.GeoRegion));
				}
			}
			DateTimeOffset value = policy.SharedAccessExpiryTime.Value;
			SharedAccessAccountPolicy sharedAccessAccountPolicy = new SharedAccessAccountPolicy(policy);
			SharedAccessAccountPolicy sharedAccessAccountPolicy2 = new SharedAccessAccountPolicy(policy);
			if (useSecondaryKeyForLongerExpiry)
			{
				sharedAccessAccountPolicy2.SharedAccessExpiryTime = value.AddDays(1.0);
			}
			else
			{
				sharedAccessAccountPolicy.SharedAccessExpiryTime = value.AddDays(1.0);
			}
			Uri sASUri = storageAccountInfo.GetSASUri(sharedAccessAccountPolicy, useSecondaryKey: false);
			Uri sASUri2 = storageAccountInfo.GetSASUri(sharedAccessAccountPolicy2, useSecondaryKey: true);
			DateTime sasExpiration = Utils.GetSasExpiration(sASUri.Query);
			DateTime sasExpiration2 = Utils.GetSasExpiration(sASUri2.Query);
			if (useSecondaryKeyForLongerExpiry && sasExpiration > sasExpiration2)
			{
				throw new InvalidOperationException("Invalid SAS generated. SecondaryExpiry should be longer");
			}
			if (!useSecondaryKeyForLongerExpiry && sasExpiration2 > sasExpiration)
			{
				throw new InvalidOperationException("Invalid SAS generated. PrimaryExpiry should be longer");
			}
			AbsStorageAccountCred item = new AbsStorageAccountCred(sASUri, sASUri2);
			list.Add(item);
		}
		return new AbsStorageAccountCredPool(policy, list);
	}

	internal static AbsStorageAccountCredPool Deserialize(AbsStorageAccountCredPoolElement element)
	{
		SharedAccessAccountPolicy sharedAccessAccountPolicy = new SharedAccessAccountPolicy();
		sharedAccessAccountPolicy.Services = SharedAccessAccountPolicy.StringToServices(element.ServiceTypes);
		sharedAccessAccountPolicy.ResourceTypes = SharedAccessAccountPolicy.StringToResourceTypes(element.Resources);
		sharedAccessAccountPolicy.Permissions = SharedAccessAccountPolicy.StringToPermissions(element.Permissions);
		sharedAccessAccountPolicy.Protocols = SharedAccessAccountPolicy.GetProtocol(element.Protocols);
		SharedAccessAccountPolicy policy = sharedAccessAccountPolicy;
		List<AbsStorageAccountCred> list = new List<AbsStorageAccountCred>();
		foreach (SerializationElement child in element.Children)
		{
			if (child is AbsStorageAccountCredElement element2)
			{
				AbsStorageAccountCred item = AbsStorageAccountCred.Deserialize(element2);
				list.Add(item);
			}
		}
		return new AbsStorageAccountCredPool(policy, list);
	}

	public bool Equals(AbsStorageAccountCredPool other)
	{
		if (other != null && Policy.Equals(other.Policy))
		{
			return _credentials.SequenceEqual(other._credentials);
		}
		return false;
	}

	internal void Serialize(SerializationWriter writer)
	{
		AbsStorageAccountCredPoolElement absStorageAccountCredPoolElement = new AbsStorageAccountCredPoolElement();
		absStorageAccountCredPoolElement.ServiceTypes = Policy.ServicesString;
		absStorageAccountCredPoolElement.Resources = Policy.ResourceTypesString;
		absStorageAccountCredPoolElement.Permissions = Policy.PermissionsString;
		absStorageAccountCredPoolElement.Protocols = Policy.ProtocolString;
		AbsStorageAccountCredPoolElement element = absStorageAccountCredPoolElement;
		writer.WriteStart(element);
		foreach (AbsStorageAccountCred credential in _credentials)
		{
			credential.Serialize(writer);
		}
		writer.WriteEnd(element);
	}
}
