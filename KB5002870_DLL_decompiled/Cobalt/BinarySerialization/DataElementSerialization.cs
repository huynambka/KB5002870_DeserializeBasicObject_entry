using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

namespace Cobalt.BinarySerialization;

public static class DataElementSerialization
{
	private struct SerializerInfo
	{
		public delegate void Serialize(DataElement dataElement, StreamObjectWriter streamObjectWriter);

		public delegate DataElement Deserialize(StreamObjectParser parser, DataElementId id, SerialNumber serialNumber);

		public readonly DataElementType type;

		public readonly Serialize serialize;

		public readonly Deserialize deserialize;

		public SerializerInfo(DataElementType type, Serialize serialize, Deserialize deserialize)
		{
			this.type = type;
			this.serialize = serialize;
			this.deserialize = deserialize;
		}
	}

	public const uint StreamObjectType = 1u;

	private static readonly SerializerInfo[] SerializationInfo = new SerializerInfo[9]
	{
		new SerializerInfo(DataElementType.StorageIndex, SerializeStorageIndexCore, DeserializeStorageIndexCore),
		new SerializerInfo(DataElementType.StorageManifest, SerializeStorageManifestCore, DeserializeStorageManifestCore),
		new SerializerInfo(DataElementType.CellManifest, SerializeCellManifestCore, DeserializeCellManifestCore),
		new SerializerInfo(DataElementType.RevisionManifest, SerializeRevisionManifestCore, DeserializeRevisionManifestCore),
		new SerializerInfo(DataElementType.ObjectGroup, SerializeObjectGroupCore, DeserializeObjectGroupCore),
		new SerializerInfo(DataElementType.ObjectGroupFragment, SerializeObjectGroupFragmentCore, null),
		new SerializerInfo(DataElementType.ObjectDataBlob, SerializeObjectDataBlobCore, DeserializeObjectDataBlobCore),
		new SerializerInfo(DataElementType.ObjectDataBlobFragment, SerializeObjectDataBlobFragmentCore, null),
		new SerializerInfo(DataElementType.DataElementFragment, SerializeDataElementFragmentCore, DeserializeDataElementFragmentCore)
	};

