using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinarySerialization.BinaryLegacyFilterSerialization;

namespace Cobalt.BinarySerialization;

public static class BinaryLegacyFilterSerialization
{
	[AutoRandomFromDerived(new Type[]
	{
		typeof(LegacyFilterAll),
		typeof(LegacyFilterDataElementType),
		typeof(LegacyFilterDataElementIds),
		typeof(LegacyFilterIndexEntryIndexNodeType),
		typeof(LegacyFilterIndexHierarchy),
		typeof(LegacyFilterObjectData)
	})]
	public abstract class LegacyFilter
	{
		[AutoRandomEnum]
		public enum OperationType
		{
			[ExcludeFromRandom]
			Unknown,
			Exclude,
			AddBack
		}

		public readonly OperationType TheOperationType;

		protected LegacyFilter(OperationType theOperationType)
		{
			TheOperationType = theOperationType;
		}
	}

	[AutoRandomUsingConstructor]
	public class LegacyFilterAll : LegacyFilter
	{
		[AutoRandomConstructor]
		public LegacyFilterAll(OperationType operationType)
			: base(operationType)
		{
		}
	}

	[AutoRandomUsingConstructor]
	public class LegacyFilterDataElementType : LegacyFilter
	{
		public readonly DataElementType DataElementType;

		[AutoRandomConstructor]
		public LegacyFilterDataElementType(OperationType operationType, DataElementType dataElementType)
			: base(operationType)
		{
			DataElementType = dataElementType;
		}
	}

	[AutoRandomUsingConstructor]
	public class LegacyFilterDataElementIds : LegacyFilter
	{
		public readonly ImmutableList<DataElementId> DataElementIds;

		[AutoRandomConstructor]
		public LegacyFilterDataElementIds(OperationType operationType, ImmutableList<DataElementId> dataElementIds)
			: base(operationType)
		{
			DataElementIds = dataElementIds;
		}
	}

	[AutoRandomUsingConstructor]
	public class LegacyFilterIndexEntryIndexNodeType : LegacyFilter
	{
		public IndexNodeType IndexNodeType;

		[AutoRandomConstructor]
		public LegacyFilterIndexEntryIndexNodeType(OperationType operationType, IndexNodeType indexNodeType)
			: base(operationType)
		{
			IndexNodeType = indexNodeType;
		}
	}

	[AutoRandomUsingConstructor]
	public class LegacyFilterIndexHierarchy : LegacyFilter
	{
		public readonly IndexNodeId HierarchyRoot;

		public readonly FilterIndexHierarchy.Depth TheDepth;

		[AutoRandomConstructor]
		public LegacyFilterIndexHierarchy(OperationType operationType, IndexNodeId key, FilterIndexHierarchy.Depth depth)
			: base(operationType)
		{
			HierarchyRoot = key;
			TheDepth = depth;
		}
	}

	[AutoRandomUsingConstructor]
	public class LegacyFilterCustom : LegacyFilter
	{
		public readonly ArrayGuid CustomFilterId;

		public readonly Atom CustomFilterData;

		public static readonly ArrayGuid CustomO15EmbeddedFilter = new ArrayGuid("{A06127B2-1869-4563-A9BE-25FC141421F3}");

		public static readonly ArrayGuid PayloadDataSize = new ArrayGuid("{B6B86695-7EE9-4727-926B-BD44490AB009}");

		[AutoRandomConstructor]
		public LegacyFilterCustom(OperationType operationType, ArrayGuid customFilterId, Atom customFilterData)
			: base(operationType)
		{
			CustomFilterId = customFilterId;
			CustomFilterData = customFilterData;
		}
	}

	[AutoRandomUsingConstructor]
	public class LegacyFilterObjectData : LegacyFilter
	{
		[AutoRandomConstructor]
		public LegacyFilterObjectData(OperationType operationType)
			: base(operationType)
		{
		}
	}

	[AutoRandomUsingConstructor]
	public class LegacyFilterUnknown : LegacyFilter
	{
		[AutoRandomConstructor]
		public LegacyFilterUnknown(OperationType operationType)
			: base(operationType)
		{
		}
	}

