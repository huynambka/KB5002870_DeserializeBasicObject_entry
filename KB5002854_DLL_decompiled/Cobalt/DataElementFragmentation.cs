using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;

namespace Cobalt;

public static class DataElementFragmentation
{
	public static bool CanFragmentDataElement(DataElement dataElement)
	{
		if (!(dataElement is ObjectGroup))
		{
			return dataElement is ObjectDataBlob;
		}
		return true;
	}

	public static bool ShouldFragmentDataElement(DataElement dataElement, ulong fragmentSize, Func<ObjectStateInObjectGroup, BlobTag> objectGroupStateSelector, Func<ObjectDataBlobState, BlobTag> objectDataBlobStateSelector)
	{
		if (dataElement is ObjectGroup objectGroup)
		{
			if (objectGroup.TotalPayloadSize > fragmentSize)
			{
				return true;
			}
			if (objectGroupStateSelector != null)
			{
				return ((IEnumerable<ObjectStateInObjectGroup>)objectGroup.ObjectStates).Any((ObjectStateInObjectGroup objectState) => objectGroupStateSelector(objectState) != BlobTag.General);
			}
			return false;
		}
		if (dataElement is ObjectDataBlob objectDataBlob)
		{
			return objectDataBlob.TotalObjectDataSize != 0;
		}
		return false;
	}