	public static List<BinaryDataElementFragment> ConvertDataElementFragmentToBinary(DataElementFragment fragment)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		StreamObjectWriter streamObjectWriter = new StreamObjectWriter(atomBuilder);
		Serialize(fragment, streamObjectWriter, internalFragmentSerialization: true);
		RangeSet.Builder builderDataFromFragment = new RangeSet.Builder();
		RangeSet.Builder builderSerializationData = new RangeSet.Builder();
		Atom atom = atomBuilder.FinishBuild(delegate(Atom atom2, Range range2)
		{
			AtomBuilderFinishHelper(atom2, range2, builderDataFromFragment, builderSerializationData);
		});
		RangeSet rangeSet = builderDataFromFragment.FinishBuild();
		RangeSet rangeSet2 = builderSerializationData.FinishBuild();
		checked
		{
			if (rangeSet2.Ranges.Count == 0 || rangeSet2.Ranges[0].First != 0 || rangeSet2.Ranges[rangeSet2.Ranges.Count - 1].Max != (ulong)atom.Length)
			{
				throw new CatastrophicBugException("Internal error in ConvertDataElementFragmentToBinary");
			}
			Range range = rangeSet2.Ranges[rangeSet2.Ranges.Count - 1];
			if (rangeSet.IsNil)
			{
				rangeSet = new RangeSet(rangeSet2.Ranges[0]);
			}
			RangeSet.Builder builder = new RangeSet.Builder(rangeSet);
			foreach (Range range2 in rangeSet.Ranges)
			{
				builder.AddRange(range2);
				builder.AddRange(rangeSet2.FindAdjacentToLeft(range2));
				if (range2.IsAdjacent(range))
				{
					builder.AddRange(range);
				}
			}
			RangeSet rangeSet3 = builder.FinishBuild();
			List<BinaryDataElementFragment> list = new List<BinaryDataElementFragment>();
			foreach (Range range3 in rangeSet3.Ranges)
			{
				BinaryDataElementFragment item = new BinaryDataElementFragment(DataElementId.New(), SerialNumber.New(), fragment.FragmentOf, new FragmentDescriptor((ulong)atom.Length, range3), atom.MakeAtom(range3));
				list.Add(item);
			}
			return list;
		}
	}

	public static void GetOdbDataPayloadInfoFromFirstBinaryFragment(BinaryDataElementFragment firstBinaryOdbFragment, out ulong dataPosition, out ulong dataLength)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(firstBinaryOdbFragment.Data.FragmentData);
		StreamObjectParser.ReadHeader(cobaltBinaryReader, out var objectParseType, out var streamObjectTypeId, out var dataLengthInBytes);
		if (objectParseType != StreamObjectParser.ObjectParseType.CompoundBegin || streamObjectTypeId != 1)
		{
			throw new ArgumentOutOfRangeException();
		}
		checked
		{
			cobaltBinaryReader.SeekForward((long)dataLengthInBytes);
			StreamObjectParser.ReadHeader(cobaltBinaryReader, out objectParseType, out streamObjectTypeId, out dataLengthInBytes);
			if (objectParseType != StreamObjectParser.ObjectParseType.Singleton || streamObjectTypeId != 2)
			{
				throw new ArgumentOutOfRangeException();
			}
			dataLength = UInt64BinarySerializer.ReadFromBinary(cobaltBinaryReader);
			dataPosition = (ulong)cobaltBinaryReader.LogicalPosition;
		}
	}

	private static void AtomBuilderFinishHelper(Atom atom, Range range, RangeSet.Builder rangeDataFromFragment, RangeSet.Builder builderSerializationData)
	{
		if (atom is TaggedAtom<int>)
		{
			rangeDataFromFragment.AddRange(range);
			return;
		}
		if (atom is Atom.AtomFromAtoms)
		{
			Atom.AtomFromAtoms atomFromAtoms = (Atom.AtomFromAtoms)atom;
			{
				foreach (ValueTuple<Atom, Range> atomsAndPosition in atomFromAtoms.AtomsAndPositions)
				{
					AtomBuilderFinishHelper(atomsAndPosition.Item1, Range.CreateFromFirstAndSize(checked(range.First + atomsAndPosition.Item2.First), atomsAndPosition.Item2.Length), rangeDataFromFragment, builderSerializationData);
				}
				return;
			}
		}
		if (!(atom is Atom.RepeatedByteAtom))
		{
			builderSerializationData.AddRange(range);
		}
	}

	public static void Serialize(DataElement dataElement, StreamObjectWriter streamObjectWriter, bool internalFragmentSerialization = false)
	{
		DataElementFragment dataElementFragment = dataElement as DataElementFragment;
		if (!internalFragmentSerialization && dataElementFragment != null)
		{
			throw new ArgumentException("Serialize does not support DataElementFragment");
		}
		SerializerInfo serializerInfo = Array.Find(SerializationInfo, (SerializerInfo info) => info.type == dataElement.Type);
		if (serializerInfo.type == DataElementType.Nil)
		{
			throw new NotSupportedException("Binary serialization not implemented for this DE type.");
		}
		DataElementSO dataElementSO = new DataElementSO();
		if (dataElementFragment != null)
		{
			dataElementSO.DataElementId = dataElementFragment.FragmentOf;
			dataElementSO.SerialNumber = dataElementFragment.SerialNumberOf;
			dataElementSO.DataElementType = BinaryDataElementType.ToBinaryId(dataElementFragment.FragmentOfDataElementType);
		}
		else
		{
			dataElementSO.DataElementId = dataElement.Id;
			dataElementSO.SerialNumber = dataElement.SerialNumber;
			dataElementSO.DataElementType = BinaryDataElementType.ToBinaryId(serializerInfo.type);
		}
		streamObjectWriter.Write(dataElementSO);
		DataElementHashSO streamObject = new DataElementHashSO();
		DataElementHash hash = dataElement.Hashes.GetHash(HashingScheme.WindowsBranchCache);
		if (!hash.IsNil)
		{
			streamObject.SetHash(hash);
			streamObjectWriter.WriteSingle(streamObject);
		}
		serializerInfo.serialize(dataElement, streamObjectWriter);
		streamObjectWriter.WriteEnd(dataElementSO);
	}

	public static DataElement Deserialize(StreamObjectParser parser)
	{
		return Deserialize(parser, null);
	}

	public static DataElement Deserialize(Atom atom, SerialNumber? serialNumberToUse)
	{
		StreamObjectParser parser = new StreamObjectParser(atom, 1u);
		return Deserialize(parser, serialNumberToUse);
	}

	public static DataElement Deserialize(StreamObjectParser parser, SerialNumber? serialNumberToUse)
	{
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 1u);
		DataElementSO dataElementSO = streamObjectParser.SeekNext<DataElementSO>(1u);
		DataElementType typeToFind = BinaryDataElementType.ToDataElementId(dataElementSO.DataElementType);
		SerializerInfo serializerInfo = Array.Find(SerializationInfo, (SerializerInfo info) => info.type == typeToFind);
		if (serializerInfo.type == DataElementType.Nil)
		{
			throw new NotSupportedException("Binary deserialization not implemented for this DE type.");
		}
		DataElement result = serializerInfo.deserialize(streamObjectParser, new DataElementId(dataElementSO.DataElementId.Value), serialNumberToUse ?? dataElementSO.SerialNumber);
		streamObjectParser.MoveToEnd();
		return result;
	}

	private static void SerializeStorageIndexCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		StorageIndex storageIndex = (StorageIndex)dataElement;
		foreach (IndexEntry indexEntry in storageIndex.IndexEntries)
		{
			switch (indexEntry.IndexNodeType)
			{
			case IndexNodeType.Root:
			{
				RootStorageManifestMappingSO rootStorageManifestMappingSO = new RootStorageManifestMappingSO();
				rootStorageManifestMappingSO.DataElementId = indexEntry.Edge.TargetNodeId.AsDataElementId;
				rootStorageManifestMappingSO.SerialNumber = indexEntry.SerialNumber;
				RootStorageManifestMappingSO streamObject3 = rootStorageManifestMappingSO;
				streamObjectWriter.WriteSingle(streamObject3);
				break;
			}
			case IndexNodeType.CellId:
			{
				CellMappingSO cellMappingSO = new CellMappingSO();
				cellMappingSO.CellId = indexEntry.IndexNodeId.AsCellId();
				cellMappingSO.DataElementId = indexEntry.Edge.TargetNodeId.AsDataElementId;
				cellMappingSO.SerialNumber = indexEntry.SerialNumber;
				CellMappingSO streamObject2 = cellMappingSO;
				streamObjectWriter.WriteSingle(streamObject2);
				break;
			}
			case IndexNodeType.RevisionId:
			{
				RevisionMappingSO revisionMappingSO = new RevisionMappingSO();
				revisionMappingSO.RevisionId = indexEntry.IndexNodeId.AsRevisionId();
				revisionMappingSO.DataElementId = indexEntry.Edge.TargetNodeId.AsDataElementId;
				revisionMappingSO.SerialNumber = indexEntry.SerialNumber;
				RevisionMappingSO streamObject = revisionMappingSO;
				streamObjectWriter.WriteSingle(streamObject);
				break;
			}
			}
		}
	}

	private static DataElement DeserializeStorageIndexCore(StreamObjectParser parser, DataElementId id, SerialNumber serialNumber)
	{
		StorageIndex.Builder builder = new StorageIndex.Builder(id, serialNumber);
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 17u:
			{
				RootStorageManifestMappingSO rootStorageManifestMappingSO = parser.Current<RootStorageManifestMappingSO>();
				builder.AddEntry(IndexEntry.ForRoot(new DataElementGraphNodeId(rootStorageManifestMappingSO.DataElementId.Value), rootStorageManifestMappingSO.SerialNumber));
				break;
			}
			case 14u:
			{
				CellMappingSO cellMappingSO = parser.Current<CellMappingSO>();
				builder.AddEntry(IndexEntry.ForCell(cellMappingSO.CellId, new DataElementId(cellMappingSO.DataElementId.Value), cellMappingSO.SerialNumber));
				break;
			}
			case 13u:
			{
				RevisionMappingSO revisionMappingSO = parser.Current<RevisionMappingSO>();
				builder.AddEntry(IndexEntry.ForRevision(new RevisionId(revisionMappingSO.RevisionId.Value), new DataElementId(revisionMappingSO.DataElementId.Value), revisionMappingSO.SerialNumber));
				break;
			}
			}
		}
		return builder.FinishBuild();
	}

	private static void SerializeStorageManifestCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		StorageManifest storageManifest = (StorageManifest)dataElement;
		StorageManifestSchemaSO storageManifestSchemaSO = new StorageManifestSchemaSO();
		storageManifestSchemaSO.SchemaId = storageManifest.SchemaId;
		streamObjectWriter.WriteSingle(storageManifestSchemaSO);
		foreach (KeyValuePair<RootId, CellId> rootCell in storageManifest.RootCells)
		{
			StorageManifestRootCellSO storageManifestRootCellSO = new StorageManifestRootCellSO();
			storageManifestRootCellSO.CellId = rootCell.Value;
			storageManifestRootCellSO.Rootid = rootCell.Key;
			StorageManifestRootCellSO streamObject = storageManifestRootCellSO;
			streamObjectWriter.WriteSingle(streamObject);
		}
	}

	private static DataElement DeserializeStorageManifestCore(StreamObjectParser parser, DataElementId id, SerialNumber serialNumber)
	{
		StorageManifest.Builder builder = new StorageManifest.Builder(id, serialNumber);
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 12u:
			{
				StorageManifestSchemaSO storageManifestSchemaSO = parser.Current<StorageManifestSchemaSO>();
				builder.SchemaId = storageManifestSchemaSO.SchemaId;
				break;
			}
			case 7u:
			{
				StorageManifestRootCellSO storageManifestRootCellSO = parser.Current<StorageManifestRootCellSO>();
				if (builder.RootCells.ContainsKey(storageManifestRootCellSO.Rootid))
				{
					throw new ErrorExceptionTag(19277275u, ErrorValue.FssHttpInvalidSerialization2);
				}
				builder.RootCells.Add(storageManifestRootCellSO.Rootid, storageManifestRootCellSO.CellId);
				break;
			}
			}
		}
		return builder.FinishBuild();
	}

	private static void SerializeCellManifestCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		CellManifest cellManifest = (CellManifest)dataElement;
		CellManifestCurrentRevisionSO cellManifestCurrentRevisionSO = new CellManifestCurrentRevisionSO();
		cellManifestCurrentRevisionSO.CurrentRevisionId = cellManifest.CurrentRevisionId;
		streamObjectWriter.WriteSingle(cellManifestCurrentRevisionSO);
	}

	private static DataElement DeserializeCellManifestCore(StreamObjectParser parser, DataElementId id, SerialNumber serialNumber)
	{
		CellManifest.Builder builder = new CellManifest.Builder(id, serialNumber);
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 11)
			{
				CellManifestCurrentRevisionSO cellManifestCurrentRevisionSO = parser.Current<CellManifestCurrentRevisionSO>();
				builder.CurrrentRevisionId = new RevisionId(cellManifestCurrentRevisionSO.CurrentRevisionId.Value);
			}
		}
		return builder.FinishBuild();
	}

	private static void SerializeRevisionManifestCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		RevisionManifest revisionManifest = (RevisionManifest)dataElement;
		RevisionManifestIdsSO revisionManifestIdsSO = new RevisionManifestIdsSO();
		revisionManifestIdsSO.RevisionId = revisionManifest.RevisionId;
		revisionManifestIdsSO.BaseRevisionId = revisionManifest.BaseRevisionId;
		streamObjectWriter.WriteSingle(revisionManifestIdsSO);
		foreach (RootAndObjectId rootObjectId in revisionManifest.RootObjectIds)
		{
			RevisionManifestRootObjectSO revisionManifestRootObjectSO = new RevisionManifestRootObjectSO();
			revisionManifestRootObjectSO.ObjectId = rootObjectId.ObjectId;
			revisionManifestRootObjectSO.RootId = rootObjectId.RootId;
			streamObjectWriter.WriteSingle(revisionManifestRootObjectSO);
		}
		Enumerator<DataElementId> enumerator2 = revisionManifest.ObjectGroupIds.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				DataElementId current2 = enumerator2.Current;
				RevisionManifestObjectGroupSO revisionManifestObjectGroupSO = new RevisionManifestObjectGroupSO();
				revisionManifestObjectGroupSO.ObjectGroupId = current2;
				streamObjectWriter.WriteSingle(revisionManifestObjectGroupSO);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private static DataElement DeserializeRevisionManifestCore(StreamObjectParser parser, DataElementId id, SerialNumber serialNumber)
	{
		RevisionManifest.Builder builder = new RevisionManifest.Builder(id, serialNumber);
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 26u:
			{
				RevisionManifestIdsSO revisionManifestIdsSO = parser.Current<RevisionManifestIdsSO>();
				builder.SetRevisionId(new RevisionId(revisionManifestIdsSO.RevisionId.Value));
				builder.SetBaseRevisionId(new RevisionId(revisionManifestIdsSO.BaseRevisionId.Value));
				break;
			}
			case 10u:
			{
				RevisionManifestRootObjectSO revisionManifestRootObjectSO = parser.Current<RevisionManifestRootObjectSO>();
				builder.SetRoot(revisionManifestRootObjectSO.RootId, revisionManifestRootObjectSO.ObjectId);
				break;
			}
			case 25u:
			{
				RevisionManifestObjectGroupSO revisionManifestObjectGroupSO = parser.Current<RevisionManifestObjectGroupSO>();
				builder.ObjectGroupIds.Add(new DataElementId(revisionManifestObjectGroupSO.ObjectGroupId.Value));
				break;
			}
			}
		}
		return builder.FinishBuild();
	}

	private static void SerializeObjectGroupCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		ObjectGroup objectGroup = (ObjectGroup)dataElement;
		SerializeObjectGroupInternal((IEnumerable<ObjectStateInObjectGroup>)objectGroup.ObjectStates, streamObjectWriter, forFragment: false);
	}

	private static void SerializeObjectGroupFragmentCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		ObjectGroupFragment objectGroupFragment = (ObjectGroupFragment)dataElement;
		SerializeObjectGroupInternal((IEnumerable<ObjectStateInObjectGroup>)objectGroupFragment.GetSortedObjectStates(), streamObjectWriter, forFragment: true);
	}

	private static void SerializeObjectGroupInternal(IEnumerable<ObjectStateInObjectGroup> objectStates, StreamObjectWriter streamObjectWriter, bool forFragment)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		StreamObjectWriter streamObjectWriter2 = new StreamObjectWriter(atomBuilder);
		ObjectGroupDeclarationsSO streamObject = new ObjectGroupDeclarationsSO();
		streamObjectWriter.Write(streamObject);
		ObjectGroupDataSO streamObject2 = new ObjectGroupDataSO();
		streamObjectWriter2.Write(streamObject2);
		bool flag = false;
		checked
		{
			foreach (ObjectStateInObjectGroup objectState in objectStates)
			{
				if (objectState.KnowsSize)
				{
					ObjectGroupObjectDeclareSO objectGroupObjectDeclareSO = new ObjectGroupObjectDeclareSO();
					objectGroupObjectDeclareSO.ObjectId = objectState.ObjectId;
					objectGroupObjectDeclareSO.PartitionId = (uint)objectState.PartitionId;
					objectGroupObjectDeclareSO.SizeOfObjectData = objectState.StateSize;
					objectGroupObjectDeclareSO.CountOfObjectRefs = (ulong)objectState.ObjectRefs.Count;
					objectGroupObjectDeclareSO.CountOfCellRefs = (ulong)objectState.CellRefs.Count;
					ObjectGroupObjectDeclareSO streamObject3 = objectGroupObjectDeclareSO;
					streamObjectWriter.WriteSingle(streamObject3);
				}
				else
				{
					ObjectGroupObjectOdbDeclareSO objectGroupObjectOdbDeclareSO = new ObjectGroupObjectOdbDeclareSO();
					objectGroupObjectOdbDeclareSO.ObjectId = objectState.ObjectId;
					objectGroupObjectOdbDeclareSO.PartitionId = (uint)objectState.PartitionId;
					objectGroupObjectOdbDeclareSO.ObjectDataBlobId = ((ObjectStateOdbData)objectState).OdbId;
					objectGroupObjectOdbDeclareSO.CountOfObjectRefs = (ulong)objectState.ObjectRefs.Count;
					objectGroupObjectOdbDeclareSO.CountOfCellRefs = (ulong)objectState.CellRefs.Count;
					ObjectGroupObjectOdbDeclareSO streamObject4 = objectGroupObjectOdbDeclareSO;
					streamObjectWriter.WriteSingle(streamObject4);
				}
				if (objectState is ObjectStateInlinedData)
				{
					ObjectGroupObjectDataSO objectGroupObjectDataSO = new ObjectGroupObjectDataSO();
					objectGroupObjectDataSO.ObjectIdReferences = objectState.ObjectRefs;
					objectGroupObjectDataSO.CellIdReferences = objectState.CellRefs;
					ObjectGroupObjectDataSO objectGroupObjectDataSO2 = objectGroupObjectDataSO;
					if (forFragment)
					{
						objectGroupObjectDataSO2.BinaryData = new TaggedAtom<int>(((ObjectStateInlinedData)objectState).Data);
					}
					else
					{
						objectGroupObjectDataSO2.BinaryData = ((ObjectStateInlinedData)objectState).Data;
					}
					streamObjectWriter2.WriteSingle(objectGroupObjectDataSO2);
				}
				else if (objectState is ObjectStateNoData || objectState is ObjectStateExcludedData)
				{
					if (forFragment)
					{
						ObjectGroupObjectDataSO objectGroupObjectDataSO3 = new ObjectGroupObjectDataSO();
						objectGroupObjectDataSO3.ObjectIdReferences = objectState.ObjectRefs;
						objectGroupObjectDataSO3.CellIdReferences = objectState.CellRefs;
						objectGroupObjectDataSO3.BinaryData = Atom.CreateZeroAtom(objectState.StateSize);
						ObjectGroupObjectDataSO streamObject5 = objectGroupObjectDataSO3;
						streamObjectWriter2.WriteSingle(streamObject5);
					}
					else
					{
						if (objectState is ObjectStateNoData)
						{
							throw new CatastrophicBugException("ObjectStateNoData in ObjectGroup (can only occur in fragments)");
						}
						ObjectGroupObjectExcludedDataSO objectGroupObjectExcludedDataSO = new ObjectGroupObjectExcludedDataSO();
						objectGroupObjectExcludedDataSO.ObjectIdReferences = objectState.ObjectRefs;
						objectGroupObjectExcludedDataSO.CellIdReferences = objectState.CellRefs;
						objectGroupObjectExcludedDataSO.ObjectDataSize = objectState.StateSize;
						ObjectGroupObjectExcludedDataSO streamObject6 = objectGroupObjectExcludedDataSO;
						streamObjectWriter2.WriteSingle(streamObject6);
					}
				}
				else if (objectState is ObjectStatePartialData)
				{
					ObjectStatePartialData objectStatePartialData = (ObjectStatePartialData)objectState;
					ulong min = objectStatePartialData.Data.FragmentRange.Min;
					ulong length = objectStatePartialData.Data.TotalSize - objectStatePartialData.Data.FragmentRange.Max;
					ObjectGroupObjectDataSO objectGroupObjectDataSO4 = new ObjectGroupObjectDataSO();
					objectGroupObjectDataSO4.ObjectIdReferences = objectState.ObjectRefs;
					objectGroupObjectDataSO4.CellIdReferences = objectState.CellRefs;
					ObjectGroupObjectDataSO objectGroupObjectDataSO5 = objectGroupObjectDataSO4;
					objectGroupObjectDataSO5.BinaryData = Atom.CreateFromAtoms(Atom.CreateZeroAtom(min), new TaggedAtom<int>(objectStatePartialData.Data.FragmentData), Atom.CreateZeroAtom(length));
					streamObjectWriter2.WriteSingle(objectGroupObjectDataSO5);
				}
				else
				{
					ObjectGroupObjectOdbDataSO objectGroupObjectOdbDataSO = new ObjectGroupObjectOdbDataSO();
					objectGroupObjectOdbDataSO.ObjectIdReferences = objectState.ObjectRefs;
					objectGroupObjectOdbDataSO.CellIdReferences = objectState.CellRefs;
					ObjectGroupObjectOdbDataSO objectGroupObjectOdbDataSO2 = objectGroupObjectOdbDataSO;
					objectGroupObjectOdbDataSO2.ObjectDataBlobId = ((ObjectStateOdbData)objectState).OdbId;
					streamObjectWriter2.WriteSingle(objectGroupObjectOdbDataSO2);
				}
				if (objectState.ChangeFrequency != ObjectChangeFrequency.Unknown)
				{
					flag = true;
				}
			}
			streamObjectWriter.WriteEnd(streamObject);
			if (flag)
			{
				ObjectGroupMetadataSO streamObject7 = new ObjectGroupMetadataSO();
				streamObjectWriter.Write(streamObject7);
				foreach (ObjectStateInObjectGroup objectState2 in objectStates)
				{
					ObjectGroupObjectMetaDataSO objectGroupObjectMetaDataSO = new ObjectGroupObjectMetaDataSO();
					objectGroupObjectMetaDataSO.ChangeFrequency = (ulong)objectState2.ChangeFrequency;
					ObjectGroupObjectMetaDataSO streamObject8 = objectGroupObjectMetaDataSO;
					streamObjectWriter.WriteSingle(streamObject8);
				}
				streamObjectWriter.WriteEnd(streamObject7);
			}
			streamObjectWriter.Flush();
			streamObjectWriter2.WriteEnd(streamObject2);
			streamObjectWriter2.Flush();
			Atom atom = atomBuilder.FinishBuild();
			streamObjectWriter.Flush();
			streamObjectWriter.Writer.WriteAtom(atom);
		}
	}

	private static DataElement DeserializeObjectGroupCore(StreamObjectParser parser, DataElementId id, SerialNumber serialNumber)
	{
		ObjectGroup.Builder builder = new ObjectGroup.Builder(id, serialNumber);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		List<ObjectPartitionId> list = new List<ObjectPartitionId>();
		List<ObjectChangeFrequency> list2 = new List<ObjectChangeFrequency>();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 6u:
			{
				DataElementHashSO streamObject = parser.Current<DataElementHashSO>();
				if (!streamObject.GetHash().IsNil)
				{
					builder.Hashes.Add(streamObject.GetHash());
				}
				break;
			}
			case 29u:
			{
				if (flag)
				{
					throw new ErrorExceptionTag(19277276u, ErrorValue.FssHttpInvalidSerialization3, "Multiple declaration groups in object group");
				}
				StreamObjectParser streamObjectParser2 = new StreamObjectParser(parser, 29u);
				while (streamObjectParser2.MoveNext())
				{
					switch (streamObjectParser2.TypeIdOfCurrent)
					{
					case 24u:
					{
						ObjectGroupObjectDeclareSO objectGroupObjectDeclareSO = streamObjectParser2.Current<ObjectGroupObjectDeclareSO>();
						list.Add(new ObjectPartitionId(new ObjectId(objectGroupObjectDeclareSO.ObjectId.Value), (PartitionId)checked((int)objectGroupObjectDeclareSO.PartitionId)));
						break;
					}
					case 5u:
					{
						ObjectGroupObjectOdbDeclareSO objectGroupObjectOdbDeclareSO = streamObjectParser2.Current<ObjectGroupObjectOdbDeclareSO>();
						list.Add(new ObjectPartitionId(new ObjectId(objectGroupObjectOdbDeclareSO.ObjectId.Value), (PartitionId)checked((int)objectGroupObjectOdbDeclareSO.PartitionId)));
						break;
					}
					}
				}
				flag = true;
				break;
			}
			case 121u:
			{
				if (flag3)
				{
					throw new ErrorExceptionTag(19277277u, ErrorValue.FssHttpInvalidSerialization4, "Multiple MetaData groups in object group");
				}
				StreamObjectParser streamObjectParser3 = new StreamObjectParser(parser, 121u);
				while (streamObjectParser3.MoveNext())
				{
					switch (streamObjectParser3.TypeIdOfCurrent)
					{
					case 120u:
					{
						ObjectGroupObjectMetaDataSO objectGroupObjectMetaDataSO = streamObjectParser3.Current<ObjectGroupObjectMetaDataSO>();
						list2.Add((ObjectChangeFrequency)checked((int)objectGroupObjectMetaDataSO.ChangeFrequency));
						break;
					}
					}
				}
				flag3 = true;
				break;
			}
			case 30u:
			{
				if (!flag)
				{
					throw new ErrorExceptionTag(19277278u, ErrorValue.FssHttpInvalidSerialization5, "Data group found before declaration group in object group");
				}
				if (flag2)
				{
					throw new ErrorExceptionTag(19277279u, ErrorValue.FssHttpInvalidSerialization6, "Multiple data groups in object group");
				}
				IEnumerator<ObjectPartitionId> enumerator = list.GetEnumerator();
				IEnumerator<ObjectChangeFrequency> enumerator2 = list2.GetEnumerator();
				StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 30u);
				while (streamObjectParser.MoveNext())
				{
					switch (streamObjectParser.TypeIdOfCurrent)
					{
					case 22u:
					{
						ObjectGroupObjectDataSO objectGroupObjectDataSO = streamObjectParser.Current<ObjectGroupObjectDataSO>();
						if (!enumerator.MoveNext())
						{
							throw new ErrorExceptionTag(19277280u, ErrorValue.FssHttpInvalidSerialization7, "No matching declaration for data in object group");
						}
						ObjectPartitionId current2 = enumerator.Current;
						ObjectChangeFrequency changeFrequency2 = ObjectChangeFrequency.Unknown;
						if (flag3)
						{
							if (!enumerator2.MoveNext())
							{
								throw new ErrorExceptionTag(19277281u, ErrorValue.FssHttpInvalidSerialization8, "No matching metadata for data in object group");
							}
							changeFrequency2 = enumerator2.Current;
						}
						builder.AddObject(new ObjectStateInlinedData(current2.ObjectId, current2.PartitionId, changeFrequency2, objectGroupObjectDataSO.ObjectIdReferences, objectGroupObjectDataSO.CellIdReferences, objectGroupObjectDataSO.BinaryData));
						break;
					}
					case 3u:
					{
						ObjectGroupObjectExcludedDataSO objectGroupObjectExcludedDataSO = streamObjectParser.Current<ObjectGroupObjectExcludedDataSO>();
						if (!enumerator.MoveNext())
						{
							throw new ErrorExceptionTag(19277282u, ErrorValue.FssHttpInvalidSerialization9, "No matching declaration for data in object group");
						}
						ObjectPartitionId current3 = enumerator.Current;
						ObjectChangeFrequency changeFrequency3 = ObjectChangeFrequency.Unknown;
						if (flag3)
						{
							if (!enumerator2.MoveNext())
							{
								throw new ErrorExceptionTag(19277283u, ErrorValue.FssHttpInvalidSerialization10, "No matching metadata for data in object group");
							}
							changeFrequency3 = enumerator2.Current;
						}
						builder.AddObject(new ObjectStateExcludedData(current3.ObjectId, current3.PartitionId, changeFrequency3, objectGroupObjectExcludedDataSO.ObjectIdReferences, objectGroupObjectExcludedDataSO.CellIdReferences, objectGroupObjectExcludedDataSO.ObjectDataSize));
						break;
					}
					case 28u:
					{
						ObjectGroupObjectOdbDataSO objectGroupObjectOdbDataSO = streamObjectParser.Current<ObjectGroupObjectOdbDataSO>();
						if (!enumerator.MoveNext())
						{
							throw new ErrorExceptionTag(19277312u, ErrorValue.FssHttpInvalidSerialization11, "No matching declaration for data in object group");
						}
						ObjectPartitionId current = enumerator.Current;
						ObjectChangeFrequency changeFrequency = ObjectChangeFrequency.Unknown;
						if (flag3)
						{
							if (!enumerator2.MoveNext())
							{
								throw new ErrorExceptionTag(19277313u, ErrorValue.FssHttpInvalidSerialization12, "No matching metadata for data in object group");
							}
							changeFrequency = enumerator2.Current;
						}
						builder.AddObject(new ObjectStateOdbData(current.ObjectId, current.PartitionId, changeFrequency, objectGroupObjectOdbDataSO.ObjectIdReferences, objectGroupObjectOdbDataSO.CellIdReferences, new DataElementId(objectGroupObjectOdbDataSO.ObjectDataBlobId.Value)));
						break;
					}
					}
				}
				if (enumerator.MoveNext())
				{
					throw new ErrorExceptionTag(19277314u, ErrorValue.FssHttpInvalidSerialization13, "More declarations than data exist in object group.");
				}
				flag2 = true;
				break;
			}
			}
		}
		if (!flag2 || !flag)
		{
			throw new ErrorExceptionTag(19277315u, ErrorValue.FssHttpInvalidSerialization14, "Declaration or data group not found in object group.");
		}
		return builder.FinishBuild();
	}

	private static void SerializeObjectDataBlobCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		ObjectDataBlob objectDataBlob = (ObjectDataBlob)dataElement;
		if (objectDataBlob.State is ObjectDataBlobStateFullData objectDataBlobStateFullData)
		{
			streamObjectWriter.WriteSingle(new ObjectDataBlobSO
			{
				BinaryData = objectDataBlobStateFullData.Data
			});
		}
		else
		{
			ObjectDataBlobStateExcludedData objectDataBlobStateExcludedData = (ObjectDataBlobStateExcludedData)objectDataBlob.State;
			streamObjectWriter.WriteSingle(new ObjectDataBlobExcludedSO
			{
				BinaryDataSize = objectDataBlobStateExcludedData.StateSize
			});
		}
	}

	private static void SerializeObjectDataBlobFragmentCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		ObjectDataBlobFragment objectDataBlobFragment = (ObjectDataBlobFragment)dataElement;
		if (objectDataBlobFragment.State is ObjectDataBlobStateFullData)
		{
			ObjectDataBlobSO objectDataBlobSO = new ObjectDataBlobSO();
			objectDataBlobSO.BinaryData = new TaggedAtom<int>(((ObjectDataBlobStateFullData)objectDataBlobFragment.State).Data);
			streamObjectWriter.WriteSingle(objectDataBlobSO);
			return;
		}
		if (objectDataBlobFragment.State is ObjectDataBlobStateExcludedData)
		{
			ObjectDataBlobSO objectDataBlobSO2 = new ObjectDataBlobSO();
			objectDataBlobSO2.BinaryData = Atom.CreateZeroAtom(objectDataBlobFragment.State.StateSize);
			streamObjectWriter.WriteSingle(objectDataBlobSO2);
			return;
		}
		DataFragment dataFragment = ((ObjectDataBlobStatePartialData)objectDataBlobFragment.State).DataFragment;
		ulong min = dataFragment.FragmentRange.Min;
		ulong length = checked(dataFragment.TotalSize - dataFragment.FragmentRange.Max);
		ObjectDataBlobSO objectDataBlobSO3 = new ObjectDataBlobSO();
		objectDataBlobSO3.BinaryData = Atom.CreateFromAtoms(Atom.CreateZeroAtom(min), new TaggedAtom<int>(dataFragment.FragmentData), Atom.CreateZeroAtom(length));
		streamObjectWriter.WriteSingle(objectDataBlobSO3);
	}

	private static DataElement DeserializeObjectDataBlobCore(StreamObjectParser parser, DataElementId id, SerialNumber serialNumber)
	{
		Atom atom = null;
		ulong? num = null;
		DataElementHashes dataElementHashes = new DataElementHashes();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 6u:
			{
				DataElementHashSO streamObject = parser.Current<DataElementHashSO>();
				if (!streamObject.GetHash().IsNil)
				{
					dataElementHashes.Add(streamObject.GetHash());
				}
				break;
			}
			case 2u:
			{
				ObjectDataBlobSO objectDataBlobSO = parser.Current<ObjectDataBlobSO>();
				if (num.HasValue)
				{
					throw new ErrorExceptionTag(19277316u, ErrorValue.FssHttpInvalidSerialization15);
				}
				atom = objectDataBlobSO.BinaryData;
				break;
			}
			case 125u:
			{
				ObjectDataBlobExcludedSO objectDataBlobExcludedSO = parser.Current<ObjectDataBlobExcludedSO>();
				if (atom != null)
				{
					throw new ErrorExceptionTag(19277317u, ErrorValue.FssHttpInvalidSerialization16);
				}
				num = objectDataBlobExcludedSO.BinaryDataSize;
				break;
			}
			}
		}
		if (atom == null && !num.HasValue)
		{
			throw new ErrorExceptionTag(19277318u, ErrorValue.FssHttpInvalidSerialization17);
		}
		ObjectDataBlob objectDataBlob = ((atom == null) ? new ObjectDataBlob(id, serialNumber, num.Value) : new ObjectDataBlob(id, serialNumber, atom));
		objectDataBlob.Hashes.Merge(dataElementHashes);
		return objectDataBlob;
	}

	private static void SerializeDataElementFragmentCore(DataElement dataElement, StreamObjectWriter streamObjectWriter)
	{
		BinaryDataElementFragment binaryDataElementFragment = (BinaryDataElementFragment)dataElement;
		DataElementFragmentSO dataElementFragmentSO = new DataElementFragmentSO();
		dataElementFragmentSO.FragmentOfDataElementId = binaryDataElementFragment.FragmentOfDataElementId;
		dataElementFragmentSO.FragmentRange = binaryDataElementFragment.Data.FragmentRange;
		dataElementFragmentSO.DataElementSize = binaryDataElementFragment.Data.TotalSize;
		dataElementFragmentSO.FragmentData = binaryDataElementFragment.Data.FragmentData;
		DataElementFragmentSO streamObject = dataElementFragmentSO;
		streamObjectWriter.WriteSingle(streamObject);
	}

	private static DataElement DeserializeDataElementFragmentCore(StreamObjectParser parser, DataElementId id, SerialNumber serialNumber)
	{
		DataElementId fragmentOfDataElementId = DataElementId.Nil;
		FragmentDescriptor fragmentDescriptor = null;
		Atom atom = null;
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 106)
			{
				DataElementFragmentSO dataElementFragmentSO = parser.Current<DataElementFragmentSO>();
				fragmentOfDataElementId = dataElementFragmentSO.FragmentOfDataElementId;
				fragmentDescriptor = new FragmentDescriptor(dataElementFragmentSO.DataElementSize, dataElementFragmentSO.FragmentRange);
				atom = dataElementFragmentSO.FragmentData;
			}
		}
		if (fragmentOfDataElementId.IsNil || fragmentDescriptor == null || atom == null)
		{
			throw new ErrorExceptionTag(19277319u, ErrorValue.FssHttpInvalidSerialization18);
		}
		return new BinaryDataElementFragment(id, serialNumber, fragmentOfDataElementId, fragmentDescriptor, atom);
	}
}