	public enum QueryChangesFilterType
	{
		All = 1,
		DataElementType,
		StorageIndexReferencedDEs,
		ContextAndCell,
		Custom,
		DataElementIds,
		IndexHierarchy,
		ObjectData,
		IndexEntryKeyType
	}

	public const uint StreamObjectType = 71u;

	public static LegacyFilter.OperationType FilterOperationFromBinary(ulong filterOperationId)
	{
		if ((long)filterOperationId <= 1L && (long)filterOperationId >= 0L)
		{
			switch (filterOperationId)
			{
			case 0uL:
				return LegacyFilter.OperationType.Exclude;
			case 1uL:
				return LegacyFilter.OperationType.AddBack;
			}
		}
		return LegacyFilter.OperationType.Unknown;
	}

	public static byte FilterOperationToBinary(LegacyFilter.OperationType operationType)
	{
		return operationType switch
		{
			LegacyFilter.OperationType.Exclude => 0, 
			LegacyFilter.OperationType.AddBack => 1, 
			_ => 99, 
		};
	}

	public static FilterIndexHierarchy.Depth DepthFromBinary(ulong filterOperationId)
	{
		if ((long)filterOperationId <= 4L && (long)filterOperationId >= 1L)
		{
			switch (filterOperationId - 1)
			{
			case 0uL:
				return FilterIndexHierarchy.Depth.TraverseNone;
			case 1uL:
				return FilterIndexHierarchy.Depth.TraverseFirstEdge;
			case 2uL:
				return FilterIndexHierarchy.Depth.SingleLevel;
			case 3uL:
				return FilterIndexHierarchy.Depth.Deep;
			}
		}
		return FilterIndexHierarchy.Depth.TraverseNone;
	}

	public static byte DepthToBinary(FilterIndexHierarchy.Depth depth)
	{
		return depth switch
		{
			FilterIndexHierarchy.Depth.TraverseNone => 1, 
			FilterIndexHierarchy.Depth.TraverseFirstEdge => 2, 
			FilterIndexHierarchy.Depth.SingleLevel => 3, 
			FilterIndexHierarchy.Depth.Deep => 4, 
			_ => 0, 
		};
	}

	public static bool IsDepthSupported(FilterIndexHierarchy.Depth depth)
	{
		switch (depth)
		{
		case FilterIndexHierarchy.Depth.TraverseNone:
		case FilterIndexHierarchy.Depth.TraverseFirstEdge:
		case FilterIndexHierarchy.Depth.SingleLevel:
		case FilterIndexHierarchy.Depth.Deep:
			return true;
		default:
			return false;
		}
	}

	public static IndexNodeType KeyTypeFromBinary(ulong keyType)
	{
		if ((long)keyType <= 9L && (long)keyType >= 1L)
		{
			switch (keyType - 1)
			{
			case 0uL:
				return IndexNodeType.Root;
			case 1uL:
				return IndexNodeType.CellId;
			case 2uL:
				return IndexNodeType.RevisionId;
			case 3uL:
				return IndexNodeType.Generic;
			case 4uL:
				return IndexNodeType.StreamIndex;
			case 5uL:
				return IndexNodeType.DictionaryStorageObject;
			case 6uL:
				return IndexNodeType.ExpiryDictionaryKeyIndexNode;
			case 7uL:
				return IndexNodeType.ExpiryDictionaryExpiryIndexNode;
			case 8uL:
				return IndexNodeType.ExpiryDictionaryStorageObjectNode;
			}
		}
		return IndexNodeType.Nil;
	}

	public static byte KeyTypeToBinary(IndexNodeType indexNodeType)
	{
		return indexNodeType switch
		{
			IndexNodeType.Root => 1, 
			IndexNodeType.CellId => 2, 
			IndexNodeType.RevisionId => 3, 
			IndexNodeType.Generic => 4, 
			IndexNodeType.StreamIndex => 5, 
			IndexNodeType.DictionaryStorageObject => 6, 
			IndexNodeType.ExpiryDictionaryKeyIndexNode => 7, 
			IndexNodeType.ExpiryDictionaryExpiryIndexNode => 8, 
			IndexNodeType.ExpiryDictionaryStorageObjectNode => 9, 
			_ => 0, 
		};
	}

