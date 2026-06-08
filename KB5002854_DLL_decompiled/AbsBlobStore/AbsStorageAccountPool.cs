using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AbsBlobStore.AzureStorage;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class AbsStorageAccountPool : IEquatable<AbsStorageAccountPool>
{
	private Dictionary<string, AbsStorageAccountCredPool> _credPools = new Dictionary<string, AbsStorageAccountCredPool>();

	public GeoAndManagementInfo GeoAndManagementInfo { get; private set; }

	public string PoolLocatorPrefix { get; private set; }

	public AbsStorageAccountPool(GeoAndManagementInfo geoAndManagementInfo, IEnumerable<AbsStorageAccountCredPool> credPools)
	{
		if (geoAndManagementInfo == null)
		{
			throw new ArgumentNullException("geoAndManagementInfo");
		}
		GeoAndManagementInfo = geoAndManagementInfo;
		if (credPools == null)
		{
			throw new ArgumentNullException("credPools");
		}
		foreach (AbsStorageAccountCredPool credPool in credPools)
		{
			if (PoolLocatorPrefix == null)
			{
				PoolLocatorPrefix = credPool.LocatorPrefix;
			}
			else if (PoolLocatorPrefix != credPool.LocatorPrefix)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Trying to create storage account pool from two different cred pools {0} and {1}", new object[2] { PoolLocatorPrefix, credPool.LocatorPrefix }));
			}
			string key = CreatePolicyKey(credPool.Policy);
			_credPools.Add(key, credPool);
		}
	}

	public AbsStorageAccountCredPool GetCredPool(SharedAccessAccountPolicy policy)
	{
		AbsStorageAccountCredPool value = null;
		string key = CreatePolicyKey(policy);
		_credPools.TryGetValue(key, out value);
		return value;
	}

	public static AbsStorageAccountPool CreatePool(IEnumerable<SharedAccessAccountPolicy> policies, IList<StorageAccountInfo> accountInfos, bool useSecondaryKeyForLongerExpiry)
	{
		if (policies == null)
		{
			throw new ArgumentNullException("policies");
		}
		if (accountInfos == null)
		{
			throw new ArgumentNullException("accountInfos");
		}
		if (accountInfos.Count == 0)
		{
			throw new ArgumentException("accountInfos is empty", "accountInfos");
		}
		GeoAndManagementInfo geoInfo = accountInfos[0].GeoInfo;
		for (int i = 1; i < accountInfos.Count; i = checked(i + 1))
		{
			GeoAndManagementInfo geoInfo2 = accountInfos[i].GeoInfo;
			if (!geoInfo2.Equals(geoInfo))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "All accountInfos should be from same GeoInfo [Expected={0},{1}] [Nonmatching={2},{3}]", geoInfo.ServiceType, geoInfo.GeoRegion, geoInfo2.ServiceType, geoInfo2.GeoRegion));
			}
		}
		List<AbsStorageAccountCredPool> list = new List<AbsStorageAccountCredPool>();
		foreach (SharedAccessAccountPolicy policy in policies)
		{
			AbsStorageAccountCredPool item = AbsStorageAccountCredPool.CreatePool(policy, accountInfos, useSecondaryKeyForLongerExpiry);
			list.Add(item);
		}
		return new AbsStorageAccountPool(geoInfo, list);
	}

	internal static AbsStorageAccountPool Deserialize(AbsStorageAccountPoolElement element)
	{
		GeoAndManagementInfo geoAndManagementInfo = null;
		List<AbsStorageAccountCredPool> list = new List<AbsStorageAccountCredPool>();
		foreach (SerializationElement child in element.Children)
		{
			if (child is GeoAndManagementInfoElement geoAndManagementInfoElement)
			{
				GeoAndManagementInfo geoAndManagementInfo2 = new GeoAndManagementInfo();
				geoAndManagementInfo2.GeoRegion = geoAndManagementInfoElement.GeoRegion;
				geoAndManagementInfo2.ServiceType = (AbsServiceType)geoAndManagementInfoElement.ServiceType;
				geoAndManagementInfo = geoAndManagementInfo2;
			}
			else if (child is AbsStorageAccountCredPoolElement element2)
			{
				list.Add(AbsStorageAccountCredPool.Deserialize(element2));
			}
		}
		return new AbsStorageAccountPool(geoAndManagementInfo, list);
	}

	internal void Serialize(SerializationWriter writer)
	{
		AbsStorageAccountPoolElement element = new AbsStorageAccountPoolElement();
		writer.WriteStart(element);
		GeoAndManagementInfoElement geoAndManagementInfoElement = new GeoAndManagementInfoElement();
		geoAndManagementInfoElement.GeoRegion = GeoAndManagementInfo.GeoRegion;
		geoAndManagementInfoElement.ServiceType = (uint)GeoAndManagementInfo.ServiceType;
		GeoAndManagementInfoElement element2 = geoAndManagementInfoElement;
		writer.Write(element2);
		foreach (AbsStorageAccountCredPool value in _credPools.Values)
		{
			value.Serialize(writer);
		}
		writer.WriteEnd(element);
	}

	public bool Equals(AbsStorageAccountPool other)
	{
		if (other != null && GeoAndManagementInfo.Equals(other.GeoAndManagementInfo))
		{
			return _credPools.Values.OrderBy((AbsStorageAccountCredPool p) => CreatePolicyKey(p.Policy)).SequenceEqual(other._credPools.Values.OrderBy((AbsStorageAccountCredPool p) => CreatePolicyKey(p.Policy)));
		}
		return false;
	}

	private static string CreatePolicyKey(SharedAccessAccountPolicy policy)
	{
		return string.Join(";", policy.ServicesString, policy.ResourceTypesString, policy.PermissionsString, policy.ProtocolString);
	}
}
