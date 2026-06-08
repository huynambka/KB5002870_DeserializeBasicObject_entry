using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AbsBlobStore;

public class BlobStoreCapacityConfig
{
	private const string CapacityConfigFailedAbsAlertTypeId = "AbsCapacityConfigLoadFailed";

	private List<CapacityUnit> _capacityUnits;

	internal BlobStoreCapacityConfig()
	{
	}

	internal BlobStoreCapacityConfig(Dictionary<string, ulong> capacities, IList<BlobStorageAccountGroup> storageAccountGroups, ulong maxAllowedFilledSize)
		: this(capacities, null, storageAccountGroups, maxAllowedFilledSize)
	{
	}

	internal BlobStoreCapacityConfig(Dictionary<string, ulong> capacities, HashSet<string> blockedStorageAccounts, IList<BlobStorageAccountGroup> storageAccountGroups, ulong maxAllowedFilledSize)
	{
		int num = storageAccountGroups.Sum((BlobStorageAccountGroup group) => group.StorageAccounts.Count);
		if (capacities.Count < num)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Capacity metrics doesn't match storage account group count: [{0}] [{1}]", new object[2] { capacities.Count, num });
			HostServices.Singleton.RaiseEscalation("AbsCapacityConfigLoadFailed", "MismatchedFreeCapacityMetrics_DefaultToRandomStorageAccountSelection", text);
			throw new InvalidOperationException(text);
		}
		IList<string> list = VerifyCapacityMetrics(capacities, storageAccountGroups);
		if (list.Count != 0)
		{
			string text2 = string.Join(",", list);
			HostServices.Singleton.RaiseEscalation("AbsCapacityConfigLoadFailed", "MissingCapacityMetrics_DefaultToRandomStorageAccountSelection", "Capacity metrics missing for storage accounts", new Dictionary<string, string> { { "MissingAccounts", text2 } });
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { "Capacity metrics missing for storage accounts", text2 }));
		}
		ulong num2 = 0uL;
		HashSet<int> hashSet = new HashSet<int>();
		checked
		{
			for (int num3 = 0; num3 < storageAccountGroups.Count; num3++)
			{
				BlobStorageAccountGroup blobStorageAccountGroup = storageAccountGroups[num3];
				if (blockedStorageAccounts != null && blockedStorageAccounts.Count > 0 && blobStorageAccountGroup.StorageAccounts.Any((string acc) => blockedStorageAccounts.Contains(acc)))
				{
					hashSet.Add(num3);
				}
				else
				{
					num2 += GetMinFreeCapacity(capacities, blobStorageAccountGroup, maxAllowedFilledSize);
				}
			}
			if (num2 == 0)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "Total free capacities across {0} storage accounts is 0.", new object[1] { storageAccountGroups.Count });
				HostServices.Singleton.RaiseEscalation("AbsCapacityConfigLoadFailed", "NoFreeCapacityInStorageAccountPool_DefaultToRandomStorageAccountSelection", text3);
				throw new InvalidOperationException(text3);
			}
			List<CapacityUnit> list2 = new List<CapacityUnit>();
			double num4 = 0.0;
			for (int num5 = 0; num5 < storageAccountGroups.Count; num5++)
			{
				BlobStorageAccountGroup blobStorageAccountGroup2 = storageAccountGroups[num5];
				string accountIndexLocator = AbsInfo.GetAccountIndexLocator(num5);
				string text4 = string.Join(",", blobStorageAccountGroup2.StorageAccounts);
				if (hashSet.Contains(num5))
				{
					Log.WriteTag(19969159u, Log.Tag.BlobStore, Log.Level.Info, "[Group={0}] [StorageAccountPair={1}] is blocked for writes.", accountIndexLocator, text4);
					continue;
				}
				double num6 = (double)GetMinFreeCapacity(capacities, blobStorageAccountGroup2, maxAllowedFilledSize) / (double)num2;
				if (num6 == 0.0)
				{
					Log.WriteTag(19969160u, Log.Tag.BlobStore, Log.Level.Warning, "[Group={0}] [StorageAccountPair={1}] is full.", accountIndexLocator, text4);
					continue;
				}
				list2.Add(new CapacityUnit(num4, num5));
				Log.WriteTag(19969161u, Log.Tag.BlobStore, Log.Level.Info, "Capacity units: [Group={0}] [StorageAccountPair={1}] : [WriteBlobPercentage={2:F3}]", accountIndexLocator, text4, num6 * 100.0);
				num4 += num6;
			}
			if (list2.Count > 0)
			{
				_capacityUnits = list2;
			}
		}
	}

	public static BlobStoreCapacityConfig CreateConfig(Dictionary<string, ulong> capacities, HashSet<string> blockedStorageAccounts, AbsContainerPoolPair storagePool, ulong maxAllowedFilledSize)
	{
		List<BlobStorageAccountGroup> list = new List<BlobStorageAccountGroup>();
		List<AbsContainer> list2 = storagePool.PrimaryPool.Containers.ToList();
		List<AbsContainer> list3 = storagePool.DRPool.Containers.ToList();
		if (list2.Count != list3.Count)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "StoragePool has mismatched [PrimaryContainerCount={0}] and [DRContainerCount={1}]", new object[2] { list2.Count, list3.Count }), "storagePool");
		}
		for (int i = 0; i < list2.Count; i = checked(i + 1))
		{
			BlobStorageAccountGroup blobStorageAccountGroup = new BlobStorageAccountGroup();
			blobStorageAccountGroup.StorageAccounts = new string[2]
			{
				list2[i].StorageAccountName(),
				list3[i].StorageAccountName()
			};
			BlobStorageAccountGroup item = blobStorageAccountGroup;
			list.Add(item);
		}
		return new BlobStoreCapacityConfig(capacities, blockedStorageAccounts, list, maxAllowedFilledSize);
	}

	public int GetRandomStorageAccountGroupIndex()
	{
		double pivot = (double)Rand.RandUInt32(uint.MaxValue) / 4294967295.0;
		return GetStorageAccountGroupIndex(pivot);
	}

	public int GetStorageAccountGroupIndex(double pivot)
	{
		if (_capacityUnits == null)
		{
			return -1;
		}
		CapacityUnit item = new CapacityUnit(pivot, -1);
		int num = _capacityUnits.BinarySearch(item);
		if (num < 0)
		{
			num = ~num;
			if (num > 0)
			{
				num = checked(num - 1);
			}
		}
		return _capacityUnits[num].Index;
	}

	private static IList<string> VerifyCapacityMetrics(Dictionary<string, ulong> capacities, IEnumerable<BlobStorageAccountGroup> storageAccountGroups)
	{
		List<string> list = new List<string>();
		foreach (BlobStorageAccountGroup storageAccountGroup in storageAccountGroups)
		{
			foreach (string storageAccount in storageAccountGroup.StorageAccounts)
			{
				if (!capacities.ContainsKey(storageAccount))
				{
					list.Add(storageAccount);
				}
			}
		}
		return list;
	}

	private static ulong GetMinFreeCapacity(Dictionary<string, ulong> capacities, BlobStorageAccountGroup group, ulong maxAllowedFilledSize)
	{
		ulong num = ulong.MaxValue;
		foreach (string storageAccount in group.StorageAccounts)
		{
			ulong num2 = capacities[storageAccount];
			ulong num3 = ((num2 >= maxAllowedFilledSize) ? 0 : checked(maxAllowedFilledSize - num2));
			if (num3 < num)
			{
				num = num3;
			}
		}
		return num;
	}
}