	public static void Serialize(LegacyFilter legacyFilter, StreamObjectWriter streamObjectWriter)
	{
		QueryChangesFilterSO queryChangesFilterSO = new QueryChangesFilterSO();
		queryChangesFilterSO.FilterOperation = FilterOperationToBinary(legacyFilter.TheOperationType);
		QueryChangesFilterSO queryChangesFilterSO2 = queryChangesFilterSO;
		if (legacyFilter is LegacyFilterAll)
		{
			queryChangesFilterSO2.PersistedFilterType = 1uL;
			streamObjectWriter.Write(queryChangesFilterSO2);
		}
		else if (legacyFilter is LegacyFilterDataElementType)
		{
			queryChangesFilterSO2.PersistedFilterType = 2uL;
			streamObjectWriter.Write(queryChangesFilterSO2);
			LegacyFilterDataElementType legacyFilterDataElementType = legacyFilter as LegacyFilterDataElementType;
			FilterArgDataElementTypeSO filterArgDataElementTypeSO = new FilterArgDataElementTypeSO();
			filterArgDataElementTypeSO.DataElementType = BinaryDataElementType.ToBinaryId(legacyFilterDataElementType.DataElementType);
			FilterArgDataElementTypeSO streamObject = filterArgDataElementTypeSO;
			streamObjectWriter.WriteSingle(streamObject);
		}
		else if (legacyFilter is LegacyFilterCustom)
		{
			queryChangesFilterSO2.PersistedFilterType = 5uL;
			streamObjectWriter.Write(queryChangesFilterSO2);
			LegacyFilterCustom legacyFilterCustom = legacyFilter as LegacyFilterCustom;
			FilterArgCustomFilterSO filterArgCustomFilterSO = new FilterArgCustomFilterSO();
			filterArgCustomFilterSO.CustomFilterId = legacyFilterCustom.CustomFilterId;
			filterArgCustomFilterSO.CustomFilterData = legacyFilterCustom.CustomFilterData;
			FilterArgCustomFilterSO streamObject2 = filterArgCustomFilterSO;
			streamObjectWriter.WriteSingle(streamObject2);
		}
		else if (legacyFilter is LegacyFilterDataElementIds)
		{
			queryChangesFilterSO2.PersistedFilterType = 6uL;
			streamObjectWriter.Write(queryChangesFilterSO2);
			LegacyFilterDataElementIds legacyFilterDataElementIds = legacyFilter as LegacyFilterDataElementIds;
			FilterArgDataElementIdsSO filterArgDataElementIdsSO = new FilterArgDataElementIdsSO();
			filterArgDataElementIdsSO.DataElementIds = legacyFilterDataElementIds.DataElementIds;
			FilterArgDataElementIdsSO streamObject3 = filterArgDataElementIdsSO;
			streamObjectWriter.WriteSingle(streamObject3);
		}
		else if (legacyFilter is LegacyFilterIndexEntryIndexNodeType)
		{
			queryChangesFilterSO2.PersistedFilterType = 9uL;
			streamObjectWriter.Write(queryChangesFilterSO2);
			LegacyFilterIndexEntryIndexNodeType legacyFilterIndexEntryIndexNodeType = legacyFilter as LegacyFilterIndexEntryIndexNodeType;
			FilterArgIndexEntryKeyTypeSO filterArgIndexEntryKeyTypeSO = new FilterArgIndexEntryKeyTypeSO();
			filterArgIndexEntryKeyTypeSO.KeyType = KeyTypeToBinary(legacyFilterIndexEntryIndexNodeType.IndexNodeType);
			FilterArgIndexEntryKeyTypeSO streamObject4 = filterArgIndexEntryKeyTypeSO;
			streamObjectWriter.WriteSingle(streamObject4);
		}
		else if (legacyFilter is LegacyFilterIndexHierarchy)
		{
			queryChangesFilterSO2.PersistedFilterType = 7uL;
			streamObjectWriter.Write(queryChangesFilterSO2);
			LegacyFilterIndexHierarchy legacyFilterIndexHierarchy = legacyFilter as LegacyFilterIndexHierarchy;
			FilterArgIndexHierarchySO filterArgIndexHierarchySO = new FilterArgIndexHierarchySO();
			filterArgIndexHierarchySO.QueryDepth = DepthToBinary(legacyFilterIndexHierarchy.TheDepth);
			filterArgIndexHierarchySO.RootIndexKey = legacyFilterIndexHierarchy.HierarchyRoot.BinarySerialize();
			FilterArgIndexHierarchySO streamObject5 = filterArgIndexHierarchySO;
			streamObjectWriter.WriteSingle(streamObject5);
		}
		else
		{
			if (!(legacyFilter is LegacyFilterObjectData))
			{
				throw new ArgumentException("No serialization case for filter argument");
			}
			queryChangesFilterSO2.PersistedFilterType = 8uL;
			streamObjectWriter.Write(queryChangesFilterSO2);
		}
		streamObjectWriter.WriteEnd(queryChangesFilterSO2);
	}