	public static ICollection<Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>> FragmentDataElement(DataElement dataElement, ulong fragmentSize, Func<ObjectStateInObjectGroup, BlobTag> objectGroupStateSelector, Func<ObjectDataBlobState, BlobTag> objectDataBlobStateSelector)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (!ShouldFragmentDataElement(dataElement, fragmentSize, objectGroupStateSelector, objectDataBlobStateSelector))
		{
			return new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>[1]
			{
				new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>(BlobTag.General, new Tuple<DataElement, FragmentReason>[1]
				{
					new Tuple<DataElement, FragmentReason>(dataElement, FragmentReason.Nil)
				})
			};
		}
		if (dataElement is ObjectGroup objectGroup)
		{
			ObjectGroupFragment.FragmentsForStatesBuilder fragmentsForStatesBuilder = new ObjectGroupFragment.FragmentsForStatesBuilder(objectGroup, fragmentSize);
			ObjectGroupFragment.FragmentsForStatesBuilder fragmentsForStatesBuilder2 = new ObjectGroupFragment.FragmentsForStatesBuilder(objectGroup, fragmentSize);
			ObjectGroupFragment.FragmentsForStatesBuilder fragmentsForStatesBuilder3 = new ObjectGroupFragment.FragmentsForStatesBuilder(objectGroup, fragmentSize);
			ObjectGroupFragment.FragmentsForStatesBuilder fragmentsForStatesBuilder4 = new ObjectGroupFragment.FragmentsForStatesBuilder(objectGroup, fragmentSize);
			ImmutableList<ObjectStateInObjectGroup> sortedObjectStates = objectGroup.GetSortedObjectStates();
			Enumerator<ObjectStateInObjectGroup> enumerator = sortedObjectStates.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ObjectStateInObjectGroup current = enumerator.Current;
					switch (objectGroupStateSelector?.Invoke(current) ?? BlobTag.General)
					{
					case BlobTag.HashedData:
						fragmentsForStatesBuilder2.AddObjectState(current);
						fragmentsForStatesBuilder.ExcludeObject(current.ObjectPartitionId);
						break;
					case BlobTag.LeafOrOdbData:
						fragmentsForStatesBuilder3.AddObjectState(current);
						fragmentsForStatesBuilder.ExcludeObject(current.ObjectPartitionId);
						break;
					case BlobTag.HashedData | BlobTag.LeafOrOdbData:
						fragmentsForStatesBuilder4.AddObjectState(current);
						fragmentsForStatesBuilder.ExcludeObject(current.ObjectPartitionId);
						break;
					default:
						throw new NotSupportedException();
					case BlobTag.General:
						break;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			Enumerator<ObjectStateInObjectGroup> enumerator2 = sortedObjectStates.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					ObjectStateInObjectGroup current2 = enumerator2.Current;
					BlobTag blobTag = objectGroupStateSelector?.Invoke(current2) ?? BlobTag.General;
					if (blobTag == BlobTag.General)
					{
						fragmentsForStatesBuilder.AddObjectState(current2);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
			}
			return new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>[4]
			{
				new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>(BlobTag.General, fragmentsForStatesBuilder.FinishBuild(ensureAtLeastOne: true).SelectCollection((Tuple<ObjectGroupFragment, FragmentReason> x) => new Tuple<DataElement, FragmentReason>(x.Item1, x.Item2))),
				new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>(BlobTag.HashedData, fragmentsForStatesBuilder2.FinishBuild(ensureAtLeastOne: false).SelectCollection((Tuple<ObjectGroupFragment, FragmentReason> x) => new Tuple<DataElement, FragmentReason>(x.Item1, x.Item2))),
				new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>(BlobTag.LeafOrOdbData, fragmentsForStatesBuilder3.FinishBuild(ensureAtLeastOne: false).SelectCollection((Tuple<ObjectGroupFragment, FragmentReason> x) => new Tuple<DataElement, FragmentReason>(x.Item1, x.Item2))),
				new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>(BlobTag.HashedData | BlobTag.LeafOrOdbData, fragmentsForStatesBuilder4.FinishBuild(ensureAtLeastOne: false).SelectCollection((Tuple<ObjectGroupFragment, FragmentReason> x) => new Tuple<DataElement, FragmentReason>(x.Item1, x.Item2)))
			};
		}
		checked
		{
			if (dataElement is ObjectDataBlob objectDataBlob)
			{
				List<DataElement> list = new List<DataElement>();
				Atom data = ((ObjectDataBlobStateFullData)objectDataBlob.State).Data;
				ulong num = (ulong)data.Length;
				ulong num2 = 0uL;
				while (num2 < num)
				{
					Range range = Range.CreateFromFirstAndSize(num2, Math.Min(num - num2, fragmentSize));
					list.Add(new ObjectDataBlobFragment(dataElement.Id, dataElement.SerialNumber, dataElement.Hashes, new DataFragment(num, range, data.MakeAtom(range))));
					num2 = range.Max;
				}
				BlobTag blobTag2 = objectDataBlobStateSelector?.Invoke(objectDataBlob.State) ?? BlobTag.General;
				FragmentReason reason = ((list.Count > 1) ? FragmentReason.OverQuota : FragmentReason.Nil);
				if (blobTag2 == BlobTag.General)
				{
					return new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>[1]
					{
						new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>(BlobTag.General, list.SelectCollection((DataElement x) => new Tuple<DataElement, FragmentReason>(x, reason)))
					};
				}
				Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> tuple = new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>(BlobTag.General, new Tuple<DataElement, FragmentReason>[1]
				{
					new Tuple<DataElement, FragmentReason>(new ObjectDataBlobFragment(dataElement.Id, dataElement.SerialNumber, objectDataBlob.Hashes, new ObjectDataBlobStateExcludedData(objectDataBlob.State.StateSize)), FragmentReason.Nil)
				});
				Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> tuple2 = new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>(blobTag2, list.SelectCollection((DataElement x) => new Tuple<DataElement, FragmentReason>(x, reason)));
				return new Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>[2] { tuple, tuple2 };
			}
			throw new NotSupportedException();
		}
	}

	public static IList<DataElement> FragmentDataElement(DataElement dataElement, ulong fragmentSize)
	{
		List<DataElement> list = new List<DataElement>();
		ICollection<Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>> collection = FragmentDataElement(dataElement, fragmentSize, null, null);
		foreach (Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> item in collection)
		{
			if (item.Item1 != BlobTag.General && item.Item2.Count != 0)
			{
				throw new CatastrophicBugException("All fragments should be put into BlobTag.General bucket");
			}
			foreach (Tuple<DataElement, FragmentReason> item2 in item.Item2)
			{
				if (item2.Item2 != FragmentReason.OverQuota && item2.Item2 != FragmentReason.Nil)
				{
					throw new CatastrophicBugException();
				}
				list.Add(item2.Item1);
			}
		}
		return list;
	}
}
