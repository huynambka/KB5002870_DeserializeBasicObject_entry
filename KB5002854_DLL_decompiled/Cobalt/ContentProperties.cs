using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.BlobStorage;
using Cobalt.Serialization;

namespace Cobalt;

public static class ContentProperties
{
	private static readonly Guid UpdatePropertiesKillSwitch = new Guid("{B5612F7A-007B-477E-92BC-46D34754E1BF}");

	public static IList<ContentProperty> GetProperties(IEnumerable<ContentPropertyNamespaceAndId> keys, DateTime? removeWithExpiryBefore, ISortedDictionary<BinaryId, BxStore.IndexValueAndBsn> index)
	{
		List<ContentProperty> list = new List<ContentProperty>();
		foreach (ContentPropertyNamespaceAndId key in keys)
		{
			if (index.TryGetValue(key.ToBinaryId, out var value))
			{
				ContentProperty contentProperty = CobaltSerializable.Deserialize<ContentProperty>(value.Value.ValueData);
				if (!removeWithExpiryBefore.HasValue || !contentProperty.ExpiryTime.HasValue || contentProperty.ExpiryTime.Value > removeWithExpiryBefore.Value)
				{
					list.Add(contentProperty);
				}
			}
		}
		return list;
	}

	public static void UpdateProperties(IReadOnlyList<ContentProperty> propertyUpdates, DateTime? removeWithExpiryBefore, IWriteableBxIndex index, bool isExtendedCoherencyUpdate)
	{
		propertyUpdates = propertyUpdates ?? ((IReadOnlyList<ContentProperty>)new ContentProperty[0]);
		HashSet<BinaryId> hashSet = new HashSet<BinaryId>();
		ContentPropertyNamespaceAndId fullId = default(ContentPropertyNamespaceAndId);
		foreach (KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> item in index)
		{
			ref ContentPropertyNamespaceAndId reference = ref fullId;
			reference = new ContentPropertyNamespaceAndId(item.Key);
			if (propertyUpdates.Any((ContentProperty x) => x.FullId == fullId))
			{
				continue;
			}
			if (!KillSwitch.IsActive(UpdatePropertiesKillSwitch, "4/10/2018", "UpdatePropertiesKillSwitch"))
			{
				if (item.Value.Value.ValueData == null)
				{
					hashSet.Add(item.Key);
					continue;
				}
				ContentProperty contentProperty = CobaltSerializable.Deserialize<ContentProperty>(item.Value.Value.ValueData);
				if ((!isExtendedCoherencyUpdate && contentProperty.ContentPropertyRetention != ContentPropertyRetention.KeepOnContentChange) || (contentProperty.ExpiryTime.HasValue && removeWithExpiryBefore.HasValue && contentProperty.ExpiryTime < removeWithExpiryBefore))
				{
					hashSet.Add(item.Key);
				}
			}
			else
			{
				ContentProperty contentProperty2 = CobaltSerializable.Deserialize<ContentProperty>(item.Value.Value.ValueData);
				if ((!isExtendedCoherencyUpdate && contentProperty2.ContentPropertyRetention != ContentPropertyRetention.KeepOnContentChange) || (contentProperty2.ExpiryTime.HasValue && removeWithExpiryBefore.HasValue && contentProperty2.ExpiryTime < removeWithExpiryBefore))
				{
					hashSet.Add(item.Key);
				}
			}
		}
		foreach (ContentProperty propertyUpdate in propertyUpdates)
		{
			index[propertyUpdate.FullId.ToBinaryId] = new BxStore.IndexValueAndBsn(new BxStore.IndexValue(CobaltSerializable.Serialize(propertyUpdate)), index.AllocateBsn());
		}
		foreach (BinaryId item2 in hashSet)
		{
			index.Remove(item2);
		}
	}
}