	public static LegacyFilter Deserialize(StreamObjectParser parser)
	{
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 71u);
		QueryChangesFilterSO queryChangesFilterSO = streamObjectParser.SeekNext<QueryChangesFilterSO>(71u);
		LegacyFilter result;
		switch ((QueryChangesFilterType)checked((int)queryChangesFilterSO.PersistedFilterType))
		{
		case QueryChangesFilterType.All:
			result = new LegacyFilterAll(FilterOperationFromBinary(queryChangesFilterSO.FilterOperation));
			break;
		case QueryChangesFilterType.DataElementType:
		{
			FilterArgDataElementTypeSO filterArgDataElementTypeSO = streamObjectParser.SeekNext<FilterArgDataElementTypeSO>(87u);
			result = new LegacyFilterDataElementType(FilterOperationFromBinary(queryChangesFilterSO.FilterOperation), BinaryDataElementType.ToDataElementId(filterArgDataElementTypeSO.DataElementType));
			break;
		}
		case QueryChangesFilterType.Custom:
		{
			FilterArgCustomFilterSO filterArgCustomFilterSO = streamObjectParser.SeekNext<FilterArgCustomFilterSO>(80u);
			result = new LegacyFilterCustom(FilterOperationFromBinary(queryChangesFilterSO.FilterOperation), filterArgCustomFilterSO.CustomFilterId, filterArgCustomFilterSO.CustomFilterData);
			break;
		}
		case QueryChangesFilterType.DataElementIds:
		{
			FilterArgDataElementIdsSO filterArgDataElementIdsSO = streamObjectParser.SeekNext<FilterArgDataElementIdsSO>(84u);
			result = new LegacyFilterDataElementIds(FilterOperationFromBinary(queryChangesFilterSO.FilterOperation), filterArgDataElementIdsSO.DataElementIds);
			break;
		}
		case QueryChangesFilterType.IndexEntryKeyType:
		{
			FilterArgIndexEntryKeyTypeSO filterArgIndexEntryKeyTypeSO = streamObjectParser.SeekNext<FilterArgIndexEntryKeyTypeSO>(143u);
			result = new LegacyFilterIndexEntryIndexNodeType(FilterOperationFromBinary(queryChangesFilterSO.FilterOperation), KeyTypeFromBinary(filterArgIndexEntryKeyTypeSO.KeyType));
			break;
		}
		case QueryChangesFilterType.IndexHierarchy:
		{
			FilterArgIndexHierarchySO filterArgIndexHierarchySO = streamObjectParser.SeekNext<FilterArgIndexHierarchySO>(96u);
			result = new LegacyFilterIndexHierarchy(FilterOperationFromBinary(queryChangesFilterSO.FilterOperation), IndexNodeId.BinaryDeserialize(filterArgIndexHierarchySO.RootIndexKey), DepthFromBinary(filterArgIndexHierarchySO.QueryDepth));
			break;
		}
		case QueryChangesFilterType.ObjectData:
			result = new LegacyFilterObjectData(FilterOperationFromBinary(queryChangesFilterSO.FilterOperation));
			break;
		default:
			result = new LegacyFilterUnknown(FilterOperationFromBinary(queryChangesFilterSO.FilterOperation));
			break;
		}
		streamObjectParser.MoveToEnd();
		return result;
	}
}
