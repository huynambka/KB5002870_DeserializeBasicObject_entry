using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BlobStorage;
using Cobalt.CellStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementGraphOnStoreElements;
using Cobalt.SerializationElements.DataElementGraphOnStoreElements.DataElementCacheSerialization;
using Cobalt.SerializationElements.DataElementGraphOnStoreElements.IndexSerialization;
using Cobalt.SerializationElements.GuidTable;

namespace Cobalt;

public class DataElementGraphOnStore : DataElementGraph
{
	public class QueryChangesResult
	{
		public DataElementCollection QueriedDataElements { get; set; }

		public StorageIndex QueriedIndexEntries { get; set; }

		public ulong UpdatedWaterline { get; set; }

		public ulong ConsumedBsnUpTo { get; set; }

		public bool AreChangesIncomplete { get; set; }

		public bool AreChangesFiltered { get; set; }
	}

	public class MasterInfo : IDiagnosticDumpable
	{
		private const ushort MajorVersionStart = 1;

		private const ushort MinorVersionStart = 0;

		private const ushort MajorVersionCurrent = 1;

		private const ushort MinorVersionCurrent = 0;

		private DataElementStoreConfiguration _storeConfiguration;

		private static readonly IdNamespace IdNamespace = new IdNamespace
		{
			{
				typeof(MasterBlobElement),
				1
			},
			{
				typeof(GuidTableElement),
				2
			}
		};

		private int _storeMajorVersion;

		private int _storeMinorVersion;

		private ArrayGuid _dataElementKnowledgeGuid = ArrayGuid.Empty;

		private ArrayGuid _indexKnowledgeGuid = ArrayGuid.Empty;

		private ArrayGuid _cachedCellSchemaId = ArrayGuid.Empty;

		private ulong _maxSerialNumberBsn;

		private Lineage _lineage;

		private ArrayGuid _lastModifiedSession;

		private DateTime _creationTime;

		private BuildNumber _creationBuildNumber;

		private DateTime _lastModifiedTime;

		private BuildNumber _lastModifiedBuildNumber;

		private UserAgent _lastModifiedUserAgent;

		private BuildNumber _buildNumberRangeMin;

		private BuildNumber _buildNumberRangeMax;

		private uint _changeCount;

		public int StoreMajorVersion
		{
			get
			{
				return _storeMajorVersion;
			}
			set
			{
				_storeMajorVersion = value;
				IsDirty = true;
			}
		}

		public int StoreMinorVersion
		{
			get
			{
				return _storeMinorVersion;
			}
			set
			{
				_storeMinorVersion = value;
				IsDirty = true;
			}
		}

		public ArrayGuid DataElementKnowledgeGuid
		{
			get
			{
				return _dataElementKnowledgeGuid;
			}
			set
			{
				_dataElementKnowledgeGuid = value;
				IsDirty = true;
			}
		}

		public ArrayGuid IndexKnowledgeGuid
		{
			get
			{
				return _indexKnowledgeGuid;
			}
			set
			{
				_indexKnowledgeGuid = value;
				IsDirty = true;
			}
		}

		public ExtendedGuid GenerationKnowledgeGuid => new ExtendedGuid(ArrayGuid.XorGuid(DataElementKnowledgeGuid, StaticGuids.LineageGenerationKnowledgeXorGuid.Guid), 1u);

		public ArrayGuid CachedCellSchemaId
		{
			get
			{
				return _cachedCellSchemaId;
			}
			set
			{
				_cachedCellSchemaId = value;
				IsDirty = true;
			}
		}

		public ulong MaxSerialNumberBsn
		{
			get
			{
				return _maxSerialNumberBsn;
			}
			set
			{
				_maxSerialNumberBsn = value;
				IsDirty = true;
			}
		}

		public Lineage Lineage
		{
			get
			{
				return _lineage;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (_lineage != null)
				{
					_lineage.Changed -= SetDirty;
				}
				_lineage = value;
				_lineage.Changed += SetDirty;
			}
		}

		public DateTime CreationTime
		{
			get
			{
				return _creationTime;
			}
			set
			{
				_creationTime = value;
				IsDirty = true;
			}
		}

		public BuildNumber CreationBuildNumber
		{
			get
			{
				return _creationBuildNumber;
			}
			set
			{
				_creationBuildNumber = value;
				IsDirty = true;
			}
		}

		public DateTime LastModifiedTime
		{
			get
			{
				return _lastModifiedTime;
			}
			set
			{
				_lastModifiedTime = value;
				IsDirty = true;
			}
		}

		public BuildNumber LastModifiedBuildNumber
		{
			get
			{
				return _lastModifiedBuildNumber;
			}
			set
			{
				_lastModifiedBuildNumber = value;
				IsDirty = true;
			}
		}

		public UserAgent LastModifiedUserAgent
		{
			get
			{
				return _lastModifiedUserAgent;
			}
			set
			{
				_lastModifiedUserAgent = value;
				IsDirty = true;
			}
		}

		public BuildNumber BuildNumberRangeMin
		{
			get
			{
				return _buildNumberRangeMin;
			}
			set
			{
				_buildNumberRangeMin = value;
				IsDirty = true;
			}
		}

		public BuildNumber BuildNumberRangeMax
		{
			get
			{
				return _buildNumberRangeMax;
			}
			set
			{
				_buildNumberRangeMax = value;
				IsDirty = true;
			}
		}

		public uint ChangeCount
		{
			get
			{
				return _changeCount;
			}
			set
			{
				_changeCount = value;
				IsDirty = true;
			}
		}

		public ArrayGuid LastModifiedSession
		{
			get
			{
				return _lastModifiedSession;
			}
			set
			{
				_lastModifiedSession = value;
				IsDirty = true;
			}
		}

		public FormattedString DiagnosticDumpName => "Master Info";

		internal static ArrayGuid MasterBlobSignatureGuid => StaticGuids.MasterBlobSignatureGuid;

		public DataElementStoreConfiguration StoreConfiguration
		{
			get
			{
				return _storeConfiguration;
			}
			set
			{
				_storeConfiguration = value;
				IsDirty = true;
			}
		}

		public bool IsDirty { get; set; }

		public MasterInfo()
		{
			_lineage = new Lineage();
			_lineage.Changed += SetDirty;
		}

		public MasterInfo(MasterInfo copyFrom)
		{
			_storeMajorVersion = copyFrom._storeMajorVersion;
			_storeMinorVersion = copyFrom._storeMinorVersion;
			_dataElementKnowledgeGuid = copyFrom._dataElementKnowledgeGuid;
			_indexKnowledgeGuid = copyFrom._indexKnowledgeGuid;
			_cachedCellSchemaId = copyFrom._cachedCellSchemaId;
			_maxSerialNumberBsn = copyFrom._maxSerialNumberBsn;
			_lineage = new Lineage(copyFrom._lineage);
			_creationTime = copyFrom._creationTime;
			_creationBuildNumber = copyFrom._creationBuildNumber;
			_lastModifiedTime = copyFrom._lastModifiedTime;
			_lastModifiedBuildNumber = copyFrom._lastModifiedBuildNumber;
			_lastModifiedUserAgent = copyFrom._lastModifiedUserAgent;
			_buildNumberRangeMin = copyFrom._buildNumberRangeMin;
			_buildNumberRangeMax = copyFrom._buildNumberRangeMax;
			_changeCount = copyFrom._changeCount;
			_lastModifiedSession = copyFrom.LastModifiedSession;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("CreationTime", CreationTime);
			diagnosticDumpTable.AddRow("CreationBuildNumber", CreationBuildNumber);
			diagnosticDumpTable.AddRow("LastModifiedTime", LastModifiedTime);
			diagnosticDumpTable.AddRow("LastModifiedBuildNumber", LastModifiedBuildNumber);
			diagnosticDumpTable.AddRow("LastModifiedUserAgent", LastModifiedUserAgent);
			diagnosticDumpTable.AddRow("BuildNumberRangeMin", BuildNumberRangeMin);
			diagnosticDumpTable.AddRow("BuildNumberRangeMax", BuildNumberRangeMax);
			diagnosticDumpTable.AddRow("ChangeCount", ChangeCount);
			DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
			diagnosticDumpTable2.AddRow("Major Version", StoreMajorVersion);
			diagnosticDumpTable2.AddRow("Minor Version", StoreMinorVersion);
			diagnosticDumpTable2.AddRow("DataElement Knowledge Guid", DataElementKnowledgeGuid);
			diagnosticDumpTable2.AddRow("Index Knowledge Guid", IndexKnowledgeGuid);
			diagnosticDumpTable2.AddRow("Cached Cell SchemaId", CachedCellSchemaId);
			diagnosticDumpTable2.AddRow("Lineage", Lineage);
			diagnosticDumpTable2.AddRow("Max Serial BSN", MaxSerialNumberBsn);
			diagnosticDumpTable2.AddRow("Last Modified Session", LastModifiedSession);
			diagnosticDumpTable2.AddRow("Forensics", diagnosticDumpTable);
			return diagnosticDumpTable2;
		}

		public void SetDirty(object o, EventArgs e)
		{
			IsDirty = true;
		}

		public Atom Serialize()
		{
			using (new PushIdNamespace(IdNamespace))
			{
				AtomBuilder atomBuilder = new AtomBuilder();
				CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
				cobaltBinaryWriter.Write(MasterBlobSignatureGuid);
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(cobaltBinaryWriter);
				MasterBlobElement masterBlobElement = new MasterBlobElement();
				masterBlobElement.MajorVersion = 1uL;
				masterBlobElement.MinorVersion = 0uL;
				masterBlobElement.DataElementKnowledgeGuid = DataElementKnowledgeGuid;
				masterBlobElement.IndexKnowledgeGuid = IndexKnowledgeGuid;
				masterBlobElement.CachedCellSchemaId = CachedCellSchemaId;
				masterBlobElement.MaxSerialNumberBsn = MaxSerialNumberBsn;
				masterBlobElement.Lineage = Lineage;
				masterBlobElement.LastModifiedSession = LastModifiedSession;
				masterBlobElement.Forensics = new MasterBlobForensicsElement
				{
					CreationTime = CreationTime,
					CreationBuildNumber = CreationBuildNumber,
					LastModifiedTime = LastModifiedTime,
					LastModifiedBuildNumber = LastModifiedBuildNumber,
					LastModifiedUserAgent = LastModifiedUserAgent,
					BuildNumberRangeMin = BuildNumberRangeMin,
					BuildNumberRangeMax = BuildNumberRangeMax,
					ChangeCount = ChangeCount
				};
				masterBlobElement.StoreConfiguration = StoreConfiguration;
				MasterBlobElement element = masterBlobElement;
				binarySerializationWriter.Write(element);
				cobaltBinaryWriter.Flush();
				return atomBuilder.FinishBuild();
			}
		}

		public static MasterInfo FromBlob(BxStore.BlobCollection blobCollection)
		{
			checked
			{
				using (new PushIdNamespace(IdNamespace))
				{
					MasterBlobElement masterBlobElement = MasterBlobElement.Read(MasterBlobSignatureGuid, blobCollection.Data);
					MasterInfo masterInfo = new MasterInfo();
					masterInfo.StoreMajorVersion = (int)masterBlobElement.MajorVersion;
					masterInfo.StoreMinorVersion = (int)masterBlobElement.MinorVersion;
					masterInfo.DataElementKnowledgeGuid = masterBlobElement.DataElementKnowledgeGuid;
					masterInfo.IndexKnowledgeGuid = masterBlobElement.IndexKnowledgeGuid;
					masterInfo.CachedCellSchemaId = masterBlobElement.CachedCellSchemaId;
					masterInfo.MaxSerialNumberBsn = masterBlobElement.MaxSerialNumberBsn;
					masterInfo._lineage = masterBlobElement.Lineage ?? new Lineage();
					masterInfo.StoreConfiguration = masterBlobElement.StoreConfiguration;
					masterInfo.LastModifiedSession = masterBlobElement.LastModifiedSession;
					MasterInfo masterInfo2 = masterInfo;
					if (masterBlobElement.Forensics != null)
					{
						masterInfo2.CreationTime = masterBlobElement.Forensics.CreationTime;
						masterInfo2.CreationBuildNumber = masterBlobElement.Forensics.CreationBuildNumber;
						masterInfo2.LastModifiedTime = masterBlobElement.Forensics.LastModifiedTime;
						masterInfo2.LastModifiedBuildNumber = masterBlobElement.Forensics.LastModifiedBuildNumber;
						masterInfo2.LastModifiedUserAgent = masterBlobElement.Forensics.LastModifiedUserAgent;
						masterInfo2.BuildNumberRangeMin = masterBlobElement.Forensics.BuildNumberRangeMin;
						masterInfo2.BuildNumberRangeMax = masterBlobElement.Forensics.BuildNumberRangeMax;
						masterInfo2.ChangeCount = (uint)masterBlobElement.Forensics.ChangeCount;
					}
					if (masterInfo2.StoreMajorVersion < 1)
					{
						throw new ErrorExceptionTag(35768088u, ErrorValue.IncompatibleOldStorage);
					}
					if (masterInfo2.StoreMajorVersion > 1)
					{
						throw new ErrorExceptionTag(35768089u, ErrorValue.IncompatibleNewStorage);
					}
					masterInfo2.IsDirty = false;
					return masterInfo2;
				}
			}
		}
	}

	public class ExtendedCoherencyInfo : IDiagnosticDumpable
	{
		private static readonly IdNamespace IdNamespace = new IdNamespace
		{
			{
				typeof(ExtendedCoherencyInfoElement),
				1
			},
			{
				typeof(OrphanedEntryElement),
				2
			},
			{
				typeof(CoherentRevisionEntryElement),
				3
			}
		};

		private readonly List<DataElementId> _orphanedDataElementIds;

		private readonly List<Tuple<CellId, RevisionId>> _coherentRevisions;

		public IList<DataElementId> OrphanedDataElementIds => _orphanedDataElementIds;

		public IList<Tuple<CellId, RevisionId>> CoherentRevisions => _coherentRevisions;

		public ulong? CreationBsn { get; set; }

		public FormattedString DiagnosticDumpName => "Extended Coherency Info";

		public ExtendedCoherencyInfo()
		{
			_orphanedDataElementIds = new List<DataElementId>();
			_coherentRevisions = new List<Tuple<CellId, RevisionId>>();
		}

		public ExtendedCoherencyInfo(ExtendedCoherencyInfo copyFrom)
		{
			if (copyFrom != null)
			{
				_orphanedDataElementIds = new List<DataElementId>(copyFrom.OrphanedDataElementIds);
				_coherentRevisions = new List<Tuple<CellId, RevisionId>>(copyFrom.CoherentRevisions);
				CreationBsn = copyFrom.CreationBsn;
			}
			else
			{
				_orphanedDataElementIds = new List<DataElementId>();
				_coherentRevisions = new List<Tuple<CellId, RevisionId>>();
				CreationBsn = null;
			}
		}

		private ExtendedCoherencyInfo(List<DataElementId> orphanedDataElementIds, List<Tuple<CellId, RevisionId>> coherentRevisions, ulong? creationBsn)
		{
			_orphanedDataElementIds = orphanedDataElementIds;
			_coherentRevisions = coherentRevisions;
			CreationBsn = creationBsn;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Creation BSN", CreationBsn.HasValue ? CreationBsn.Value.ToString() : "Not present");
			diagnosticDumpTable.AddRow("Orphaned DataElementIds", (OrphanedDataElementIds.Count > 0) ? ((IEnumerable)OrphanedDataElementIds) : ((IEnumerable)"None"));
			diagnosticDumpTable.AddRow("Coherent Revisions", (CoherentRevisions.Count > 0) ? ((IEnumerable)CoherentRevisions) : ((IEnumerable)"None"));
			return diagnosticDumpTable;
		}

		public Atom Serialize()
		{
			using (new PushIdNamespace(IdNamespace))
			{
				AtomBuilder atomBuilder = new AtomBuilder();
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
				ExtendedCoherencyInfoElement extendedCoherencyInfoElement = new ExtendedCoherencyInfoElement();
				if (CreationBsn.HasValue)
				{
					extendedCoherencyInfoElement.CreationBsn = CreationBsn.Value;
				}
				binarySerializationWriter.WriteStart(extendedCoherencyInfoElement);
				foreach (DataElementId orphanedDataElementId in _orphanedDataElementIds)
				{
					OrphanedEntryElement orphanedEntryElement = new OrphanedEntryElement();
					orphanedEntryElement.OrphanedDataElementId = orphanedDataElementId;
					OrphanedEntryElement element = orphanedEntryElement;
					binarySerializationWriter.Write(element);
				}
				foreach (Tuple<CellId, RevisionId> coherentRevision in _coherentRevisions)
				{
					CoherentRevisionEntryElement coherentRevisionEntryElement = new CoherentRevisionEntryElement();
					coherentRevisionEntryElement.CellId = coherentRevision.Item1;
					coherentRevisionEntryElement.RevisionId = coherentRevision.Item2;
					CoherentRevisionEntryElement element2 = coherentRevisionEntryElement;
					binarySerializationWriter.Write(element2);
				}
				binarySerializationWriter.WriteEnd(extendedCoherencyInfoElement);
				binarySerializationWriter.Flush();
				return atomBuilder.FinishBuild();
			}
		}

		public static ExtendedCoherencyInfo FromBlob(Atom data)
		{
			ulong? creationBsn = null;
			List<DataElementId> list = new List<DataElementId>();
			List<Tuple<CellId, RevisionId>> list2 = new List<Tuple<CellId, RevisionId>>();
			using (new PushIdNamespace(IdNamespace))
			{
				ExtendedCoherencyInfoElement extendedCoherencyInfoElement = ExtendedCoherencyInfoElement.Read(data, 0uL);
				if (extendedCoherencyInfoElement.CreationBsn != 0)
				{
					creationBsn = extendedCoherencyInfoElement.CreationBsn;
				}
				foreach (SerializationElement child in extendedCoherencyInfoElement.Children)
				{
					if (child is OrphanedEntryElement orphanedEntryElement)
					{
						list.Add(orphanedEntryElement.OrphanedDataElementId);
					}
					if (child is CoherentRevisionEntryElement coherentRevisionEntryElement)
					{
						list2.Add(new Tuple<CellId, RevisionId>(coherentRevisionEntryElement.CellId, coherentRevisionEntryElement.RevisionId));
					}
				}
			}
			return new ExtendedCoherencyInfo(list, list2, creationBsn);
		}
	}

	internal static class DataElementCacheSerialization
	{
		private static readonly IdNamespace DataElementInfoIdNamespace = new IdNamespace
		{
			{
				typeof(DataElementInfoEntryElement),
				1
			},
			{
				typeof(DataElementInfoSerialNumberElement),
				2
			}
		};

		public static DataElementInfo ReadDecValue(Atom decEntry, ArrayGuid dataElementKnowledgeGuid)
		{
			using (new PushIdNamespace(DataElementInfoIdNamespace))
			{
				DataElementInfoEntryElement dataElementInfoEntryElement = DataElementInfoEntryElement.Read(decEntry, 0uL);
				return new DataElementInfo(serialNumber: dataElementInfoEntryElement.GetChildrenOfType<DataElementInfoSerialNumberElement>().FirstOrDefault()?.SerialNumber ?? ((dataElementInfoEntryElement.IntegerOfStoreAssignedSerialNumber == 0) ? SerialNumber.Nil : new SerialNumber(dataElementKnowledgeGuid, dataElementInfoEntryElement.IntegerOfStoreAssignedSerialNumber)), refCount: checked((int)dataElementInfoEntryElement.RefCount), dataElementType: BinaryDataElementType.ToDataElementId(dataElementInfoEntryElement.DataElementType), serializedSize: dataElementInfoEntryElement.SerializedSize, crc32Checksum: dataElementInfoEntryElement.Crc32Checksum, dataElementRefs: dataElementInfoEntryElement.DataElementRefs, indexNodeRefs: ImmutableList.CreateRange<IndexNodeId>(((IEnumerable<byte[]>)dataElementInfoEntryElement.IndexNodeRefs).Select(IndexNodeId.BinaryDeserialize)));
			}
		}

		public static Atom SerializeToDecValue(DataElementNode node, ArrayGuid dataElementKnowledgeGuid)
		{
			using (new PushIdNamespace(DataElementInfoIdNamespace))
			{
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
				bool flag = node.SerialNumber.Guid == dataElementKnowledgeGuid;
				DataElementInfoEntryElement dataElementInfoEntryElement = new DataElementInfoEntryElement();
				dataElementInfoEntryElement.RefCount = checked((uint)node.RefCount);
				dataElementInfoEntryElement.DataElementType = BinaryDataElementType.ToBinaryId(node.Type);
				dataElementInfoEntryElement.IntegerOfStoreAssignedSerialNumber = (flag ? node.SerialNumber.Sequential : 0);
				dataElementInfoEntryElement.SerializedSize = node.SerializedSize;
				dataElementInfoEntryElement.Crc32Checksum = node.Crc32Checksum;
				dataElementInfoEntryElement.DataElementRefs = node.ChildDataElements ?? ImmutableList<DataElementId>.Empty;
				dataElementInfoEntryElement.IndexNodeRefs = ((node.ChildIndexNodes != null) ? ImmutableList.CreateRange<byte[]>(((IEnumerable<IndexNodeId>)node.ChildIndexNodes).Select((IndexNodeId key) => key.ToBinaryId.ToLegacyByteArray())) : ImmutableList<byte[]>.Empty);
				DataElementInfoEntryElement element = dataElementInfoEntryElement;
				if (flag)
				{
					binarySerializationWriter.Write(element);
				}
				else
				{
					binarySerializationWriter.WriteStart(element);
					binarySerializationWriter.Write(new DataElementInfoSerialNumberElement
					{
						SerialNumber = node.SerialNumber
					});
					binarySerializationWriter.WriteEnd(element);
				}
				return binarySerializationWriter.FinishAndGetAtom();
			}
		}

		public static Atom SerializeToDecValue(DataElement dataElement, ArrayGuid dataElementKnowledgeGuid, int refCount)
		{
			using (new PushIdNamespace(DataElementInfoIdNamespace))
			{
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
				bool flag = dataElement.SerialNumber.Guid == dataElementKnowledgeGuid;
				DataElementInfoEntryElement dataElementInfoEntryElement = new DataElementInfoEntryElement();
				dataElementInfoEntryElement.RefCount = checked((uint)refCount);
				dataElementInfoEntryElement.DataElementType = BinaryDataElementType.ToBinaryId(dataElement.Type);
				dataElementInfoEntryElement.IntegerOfStoreAssignedSerialNumber = (flag ? dataElement.SerialNumber.Sequential : 0);
				dataElementInfoEntryElement.SerializedSize = dataElement.SerializedSize;
				dataElementInfoEntryElement.Crc32Checksum = dataElement.ComputeCrc32Checksum();
				dataElementInfoEntryElement.DataElementRefs = dataElement.DataElementReferences ?? ImmutableList<DataElementId>.Empty;
				dataElementInfoEntryElement.IndexNodeRefs = ((dataElement.IndexNodeReferences != null) ? ImmutableList.CreateRange<byte[]>(((IEnumerable<IndexNodeId>)dataElement.IndexNodeReferences).Select((IndexNodeId key) => key.ToBinaryId.ToLegacyByteArray())) : ImmutableList<byte[]>.Empty);
				DataElementInfoEntryElement element = dataElementInfoEntryElement;
				if (flag)
				{
					binarySerializationWriter.Write(element);
				}
				else
				{
					binarySerializationWriter.WriteStart(element);
					binarySerializationWriter.Write(new DataElementInfoSerialNumberElement
					{
						SerialNumber = dataElement.SerialNumber
					});
					binarySerializationWriter.WriteEnd(element);
				}
				return binarySerializationWriter.FinishAndGetAtom();
			}
		}

		public static Atom SerializeToDecValue(Cobalt.DataElementNode node, ArrayGuid dataElementKnowledgeGuid)
		{
			using (new PushIdNamespace(DataElementInfoIdNamespace))
			{
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
				bool flag = node.SerialNumber.Guid == dataElementKnowledgeGuid;
				DataElementInfoEntryElement dataElementInfoEntryElement = new DataElementInfoEntryElement();
				dataElementInfoEntryElement.RefCount = checked((uint)node.RefCount);
				dataElementInfoEntryElement.DataElementType = BinaryDataElementType.ToBinaryId(node.Type);
				dataElementInfoEntryElement.IntegerOfStoreAssignedSerialNumber = (flag ? node.SerialNumber.Sequential : 0);
				dataElementInfoEntryElement.SerializedSize = node.SerializedSize;
				dataElementInfoEntryElement.Crc32Checksum = node.Crc32Checksum;
				dataElementInfoEntryElement.DataElementRefs = ImmutableList.CreateRange<DataElementId>(from x in node.Children.OfType<Cobalt.DataElementNode>()
					select x.Id.AsDataElementId);
				dataElementInfoEntryElement.IndexNodeRefs = ImmutableList.CreateRange<byte[]>(from x in node.Children.OfType<Cobalt.IndexNode>()
					select x.Id.Value.ToLegacyByteArray());
				DataElementInfoEntryElement element = dataElementInfoEntryElement;
				if (flag)
				{
					binarySerializationWriter.Write(element);
				}
				else
				{
					binarySerializationWriter.WriteStart(element);
					binarySerializationWriter.Write(new DataElementInfoSerialNumberElement
					{
						SerialNumber = node.SerialNumber
					});
					binarySerializationWriter.WriteEnd(element);
				}
				return binarySerializationWriter.FinishAndGetAtom();
			}
		}
	}

	internal static class IndexSerialization
	{
		private static readonly IdNamespace IndexIdNamespace = new IdNamespace
		{
			{
				typeof(IndexEntryElement),
				1
			},
			{
				typeof(RmIndexSupplementalEntryElement),
				2
			},
			{
				typeof(RmIndexCellRefCountElement),
				3
			}
		};

		public static Atom SerializeToValue(IndexNode node)
		{
			checked
			{
				using (new PushIdNamespace(IndexIdNamespace))
				{
					BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
					IndexEntryElement indexEntryElement = new IndexEntryElement();
					indexEntryElement.RefCount = (uint)node.RefCount;
					indexEntryElement.Child = node.IndexEntry.Edge.TargetNodeId.AsDataElementId;
					indexEntryElement.Type = node.IndexNodeId.IndexNodeType;
					IndexEntryElement element = indexEntryElement;
					binarySerializationWriter.WriteStart(element);
					if (node is RevisionIndexNode revisionIndexNode)
					{
						RmIndexCellRefCountElement rmIndexCellRefCountElement = new RmIndexCellRefCountElement();
						rmIndexCellRefCountElement.RevisionManifestCellRefCount = (ulong)revisionIndexNode.CellRefCount;
						binarySerializationWriter.Write(rmIndexCellRefCountElement);
					}
					binarySerializationWriter.WriteEnd(element);
					return binarySerializationWriter.FinishAndGetAtom();
				}
			}
		}

		public static Atom SerializeToValue(Cobalt.IndexNode node)
		{
			checked
			{
				using (new PushIdNamespace(IndexIdNamespace))
				{
					IndexEntry[] array = node.IndexEntries.OfType<IndexEntry>().ToArray();
					if (array.Length > 1)
					{
						throw new NotImplementedException();
					}
					BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
					IndexEntryElement indexEntryElement = new IndexEntryElement();
					indexEntryElement.RefCount = (uint)node.RefCount;
					indexEntryElement.Child = ((array.Length == 1) ? array[0].Edge.TargetNodeId.AsDataElementId : DataElementId.Nil);
					indexEntryElement.Type = node.Type;
					IndexEntryElement element = indexEntryElement;
					binarySerializationWriter.WriteStart(element);
					if (node is RevisionNode revisionNode)
					{
						RmIndexCellRefCountElement rmIndexCellRefCountElement = new RmIndexCellRefCountElement();
						rmIndexCellRefCountElement.RevisionManifestCellRefCount = (ulong)revisionNode.CellRefCount;
						binarySerializationWriter.Write(rmIndexCellRefCountElement);
					}
					binarySerializationWriter.WriteEnd(element);
					return binarySerializationWriter.FinishAndGetAtom();
				}
			}
		}

		public static Atom SerializeToValue(int refCount, IndexNodeType type, DataElementGraphNodeId targetNodeId)
		{
			using (new PushIdNamespace(IndexIdNamespace))
			{
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
				IndexEntryElement indexEntryElement = new IndexEntryElement();
				indexEntryElement.RefCount = checked((uint)refCount);
				indexEntryElement.Child = targetNodeId.AsDataElementId;
				indexEntryElement.Type = type;
				IndexEntryElement element = indexEntryElement;
				binarySerializationWriter.WriteStart(element);
				binarySerializationWriter.WriteEnd(element);
				return binarySerializationWriter.FinishAndGetAtom();
			}
		}

		public static void DeserializeValue(BxStore.IndexEntry bxStoreIndexEntry, ArrayGuid indexKnowledgeGuid, out IndexEntry indexEntry, out int refCount, out int cellRefCount)
		{
			checked
			{
				using (new PushIdNamespace(IndexIdNamespace))
				{
					if (bxStoreIndexEntry.Value.ValueData != null)
					{
						IndexEntryElement indexEntryElement = IndexEntryElement.Read(bxStoreIndexEntry.Value.ValueData, 0uL);
						IndexNodeId indexNodeId = IndexNodeId.Create(bxStoreIndexEntry.Key);
						indexEntry = new IndexEntry(new DataElementGraphNodeId(indexNodeId), BinaryId.Nil, new DataElementGraphNodeId(indexEntryElement.Child), (indexEntryElement.Type != IndexNodeType.Nil) ? indexEntryElement.Type : indexNodeId.IndexNodeType, new SerialNumber(indexKnowledgeGuid, bxStoreIndexEntry.Bsn));
						refCount = (int)indexEntryElement.RefCount;
						cellRefCount = 1073741823;
						{
							foreach (SerializationElement child in indexEntryElement.Children)
							{
								if (child is RmIndexCellRefCountElement rmIndexCellRefCountElement)
								{
									cellRefCount = (int)rmIndexCellRefCountElement.RevisionManifestCellRefCount;
								}
							}
							return;
						}
					}
					IndexNodeId indexNodeId2 = IndexNodeId.Create(bxStoreIndexEntry.Key);
					indexEntry = new IndexEntry(new DataElementGraphNodeId(indexNodeId2), BinaryId.Nil, DataElementGraphNodeId.Nil, indexNodeId2.IndexNodeType, new SerialNumber(indexKnowledgeGuid, bxStoreIndexEntry.Bsn));
					refCount = 0;
					cellRefCount = 0;
				}
			}
		}
	}

	private static readonly Guid ContentPropertiesKillSwitch = new Guid("{8AADE8AC-7A25-4B80-A42C-0B81E5C9FE29}");

	private ExtendedGuid.Allocator _updatedTransactionExtendedGuidAllocator;

	public static readonly BinaryId StorageIndexId = new BinaryId(new ExtendedGuid("{{FB737E23-2247-4EC8-8D39-BDA7F137215E}, 1}"));

	internal static readonly BinaryId MasterBlobId = new BinaryId(new ExtendedGuid("{{FB737E23-2247-4EC8-8D39-BDA7F137215E}, 2}"));

	internal static readonly BinaryId ExtendedCoherencyBlobId = new BinaryId(new ExtendedGuid("{{FB737E23-2247-4EC8-8D39-BDA7F137215E}, 3}"));

	internal static readonly BinaryId CollabVectorClockBlobId = new BinaryId(new ExtendedGuid("{{FB737E23-2247-4EC8-8D39-BDA7F137215E}, 4}"));

	internal static readonly BinaryId ContentPropertiesIndexId = new BinaryId(new ExtendedGuid("{{FB737E23-2247-4EC8-8D39-BDA7F137215E}, 5}"));

	private readonly CellStorageConfig _config;

	private readonly BxStore _bxStore;

	private MasterInfo _masterInfo;

	private IdCompressionInfoRw _idCompressionInfo;

	private bool _retrievedMasterInfo;

	private bool _retrievedExtendedCoherency;

	private ExtendedCoherencyInfo _extendedCoherencyInfo;

	private bool _retrievedCollabVectorClock;

	private CollabVectorClock _collabVectorClock;

	private readonly DataElementCollection _prefetchedDataElements;

	private BxStore.Update _pendingUpdate;

	private BatchReserveBsnAllocator _batchReserveBsnAllocator;

	private Dictionary<DataElementId, ImmutableList<BxStore.Blob>> _pendingDataElementBlobCollections;

	public bool BypassStoreConfigurationRwChecks { get; set; }

	public bool NonGenericFdaSchemaUpdate { get; set; }

	public override ExtendedGuid.Allocator ExtendedGuidAllocator => _updatedTransactionExtendedGuidAllocator;

	public override Lineage TheLineage
	{
		get
		{
			if (TheMasterInfo == null)
			{
				return null;
			}
			return TheMasterInfo.Lineage;
		}
	}

	public HostBlobStore UnderlyingHostBlobStore => _bxStore.UnderlyingHostBlobStore;

	public BxStore UnderlyingBxStore => _bxStore;

	public BlackBoxWriter BlackBoxWriter => _pendingUpdate.BlackBoxWriter;

	public override Knowledge CurrentKnowledgeState
	{
		get
		{
			WaterlineKnowledge.Builder builder = new WaterlineKnowledge.Builder();
			builder.SetWaterline(new ExtendedGuid(_config.WaterlineGuid, 1u), _bxStore.Reader.CurrentStoreBsn);
			builder.SetWaterline(new ExtendedGuid(_config.WaterlineGuid, 2u), _bxStore.Reader.CurrentStoreBsn);
			ContainedKnowledge containedKnowledge = builder.FinishBuild();
			SerialNumberKnowledge.Builder builder2 = new SerialNumberKnowledge.Builder();
			builder2.AddSerialNumberRange(new SerialNumberRange(TheMasterInfo.DataElementKnowledgeGuid, RangeSet.CreateFromFirstLast(0uL, TheMasterInfo.MaxSerialNumberBsn)));
			builder2.AddSerialNumberRange(new SerialNumberRange(TheMasterInfo.IndexKnowledgeGuid, RangeSet.CreateFromFirstLast(0uL, TheMasterInfo.MaxSerialNumberBsn)));
			ContainedKnowledge containedKnowledge2 = builder2.FinishBuild();
			return new Knowledge(containedKnowledge, containedKnowledge2);
		}
	}

	public ulong CurrentStoreBsn => _bxStore.Reader.CurrentStoreBsn;

	public MasterInfo TheMasterInfo
	{
		get
		{
			EnsureCoreInfo();
			return _masterInfo;
		}
	}

	public IdCompressionInfoRw TheIdCompressionInfo
	{
		get
		{
			EnsureCoreInfo();
			return _idCompressionInfo;
		}
	}

	public ExtendedCoherencyInfo TheExtendedCoherencyInfo
	{
		get
		{
			EnsureCoreInfo();
			return _extendedCoherencyInfo;
		}
	}

	public CollabVectorClock TheCollabVectorClock
	{
		get
		{
			EnsureCoreInfo();
			return _collabVectorClock;
		}
	}

	public override bool ShouldDisableCorruptionChecks => _config.DisableCorruptionChecks;

	internal CellStorageConfig Config => _config;

	public DataElementGraphOnStore(BxStore bxStore, CellStorageConfig config, TransactionContext transactionContext = TransactionContext.Normal)
		: base(config.AssignStoreSerialNumbers, transactionContext)
	{
		_config = config;
		_bxStore = bxStore;
		_bxStore.AddUpdateEventHandler(OnBxStoreUpdated);
		_prefetchedDataElements = new DataElementCollection();
	}

	public DataElementGraphOnStore(HostBlobStore hostBlobStore, DisposalEscrow disposal, CellStorageConfig config, TransactionContext transactionContext = TransactionContext.Normal)
		: base(config.AssignStoreSerialNumbers, transactionContext)
	{
		_config = config;
		_bxStore = BxStoreOnBlobStore.Create(hostBlobStore);
		_bxStore.AddUpdateEventHandler(OnBxStoreUpdated);
		_prefetchedDataElements = new DataElementCollection();
	}

	public void AddPrefetchedDataElements(IEnumerable<DataElement> dataElements)
	{
		_prefetchedDataElements.AddDataElements(dataElements);
	}

	public void PrefetchGraphExcludeLeaves()
	{
		if (TheMasterInfo != null && TheMasterInfo.CachedCellSchemaId == CellStorageUsageConstants.GenericFdaSchemaId)
		{
			QueryChanges(0uL, null, ulong.MaxValue, allowFragments: false, includeDataElements: true, includeIndexChanges: true, excludeLeafData: true, excludeOdbData: true, excludeHashedData: false);
		}
	}

	protected IndexNode PreloadIndexNode(BxStore.IndexEntry bxStoreIndexEntry)
	{
		IndexSerialization.DeserializeValue(bxStoreIndexEntry, TheMasterInfo.IndexKnowledgeGuid, out var indexEntry, out var refCount, out var cellRefCount);
		return PreloadIndexNode(indexEntry, refCount, cellRefCount);
	}

	public QueryChangesResult QueryChanges(ulong bsnSince, SerialNumberKnowledge clientSerialNumberKnowledge, ulong dataElementBytesQuota, bool allowFragments, bool includeDataElements, bool includeIndexChanges, bool excludeLeafData, bool excludeOdbData, bool excludeHashedData, bool rawFragments = false, IList<RevisionId> clientKnownRevisionIds = null)
	{
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "DataElementGraph.QueryChanges"))
		{
			using PushGlobalGuidTable pushGlobalGuidTable = new PushGlobalGuidTable();
			QueryChangesResult queryChangesResult = new QueryChangesResult();
			queryChangesResult.AreChangesIncomplete = false;
			queryChangesResult.AreChangesFiltered = false;
			QueryChangesResult queryChangesResult2 = queryChangesResult;
			BlobTagExcludeFilter excludeFilter = ((!excludeHashedData) ? ((excludeLeafData || excludeOdbData) ? BlobTagExcludeFilter.ExcludeLeafOrOdbData : BlobTagExcludeFilter.None) : ((!excludeLeafData && !excludeOdbData) ? BlobTagExcludeFilter.ExcludeHashedData : BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData));
			bool flag;
			BxStore.ChangesQuery changesQuery2;
			FragmentAssemblingDataElementCollection fragmentAssemblingDataElementCollection;
			do
			{
				flag = false;
				BxStore.ChangesQuery changesQuery = new BxStore.ChangesQuery();
				changesQuery.BsnQuery = bsnSince;
				changesQuery.IndexIdQuery = StorageIndexId;
				changesQuery.BlobBytesQuota = ((dataElementBytesQuota != 0) ? new ulong?(dataElementBytesQuota) : ((ulong?)null));
				changesQuery.IndexChangesOnly = !includeDataElements;
				changesQuery.ExcludeFilter = excludeFilter;
				changesQuery2 = changesQuery;
				if (!includeDataElements && !includeIndexChanges)
				{
					EnsureCoreInfo();
					changesQuery2.QueriedBlobCollections = (ICollection<BxStore.BlobCollection>)ImmutableList<BxStore.BlobCollection>.Empty;
					changesQuery2.QueriedIndexChanges = (ICollection<BxStore.IndexEntry>)ImmutableList<BxStore.IndexEntry>.Empty;
					changesQuery2.UpdatedBsn = _bxStore.Reader.CurrentStoreBsn;
					changesQuery2.AreChangesIncomplete = false;
					queryChangesResult2.AreChangesFiltered = true;
				}
				else
				{
					using (new LogScope(ComponentId.DataElementGraph, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "Executing query"))
					{
						ExecuteBxStoreQueries(changesQuery2.AsEnumerable());
					}
					if (changesQuery2.UpdatedBsn < bsnSince && !ShouldDisableCorruptionChecks)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "Backing store failure. Query failed to advance the waterline. UpdatedBsn {0}, BsnSince {1}", new object[2] { changesQuery2.UpdatedBsn, bsnSince });
						Log.WriteTag(35768014u, ComponentId.DataElementGraph, Log.Level.Critical, message);
						throw new ErrorExceptionTag(35768015u, ErrorValue.InternalImplementationFailure20, message);
					}
				}
				if (_masterInfo == null)
				{
					if ((changesQuery2.QueriedBlobCollections.Count > 1 || (changesQuery2.QueriedIndexChanges != null && changesQuery2.QueriedIndexChanges.Count > 0)) && !ShouldDisableCorruptionChecks)
					{
						throw new ErrorExceptionTag(35768016u, ErrorValue.DataElementGraphCorruptBlobsWithoutMasterBlob, "Master blob not found, but other blobs exist");
					}
					queryChangesResult2.ConsumedBsnUpTo = 0uL;
					queryChangesResult2.UpdatedWaterline = changesQuery2.UpdatedBsn;
					IndexEntry entry = IndexEntry.ForRoot(DataElementGraphNodeId.Nil, SerialNumber.Nil);
					StorageIndex.Builder builder = new StorageIndex.Builder(DataElementId.New(), SerialNumber.New());
					builder.AddEntry(entry);
					queryChangesResult2.QueriedIndexEntries = builder.FinishBuild();
					return queryChangesResult2;
				}
				pushGlobalGuidTable.GuidTable = TheIdCompressionInfo.GuidTable;
				fragmentAssemblingDataElementCollection = new FragmentAssemblingDataElementCollection();
				using (new LogScope(ComponentId.DataElementGraph, Log.Level.VerboseEx, "DEG: Enumerating blob collections from BxStore query"))
				{
					HashSet<DataElementId> hashSet = new HashSet<DataElementId>(TheExtendedCoherencyInfo.OrphanedDataElementIds);
					foreach (BxStore.BlobCollection queriedBlobCollection in changesQuery2.QueriedBlobCollections)
					{
						if (queriedBlobCollection == null)
						{
							continue;
						}
						using (new LogScope(ComponentId.DataElementGraph, Log.Level.VerboseEx, "BlobCollection/DataElementId={0}", queriedBlobCollection.BlobCollectionId))
						{
							Enumerator<BxStore.Blob> enumerator2 = queriedBlobCollection.Blobs.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									BxStore.Blob current2 = enumerator2.Current;
									Log.WriteTag(35768017u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "BlobId={0}, Bsn={1}, Tag={2}", current2.BlobId, current2.Bsn, current2.Properties.Tag);
									if (current2.Bsn > changesQuery2.UpdatedBsn && !ShouldDisableCorruptionChecks)
									{
										string message2 = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure blob BSN {0} exceeds updated BSN {1}", new object[2] { current2.Bsn, changesQuery2.UpdatedBsn });
										Log.WriteTag(35768018u, ComponentId.DataElementGraph, Log.Level.Critical, message2);
										throw new ErrorExceptionTag(35768019u, ErrorValue.InternalImplementationFailure21, message2);
									}
									if (IsKnownMutableBlob(queriedBlobCollection.BlobCollectionId))
									{
										continue;
									}
									DataElement dataElement = DataElement.DataElementFromBlob(current2.Data, nullIfNotDataElement: true);
									Log.WriteTag(35768020u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "DataElement={0}, Bsn={1}, Tag={2}", current2.BlobId, current2.Bsn, current2.Properties.Tag);
									if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
									{
										if (dataElement is ObjectGroupFragment)
										{
											bool flag2 = false;
											bool flag3 = false;
											ObjectGroupFragment objectGroupFragment = (ObjectGroupFragment)dataElement;
											Enumerator<ObjectStateInObjectGroup> enumerator3 = objectGroupFragment.ObjectStates.GetEnumerator();
											try
											{
												while (enumerator3.MoveNext())
												{
													ObjectStateInObjectGroup current3 = enumerator3.Current;
													flag2 |= (current3 is ObjectStateInlinedData || current3 is ObjectStatePartialData) && current3.IsLeaf;
													flag3 |= (!(current3 is ObjectStateInlinedData) && !(current3 is ObjectStatePartialData)) || !current3.IsLeaf;
												}
											}
											finally
											{
												((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
											}
											if (flag2 && flag3)
											{
												Log.WriteTag(35768021u, ComponentId.DataElementGraph, Log.Level.Warning, "Unexpected: ObjectGroupFragment with leaf and non-leaf data");
											}
											Log.WriteTag(35768022u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "{0} ObjectGroupFragment detected", flag2 ? "Leaf" : "Non-leaf");
										}
										else if (dataElement is ObjectDataBlobFragment)
										{
											_ = (ObjectDataBlobFragment)dataElement;
										}
									}
									if (dataElement != null)
									{
										if (!_config.DisableCorruptionChecks && _masterInfo.MaxSerialNumberBsn != 0 && current2.Bsn > _masterInfo.MaxSerialNumberBsn)
										{
											string message3 = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure BSN of blob ({0}) for data element > MaxSerialNumberBsn ({1})", new object[2] { current2.Bsn, _masterInfo.MaxSerialNumberBsn });
											Log.WriteTag(35768023u, ComponentId.DataElementGraph, Log.Level.Critical, message3);
											throw new ErrorExceptionTag(35768024u, ErrorValue.InternalImplementationFailure22, message3);
										}
										if (hashSet.Contains(dataElement.Id) || (dataElement is DataElementFragment && hashSet.Contains(dataElement.IdOrFragmentOfId)))
										{
											Log.WriteTag(35768025u, ComponentId.DataElementGraph, Log.Level.Verbose, "Excluded Data Element {0} from QueryChanges results because it is an orphan (or a fragment of an orphan) in Extended Coherency Info.", dataElement);
										}
										else
										{
											fragmentAssemblingDataElementCollection.AddDataElement(dataElement);
										}
										if (dataElement is CellManifest cellManifest && clientSerialNumberKnowledge != null && clientKnownRevisionIds != null && (clientSerialNumberKnowledge.IsSerialNumberKnown(cellManifest.SerialNumber) || (cellManifest.OriginalRevisionSerialNumber != SerialNumber.Nil && clientSerialNumberKnowledge.IsSerialNumberKnown(cellManifest.OriginalRevisionSerialNumber))))
										{
											clientKnownRevisionIds.Add(cellManifest.CurrentRevisionId);
										}
									}
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
							}
						}
					}
				}
				if (changesQuery2.AreChangesIncomplete && fragmentAssemblingDataElementCollection.Count == 0)
				{
					flag = true;
					bsnSince = changesQuery2.UpdatedBsn;
				}
			}
			while (flag);
			Func<DataElementFragment, bool> funcIsOkayToUseExcludedStateInThisFragment = delegate(DataElementFragment fragment)
			{
				if (excludeLeafData || excludeOdbData)
				{
					return true;
				}
				return excludeHashedData && fragment.HashesOf.Count > 0;
			};
			if (allowFragments)
			{
				if (!rawFragments)
				{
					fragmentAssemblingDataElementCollection.AssembleFragments(removeFragments: false, null, funcIsOkayToUseExcludedStateInThisFragment);
				}
			}
			else
			{
				List<DataElementFragment> fragments = new List<DataElementFragment>();
				fragmentAssemblingDataElementCollection.AssembleFragments(removeFragments: true, delegate(DataElementFragment fragment)
				{
					if (clientSerialNumberKnowledge == null || !clientSerialNumberKnowledge.IsSerialNumberKnown(fragment.SerialNumberOf))
					{
						fragments.Add(fragment);
					}
				}, funcIsOkayToUseExcludedStateInThisFragment);
				IEnumerable<DataElementId> enumerable = fragments.Select((DataElementFragment x) => x.FragmentOf).Distinct();
				using (new LogScope(ComponentId.DataElementGraph, Log.Level.Verbose, "Full DEs requested. Querying {0} remaining partial data elements", enumerable.Count()))
				{
					if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
					{
						foreach (DataElementId item in enumerable)
						{
							Log.WriteTag(35768026u, ComponentId.DataElementGraph, Log.Level.Verbose, "Querying DE={0}", item);
						}
					}
					fragmentAssemblingDataElementCollection.AddDataElements(QueryDataElementsById(enumerable, throwIfAnyNotFound: true));
				}
			}
			if (!changesQuery2.AreChangesIncomplete)
			{
				StorageIndex.Builder builder2 = new StorageIndex.Builder(DataElementId.New(), SerialNumber.New());
				if (changesQuery2.QueriedIndexChanges != null)
				{
					foreach (BxStore.IndexEntry queriedIndexChange in changesQuery2.QueriedIndexChanges)
					{
						if (queriedIndexChange.Bsn > changesQuery2.UpdatedBsn && !ShouldDisableCorruptionChecks)
						{
							string message4 = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure index entry BSN {0} exceeds updated BSN {1}", new object[2] { queriedIndexChange.Bsn, changesQuery2.UpdatedBsn });
							Log.WriteTag(35768027u, ComponentId.DataElementGraph, Log.Level.Critical, message4);
							throw new ErrorExceptionTag(35768028u, ErrorValue.InternalImplementationFailure23, message4);
						}
						if (queriedIndexChange.Value.ValueData != null)
						{
							IndexNode indexNode = PreloadIndexNode(queriedIndexChange);
							if (indexNode.RefCount > 0)
							{
								builder2.AddEntry(indexNode.IndexEntry);
							}
						}
					}
				}
				queryChangesResult2.QueriedIndexEntries = builder2.FinishBuild();
			}
			queryChangesResult2.QueriedDataElements = fragmentAssemblingDataElementCollection;
			queryChangesResult2.AreChangesIncomplete = changesQuery2.AreChangesIncomplete;
			queryChangesResult2.UpdatedWaterline = changesQuery2.UpdatedBsn;
			if (changesQuery2.AreChangesIncomplete)
			{
				queryChangesResult2.ConsumedBsnUpTo = 0uL;
			}
			else
			{
				queryChangesResult2.ConsumedBsnUpTo = ((_masterInfo.MaxSerialNumberBsn != 0) ? _masterInfo.MaxSerialNumberBsn : changesQuery2.UpdatedBsn);
			}
			AddPrefetchedDataElements(queryChangesResult2.QueriedDataElements);
			if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.Verbose))
			{
				Log.WriteTag(35768029u, ComponentId.DataElementGraph, Log.Level.Verbose, "Success. # DEs={0}, Complete={1}, DataSize={2}, UpdatedWaterLine={3}, ConsumedBsnUpTo={4}", queryChangesResult2.QueriedDataElements.Count, !queryChangesResult2.AreChangesIncomplete, queryChangesResult2.QueriedDataElements.TotalObjectDataSize, queryChangesResult2.UpdatedWaterline, queryChangesResult2.ConsumedBsnUpTo);
			}
			return queryChangesResult2;
		}
	}

	private void ExecuteBxStoreQueries(IEnumerable<StoreQuery> queries)
	{
		BxStore.BlobCollectionQuery blobCollectionQuery = null;
		IdCompressionInfoQuery idCompressionInfoQuery = null;
		if (!_retrievedMasterInfo)
		{
			BxStore.BlobCollectionQuery blobCollectionQuery2 = new BxStore.BlobCollectionQuery();
			blobCollectionQuery2.BlobCollectionId = MasterBlobId;
			blobCollectionQuery = blobCollectionQuery2;
			idCompressionInfoQuery = new IdCompressionInfoQuery();
		}
		_bxStore.Reader.ExecuteQuery(queries.Concat(new StoreQuery[2] { blobCollectionQuery, idCompressionInfoQuery }), base.CurrentTransactionContext);
		if (!_retrievedMasterInfo)
		{
			if (blobCollectionQuery.QueriedBlobCollection != null)
			{
				_masterInfo = MasterInfo.FromBlob(blobCollectionQuery.QueriedBlobCollection);
				_masterInfo.Lineage.SetMaxGenerations(Config.MaxGenerationsInLineage);
			}
			if (!BypassStoreConfigurationRwChecks && _masterInfo != null && _masterInfo.StoreConfiguration != null && _masterInfo.StoreConfiguration.DisableReads)
			{
				throw new ErrorExceptionTag(35768030u, ErrorValue.ReadDisabled);
			}
			_idCompressionInfo = new IdCompressionInfoRw(idCompressionInfoQuery.IdCompressionInfo);
			_retrievedMasterInfo = true;
		}
	}

	public void QueryWaterlines(out ulong bsnWaterline, out ulong bsnConsumedUpTo)
	{
		EnsureCoreInfo();
		ulong num = ((_masterInfo != null) ? _masterInfo.MaxSerialNumberBsn : 0);
		bsnWaterline = _bxStore.Reader.CurrentStoreBsn;
		bsnConsumedUpTo = ((num != 0) ? num : _bxStore.Reader.CurrentStoreBsn);
	}

	public DataElementCollection QueryDataElementsById(IEnumerable<DataElementId> dataElementIds, bool throwIfAnyNotFound)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.Verbose, "DataElementStore QueryDataElementsById"))
		{
			using PushGlobalGuidTable pushGlobalGuidTable = new PushGlobalGuidTable();
			List<BxStore.BlobCollectionQuery> list = new List<BxStore.BlobCollectionQuery>(dataElementIds.Select((DataElementId x) => new BxStore.BlobCollectionQuery
			{
				BlobCollectionId = x.Value
			}));
			ExecuteBxStoreQueries(list);
			pushGlobalGuidTable.GuidTable = TheIdCompressionInfo.GuidTable;
			FragmentAssemblingDataElementCollection fragmentAssemblingDataElementCollection = new FragmentAssemblingDataElementCollection();
			foreach (BxStore.BlobCollectionQuery item in list)
			{
				if (item.QueriedBlobCollection == null)
				{
					if (throwIfAnyNotFound)
					{
						throw new ErrorExceptionTag(35768031u, ErrorValue.ReferencedDataElementNotFound);
					}
					continue;
				}
				Enumerator<BxStore.Blob> enumerator2 = item.QueriedBlobCollection.Blobs.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						BxStore.Blob current2 = enumerator2.Current;
						fragmentAssemblingDataElementCollection.AddDataElement(DataElement.DataElementFromBlob(current2.Data, nullIfNotDataElement: false));
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			fragmentAssemblingDataElementCollection.AssembleFragments();
			AddPrefetchedDataElements(fragmentAssemblingDataElementCollection);
			return fragmentAssemblingDataElementCollection;
		}
	}

	protected override ArrayGuid OnGetStoredCellStorageSchemaId()
	{
		if (TheMasterInfo == null)
		{
			return ArrayGuid.Empty;
		}
		return TheMasterInfo.CachedCellSchemaId;
	}

	protected override DataElement OnGetCachedDataElement(DataElementId dataElementId)
	{
		_prefetchedDataElements.TryGetDataElement(dataElementId, out var dataElement);
		return dataElement;
	}

	protected override IEnumerable<DataElement> OnCacheDataElements(ImmutableList<DataElementId> dataElementIds)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
		{
			BxStore.BlobCollectionQuery[] array = ((IEnumerable<DataElementId>)dataElementIds).Select((DataElementId id) => new BxStore.BlobCollectionQuery
			{
				BlobCollectionId = id.Value
			}).ToArray();
			_bxStore.Reader.ExecuteQuery(array, base.CurrentTransactionContext);
			DataElement[] array2 = new DataElement[dataElementIds.Count];
			int num = 0;
			BxStore.BlobCollectionQuery[] array3 = array;
			foreach (BxStore.BlobCollectionQuery blobCollectionQuery in array3)
			{
				if (blobCollectionQuery.QueriedBlobCollection == null)
				{
					continue;
				}
				FragmentAssemblingDataElementCollection fragmentAssemblingDataElementCollection = new FragmentAssemblingDataElementCollection();
				Enumerator<BxStore.Blob> enumerator = blobCollectionQuery.QueriedBlobCollection.Blobs.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						BxStore.Blob current = enumerator.Current;
						fragmentAssemblingDataElementCollection.AddDataElement(DataElement.DataElementFromBlob(current.Data, nullIfNotDataElement: false));
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
				fragmentAssemblingDataElementCollection.AssembleFragments();
				if (!fragmentAssemblingDataElementCollection.TryGetDataElement(new DataElementId(blobCollectionQuery.BlobCollectionId), out var dataElement))
				{
					dataElement = GetMissingDataElement(new DataElementId(blobCollectionQuery.BlobCollectionId));
					if (dataElement == null)
					{
						throw new ErrorExceptionTag(35768032u, ErrorValue.ReferencedDataElementNotFound);
					}
				}
				array2[num] = dataElement;
				num = checked(num + 1);
			}
			IEnumerable<DataElement> enumerable = array2.Take(num);
			AddPrefetchedDataElements(enumerable);
			return enumerable;
		}
	}

	protected override DataElementCollection OnGetDataElementFragments(DataElementId dataElementId, SerialNumberKnowledge serialNumberKnowledge, ulong quota)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
		{
			RangeSet bsnsOfBlobsToExclude = null;
			SerialNumberRange serialNumberRange = serialNumberKnowledge.SerialNumberRanges.FirstOrDefault((SerialNumberRange serialNumberRange2) => serialNumberRange2.Guid == TheMasterInfo.DataElementKnowledgeGuid);
			if (serialNumberRange != null)
			{
				bsnsOfBlobsToExclude = serialNumberRange.RangeSet;
			}
			BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
			blobCollectionQuery.BlobCollectionId = dataElementId.Value;
			blobCollectionQuery.BlobQuota = quota;
			blobCollectionQuery.AlwaysReturnAtLeastOneBlob = true;
			blobCollectionQuery.BsnsOfBlobsToExclude = bsnsOfBlobsToExclude;
			BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
			_bxStore.Reader.ExecuteQuery(blobCollectionQuery2.AsEnumerable(), base.CurrentTransactionContext);
			if (blobCollectionQuery2.QueriedBlobCollection == null)
			{
				throw new ErrorExceptionTag(35768033u, ErrorValue.ReferencedDataElementNotFound);
			}
			ulong num = quota;
			FragmentAssemblingDataElementCollection fragmentAssemblingDataElementCollection = new FragmentAssemblingDataElementCollection();
			Enumerator<BxStore.Blob> enumerator = blobCollectionQuery2.QueriedBlobCollection.Blobs.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					BxStore.Blob current = enumerator.Current;
					DataElement dataElement = DataElement.DataElementFromBlob(current.Data, nullIfNotDataElement: false);
					if (!serialNumberKnowledge.IsSerialNumberKnown(dataElement.SerialNumber))
					{
						if (num < dataElement.TotalObjectDataSize && fragmentAssemblingDataElementCollection.Count > 0)
						{
							break;
						}
						fragmentAssemblingDataElementCollection.AddDataElement(dataElement);
						num = Utils.SubtractMinZero(num, dataElement.TotalObjectDataSize);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			fragmentAssemblingDataElementCollection.AssembleFragments();
			return fragmentAssemblingDataElementCollection;
		}
	}

	protected override DataElementInfo OnGetDataElementInfo(DataElementId dataElementId, bool nullIfNotFound)
	{
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.VerboseEx, "Get DE info for DE={0}", dataElementId.ToString()))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery = new BxStore.BlobCollectionInfoQuery();
				blobCollectionInfoQuery.BlobCollectionId = dataElementId.Value;
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery2 = blobCollectionInfoQuery;
				_bxStore.Reader.ExecuteQuery(blobCollectionInfoQuery2.AsEnumerable(), base.CurrentTransactionContext);
				if (blobCollectionInfoQuery2.BlobCollectionInfo == null)
				{
					if (nullIfNotFound)
					{
						return null;
					}
					throw new ErrorExceptionTag(35768034u, ErrorValue.ReferencedDataElementNotFound);
				}
				return DataElementCacheSerialization.ReadDecValue(blobCollectionInfoQuery2.BlobCollectionInfo, _masterInfo.DataElementKnowledgeGuid);
			}
		}
	}

	protected override bool OnGetIndexEntry(IndexNodeId indexNodeId, out IndexEntry indexEntry, out int refCount, out int cellRefCount)
	{
		using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
		{
			BxStore.IndexQuery indexQuery = new BxStore.IndexQuery();
			indexQuery.IndexId = StorageIndexId;
			indexQuery.Key = indexNodeId.ToBinaryId;
			BxStore.IndexQuery indexQuery2 = indexQuery;
			_bxStore.Reader.ExecuteQuery(indexQuery2.AsEnumerable(), base.CurrentTransactionContext);
			if (indexQuery2.Entry == null)
			{
				indexEntry = null;
				refCount = 0;
				cellRefCount = 0;
				return false;
			}
			IndexSerialization.DeserializeValue(indexQuery2.Entry, TheMasterInfo.IndexKnowledgeGuid, out indexEntry, out refCount, out cellRefCount);
			return true;
		}
	}

	protected override DataElement OnAddDataElement(DataElement dataElement, bool assignStoreSerialNumbers)
	{
		checked
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				if (_config.AllocateHashes != null)
				{
					Atom hashableData = dataElement.GetHashableData();
					if (hashableData != null)
					{
						dataElement.Hashes.Merge(_config.AllocateHashes(hashableData, base.CellSchemaId));
					}
				}
				bool dataElementHasHashes = dataElement.Hashes.Count > 0;
				Func<ObjectStateInObjectGroup, BlobTag> objectGroupStateSelector;
				Func<ObjectDataBlobState, BlobTag> objectDataBlobStateSelector;
				if (base.CellSchemaId == CellStorageUsageConstants.GenericFdaSchemaId || (!NonGenericFdaSchemaUpdate && base.CellSchemaId == ArrayGuid.Empty))
				{
					objectGroupStateSelector = delegate(ObjectStateInObjectGroup objectState)
					{
						if (objectState.IsLeaf && dataElementHasHashes)
						{
							return BlobTag.HashedData | BlobTag.LeafOrOdbData;
						}
						if (objectState.IsLeaf)
						{
							return BlobTag.LeafOrOdbData;
						}
						return (!dataElementHasHashes) ? BlobTag.General : BlobTag.HashedData;
					};
					objectDataBlobStateSelector = null;
				}
				else
				{
					objectGroupStateSelector = (ObjectStateInObjectGroup objectState) => BlobTag.General;
					objectDataBlobStateSelector = (ObjectDataBlobState objectDataBlobState) => (!dataElementHasHashes) ? BlobTag.LeafOrOdbData : (BlobTag.HashedData | BlobTag.LeafOrOdbData);
				}
				ICollection<Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>> collection = DataElementFragmentation.FragmentDataElement(dataElement, _config.StoreFragmentSize, objectGroupStateSelector, objectDataBlobStateSelector);
				List<Tuple<DataElement, BlobTag, FragmentReason, ulong>> list = new List<Tuple<DataElement, BlobTag, FragmentReason, ulong>>(collection.Count);
				DataElement dataElement2 = null;
				bool flag = false;
				foreach (Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> item13 in collection)
				{
					foreach (Tuple<DataElement, FragmentReason> item14 in item13.Item2)
					{
						DataElement item = item14.Item1;
						FragmentReason item2 = item14.Item2;
						if (item2 != FragmentReason.OverQuota)
						{
							dataElement2 = item;
							flag = true;
						}
						else if (!flag)
						{
							dataElement2 = item;
						}
					}
				}
				foreach (Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> item15 in collection)
				{
					BlobTag item3 = item15.Item1;
					foreach (Tuple<DataElement, FragmentReason> item16 in item15.Item2)
					{
						DataElement item4 = item16.Item1;
						FragmentReason item5 = item16.Item2;
						if (item5 == FragmentReason.OverQuota)
						{
							list.Add(new Tuple<DataElement, BlobTag, FragmentReason, ulong>(item4, item3, item5, (item4 != dataElement2) ? _batchReserveBsnAllocator.AllocateBsn() : _pendingUpdate.AllocateBsn()));
						}
					}
				}
				foreach (Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> item17 in collection)
				{
					BlobTag item6 = item17.Item1;
					foreach (Tuple<DataElement, FragmentReason> item18 in item17.Item2)
					{
						DataElement item7 = item18.Item1;
						FragmentReason item8 = item18.Item2;
						if (item8 != FragmentReason.OverQuota)
						{
							list.Add(new Tuple<DataElement, BlobTag, FragmentReason, ulong>(item7, item6, item8, (item7 != dataElement2) ? _batchReserveBsnAllocator.AllocateBsn() : _pendingUpdate.AllocateBsn()));
						}
					}
				}
				SerialNumber serialNumber = (assignStoreSerialNumbers ? new SerialNumber(TheMasterInfo.DataElementKnowledgeGuid, list[list.Count - 1].Item4) : dataElement.SerialNumber);
				ImmutableList<BxStore.Blob> val = ImmutableList<BxStore.Blob>.Empty;
				foreach (Tuple<DataElement, BlobTag, FragmentReason, ulong> item19 in list)
				{
					DataElement item9 = item19.Item1;
					BlobTag item10 = item19.Item2;
					FragmentReason item11 = item19.Item3;
					ulong item12 = item19.Item4;
					DataElement dataElement3;
					if (item9 is DataElementFragment dataElementFragment)
					{
						SerialNumber serialNumber2 = new SerialNumber(TheMasterInfo.DataElementKnowledgeGuid, item12);
						dataElement3 = dataElementFragment.CloneFragment(serialNumber2, serialNumber);
					}
					else
					{
						dataElement3 = (assignStoreSerialNumbers ? item9.Clone(serialNumber) : item9);
					}
					uint blobId = (uint)val.Count;
					val = val.Add(new BxStore.Blob(blobId, item12, dataElement3.SerializeDataElement(_config.EnableLocalIdCompression), new BxStore.BlobProperties(item10, 0u, uint.MaxValue, item11 == FragmentReason.OverQuota)));
				}
				_pendingDataElementBlobCollections[dataElement.Id] = val;
				return assignStoreSerialNumbers ? dataElement.Clone(serialNumber) : dataElement;
			}
		}
	}

	protected override SerialNumber OnAllocateIndexSerialNumber()
	{
		if (_pendingUpdate == null)
		{
			throw new InvalidOperationException("StartUpdateTransaction not called");
		}
		return new SerialNumber(TheMasterInfo.IndexKnowledgeGuid, _pendingUpdate.AllocateBsn());
	}

	protected override void OnStartUpdateTransaction(StoreUpdateOptions options)
	{
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.Info, "Starting update transaction"))
		{
			_pendingUpdate = _bxStore.CreateUpdate(options);
			_batchReserveBsnAllocator = new BatchReserveBsnAllocator(_pendingUpdate, 24);
			_pendingUpdate.UpdatingAgent = this;
			_pendingDataElementBlobCollections = new Dictionary<DataElementId, ImmutableList<BxStore.Blob>>();
			EnsureCoreInfo();
			if (TheMasterInfo == null)
			{
				ArrayGuid dataElementKnowledgeGuid = ((!_config.UseWaterlineGuidForSerialNumberKnowledge || _config.WaterlineGuid == ArrayGuid.Empty || _config.WaterlineGuid.NotGuid() == ArrayGuid.Empty) ? ArrayGuid.NewGuid() : _config.WaterlineGuid);
				_masterInfo = new MasterInfo
				{
					DataElementKnowledgeGuid = dataElementKnowledgeGuid,
					IndexKnowledgeGuid = dataElementKnowledgeGuid.NotGuid()
				};
				_masterInfo.Lineage.SetMaxGenerations(Config.MaxGenerationsInLineage);
				TheIdCompressionInfo.AddGuidToGuidTable(_masterInfo.DataElementKnowledgeGuid, _masterInfo.IndexKnowledgeGuid);
			}
			if (!BypassStoreConfigurationRwChecks && _masterInfo != null && _masterInfo.StoreConfiguration != null && _masterInfo.StoreConfiguration.DisableWrites)
			{
				throw new ErrorExceptionTag(35768035u, ErrorValue.WriteDisabled);
			}
			NonGenericFdaSchemaUpdate = false;
		}
	}

	protected override void OnCommitUpdateTransaction(ICollection<KeyValuePair<Node, bool>> pendingNodes, SerialNumberKnowledge.Builder serialNumberKnowledgeBuilder, ulong clientCurrentWaterline, Knowledge clientCurrentKnowledge, out ulong updatedWaterline, TransactionContext transactionContext, IReadOnlyList<ContentProperty> contentPropertyUpdates)
	{
		checked
		{
			using (new LogScope(ComponentId.DataElementGraph, Log.Level.Verbose, "DataElementGraphOnStore.CommitChanges"))
			{
				using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
				{
					if (_pendingUpdate == null)
					{
						throw new InvalidOperationException("StartUpdateTransaction not called");
					}
					if (_pendingUpdate.TransactionContext != transactionContext)
					{
						throw new InvalidOperationException();
					}
					bool flag = _pendingUpdate.BlackBoxWriter.ShouldWrite(BlackBoxVerbosity.High);
					BlackBoxDataElementGraphRecord.Builder builder = new BlackBoxDataElementGraphRecord.Builder(flag);
					builder.UserAgent = base.UpdateForUserAgent;
					builder.ExtendedCoherencyWrite = base.IsExtendedCoherencyUpdate;
					builder.OverwroteExtendedCoherencyChanges = _overwroteExtendedCoherencyChanges;
					BlackBoxDataElementGraphRecord.Builder builder2 = builder;
					bool flag2 = false;
					if (pendingNodes.Any() && base.CurrentTransactionContext != TransactionContext.MultiSession)
					{
						for (int num = TheExtendedCoherencyInfo.OrphanedDataElementIds.Count - 1; num >= 0; num--)
						{
							DataElementId id = TheExtendedCoherencyInfo.OrphanedDataElementIds[num];
							DataElementNode dataElementNode = FindDataElementNode(id, DeLoadSource.FromDec, nullIfNotFound: true);
							if (dataElementNode != null)
							{
								if (!base.IsExtendedCoherencyUpdate && dataElementNode.RefCount == 0)
								{
									_pendingUpdate.DeleteBlobCollection(new BinaryId[1] { id.Value });
									builder2.AddExtendedCoherencyDataElementsDeleted(id);
									if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
									{
										Log.WriteTag(35768064u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Deleting extended coherency orphan DE={0}", id.ToString());
									}
								}
								if (base.IsExtendedCoherencyUpdate && dataElementNode.RefCount > 0)
								{
									TheExtendedCoherencyInfo.OrphanedDataElementIds.RemoveAt(num);
									if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
									{
										Log.WriteTag(35768065u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Removing DE={0} from Extended Coherency Info. The Data Element has been reattached.", id.ToString());
									}
								}
							}
						}
						if (!base.IsExtendedCoherencyUpdate)
						{
							_pendingUpdate.DeleteBlobCollection(new BinaryId[1] { ExtendedCoherencyBlobId });
							flag2 = true;
							Log.WriteTag(35768066u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Deleting extended coherency info (if any)");
						}
					}
					IEnumerable<Node> enumerable = pendingNodes.Select((KeyValuePair<Node, bool> x) => x.Key);
					if (transactionContext == TransactionContext.FinalMultiSession)
					{
						HashSet<Node> hashSet = new HashSet<Node>(enumerable);
						BxStore.ChangesQuery changesQuery = new BxStore.ChangesQuery();
						changesQuery.IndexIdQuery = BxStoreOnBlobStore.BlobCollectionIndexId;
						changesQuery.IndexChangesOnly = true;
						BxStore.ChangesQuery changesQuery2 = changesQuery;
						BxStore.MultiSessionModificationsQuery multiSessionModificationsQuery = new BxStore.MultiSessionModificationsQuery();
						multiSessionModificationsQuery.IndexId = StorageIndexId;
						BxStore.MultiSessionModificationsQuery multiSessionModificationsQuery2 = multiSessionModificationsQuery;
						_bxStore.Reader.ExecuteQuery(new StoreQuery[2] { changesQuery2, multiSessionModificationsQuery2 }, transactionContext);
						foreach (BinaryId item in changesQuery2.QueriedIndexChanges.Select((BxStore.IndexEntry x) => x.Key))
						{
							if (!IsKnownMutableBlob(item))
							{
								DataElementId id2 = new DataElementId(item.AsExtendedGuid);
								DataElementNode dataElementNode2 = FindDataElementNode(id2, DeLoadSource.FromDec, nullIfNotFound: true);
								if (dataElementNode2 != null && dataElementNode2.RefCount == 0)
								{
									hashSet.Add(dataElementNode2);
								}
							}
						}
						BinaryId[] blobCollectionIds = multiSessionModificationsQuery2.BlobCollectionIds;
						foreach (BinaryId binaryId in blobCollectionIds)
						{
							if (!IsKnownMutableBlob(binaryId))
							{
								DataElementId dataElementId = new DataElementId(binaryId);
								DataElementNode dataElementNode3 = FindDataElementNode(dataElementId, DeLoadSource.FromDec);
								hashSet.Add(dataElementNode3);
								if (dataElementNode3 != null && dataElementNode3.RefCount > 0)
								{
									_pendingUpdate.CommitMultiSessionUpdateBlob(binaryId);
									builder2.AddMultiSessionDataElementCommits(dataElementId, dataElementNode3.SerializedSize);
									Log.WriteTag(35768069u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Committing previously written multi-session DE={0}", dataElementId);
								}
								else
								{
									Log.WriteTag(35768070u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Previously written multi-session DE={0} is no longer referenced ", dataElementId);
								}
							}
						}
						BinaryId[] keys = multiSessionModificationsQuery2.Keys;
						foreach (BinaryId binaryId2 in keys)
						{
							IndexNodeId indexNodeId = IndexNodeId.Create(binaryId2);
							IndexNode indexNode = FindIndexNode(indexNodeId);
							hashSet.Add(indexNode);
							if (indexNode != null && indexNode.RefCount > 0)
							{
								_pendingUpdate.CommitMultiSessionIndexUpdate(StorageIndexId, binaryId2);
								builder2.AddMultiSessionKeyCommits(indexNodeId);
								Log.WriteTag(35768071u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Committing previously written multi-session Index Key={0}", indexNodeId);
							}
							else
							{
								Log.WriteTag(35768072u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Previously written multi-session DE={0} is no longer referenced ", indexNodeId);
							}
						}
						enumerable = hashSet;
					}
					BxStore.MultiSessionModificationsQuery multiSessionModificationsQuery3 = null;
					if (base.CurrentTransactionContext == TransactionContext.MultiSession)
					{
						BxStore.MultiSessionModificationsQuery multiSessionModificationsQuery4 = new BxStore.MultiSessionModificationsQuery();
						multiSessionModificationsQuery4.IndexId = StorageIndexId;
						multiSessionModificationsQuery3 = multiSessionModificationsQuery4;
						_bxStore.Reader.ExecuteQuery(new StoreQuery[1] { multiSessionModificationsQuery3 }, transactionContext);
					}
					foreach (Node item2 in enumerable)
					{
						if (item2 is DataElementNode dataElementNode4)
						{
							bool flag3 = true;
							bool flag4 = multiSessionModificationsQuery3?.BlobCollectionIds.Contains(dataElementNode4.Id.Value) ?? false;
							if (item2.RefCount == 0 && ((flag4 && base.MultiSessionGraphMode == MultiSessionGraphMode.Standard) || base.CurrentTransactionContext != TransactionContext.MultiSession))
							{
								if (base.IsExtendedCoherencyUpdate)
								{
									_extendedCoherencyInfo.OrphanedDataElementIds.Add(dataElementNode4.Id);
									if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
									{
										Log.WriteTag(35768073u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Adding DE to extended coherency info as orphan, DE={0}", dataElementNode4.Id.ToString());
									}
									builder2.AddDataElementsOrphanedToExtendedCoherency(dataElementNode4.Id);
								}
								else
								{
									flag3 = false;
									_pendingUpdate.DeleteBlobCollection(new BinaryId[1] { dataElementNode4.Id.Value });
									_pendingDataElementBlobCollections.Remove(dataElementNode4.Id);
									builder2.AddDataElementsDeleted(dataElementNode4.Id, dataElementNode4.SerializedSize);
									if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
									{
										Log.WriteTag(35768074u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Deleting orphan DE={0}, Type={1}", dataElementNode4.Id.ToString(), dataElementNode4.GetType().Name);
									}
								}
								RemoveOrphanedNode(dataElementNode4);
							}
							if (_pendingDataElementBlobCollections.TryGetValue(dataElementNode4.Id, out var value))
							{
								_pendingUpdate.PutBlobCollection(dataElementNode4.Id.Value, value, BlobChangeFrequency.Frequent, DataElementCacheSerialization.SerializeToDecValue(dataElementNode4, _masterInfo.DataElementKnowledgeGuid));
								builder2.CountOfDataElementBytesAdded += ((IEnumerable<BxStore.Blob>)value).Aggregate(0uL, (ulong acc, BxStore.Blob blob) => acc + (ulong)blob.Data.Length);
								if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
								{
									Log.WriteTag(35768075u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Adding new DE={0}, RefCount={1}", dataElementNode4.ToDiagnosticString(), dataElementNode4.RefCount);
								}
							}
							else if (flag3)
							{
								_pendingUpdate.UpdateBlobCollectionInfo(dataElementNode4.Id.Value, DataElementCacheSerialization.SerializeToDecValue(dataElementNode4, _masterInfo.DataElementKnowledgeGuid));
								if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
								{
									Log.WriteTag(35768076u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Updating DE info for DE={0} (ref count changed), RefCount={1}", dataElementNode4.ToDiagnosticString(), dataElementNode4.RefCount);
								}
							}
						}
						if (!(item2 is IndexNode indexNode2))
						{
							continue;
						}
						if (item2.RefCount == 0)
						{
							_pendingUpdate.UpdateIndex(StorageIndexId, indexNode2.IndexNodeId.ToBinaryId, BxStore.IndexValue.Nil, 0uL);
							builder2.AddIndexNodesDeleted(indexNode2.IndexNodeId);
							if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
							{
								Log.WriteTag(35768077u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Deleting index entry, key={0}, type={1}", indexNode2.IndexNodeId.ToString(), indexNode2.GetType().Name);
							}
							continue;
						}
						if (indexNode2 is RevisionIndexNode && indexNode2.Child.IsNil)
						{
							throw new ErrorExceptionTag(35768078u, ErrorValue.InvalidRevisionIdIndexUpdate);
						}
						BxStore.IndexEntry indexEntry = _pendingUpdate.UpdateIndex(StorageIndexId, indexNode2.IndexNodeId.ToBinaryId, new BxStore.IndexValue(IndexSerialization.SerializeToValue(indexNode2)), indexNode2.SerialNumber.Sequential);
						builder2.AddIndexNodesUpdated(indexNode2.IndexNodeId);
						if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
						{
							Log.WriteTag(35768079u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Updating index entry, key={0}, value={1}, refs={2}", indexNode2.IndexNodeId.ToString(), indexNode2.ToString(), indexNode2.RefCount);
						}
						indexNode2.SetCommittedSerialNumber(new SerialNumber(_masterInfo.IndexKnowledgeGuid, indexEntry.Bsn));
						if (indexNode2.IndexNodeId.IsRoot)
						{
							StorageManifestNode storageManifestNode = FindDataElementNode<StorageManifestNode>(indexNode2.Child, DeLoadSource.OnlyIfLoaded, nullIfNotFound: true);
							StorageManifest storageManifest = ((storageManifestNode != null) ? ((StorageManifest)storageManifestNode.TheDataElementIfLoaded) : null);
							if (storageManifest != null)
							{
								_masterInfo.CachedCellSchemaId = storageManifest.SchemaId;
							}
						}
					}
					if (pendingNodes.Count > 0)
					{
						_masterInfo.Lineage.CreateNewGenerationId();
					}
					BuildNumber buildNumber = HostServices.Current.GetBuildNumber();
					if (_masterInfo.MaxSerialNumberBsn == 0)
					{
						_masterInfo.CreationTime = DateTime.UtcNow;
						_masterInfo.CreationBuildNumber = buildNumber;
					}
					ulong maxSerialNumberBsn = _masterInfo.MaxSerialNumberBsn;
					_masterInfo.MaxSerialNumberBsn = _pendingUpdate.AllocateBsn();
					_batchReserveBsnAllocator = null;
					if (transactionContext == TransactionContext.Normal || transactionContext == TransactionContext.FinalMultiSession)
					{
						_masterInfo.LastModifiedSession = base.SessionId;
					}
					if (_masterInfo.IsDirty)
					{
						_masterInfo.LastModifiedTime = DateTime.UtcNow;
						_masterInfo.LastModifiedBuildNumber = buildNumber;
						_masterInfo.LastModifiedUserAgent = base.UpdateForUserAgent;
						_masterInfo.ChangeCount++;
						if (_masterInfo.BuildNumberRangeMin.IsNil || buildNumber < _masterInfo.BuildNumberRangeMin)
						{
							_masterInfo.BuildNumberRangeMin = buildNumber;
						}
						if (_masterInfo.BuildNumberRangeMax.IsNil || buildNumber > _masterInfo.BuildNumberRangeMax)
						{
							_masterInfo.BuildNumberRangeMax = buildNumber;
						}
						_pendingUpdate.PutBlobCollection(MasterBlobId, BlobChangeFrequency.Frequent, null, false, new BxStore.Blob(0u, _pendingUpdate.AllocateBsn(), _masterInfo.Serialize(), new BxStore.BlobProperties(BlobTag.General, 0u, uint.MaxValue, nonAggregatable: false, isMutable: true)));
						Log.WriteTag(35768080u, ComponentId.DataElementGraph, Log.Level.Verbose, "Updating master info");
					}
					if (_collabVectorClock.IsDirty)
					{
						_pendingUpdate.PutBlobCollection(CollabVectorClockBlobId, BlobChangeFrequency.Frequent, null, false, new BxStore.Blob(0u, _pendingUpdate.AllocateBsn(), _collabVectorClock.Serialize(), new BxStore.BlobProperties(BlobTag.General, 0u, uint.MaxValue, nonAggregatable: false, isMutable: true)));
						Log.WriteTag(35768081u, ComponentId.DataElementGraph, Log.Level.Verbose, "Updating CollabVectorClock");
					}
					if (_updatedTransactionExtendedGuidAllocator != null)
					{
						_idCompressionInfo.CommitOpportunisticExtendedGuidRange(new ExtendedGuidRange(_updatedTransactionExtendedGuidAllocator.PreAllocatedGuid, _updatedTransactionExtendedGuidAllocator.PreAllocatedIntegerRangeUsed));
						_updatedTransactionExtendedGuidAllocator.ForceNewGuid();
						_updatedTransactionExtendedGuidAllocator = null;
					}
					if (_idCompressionInfo.IsDirty)
					{
						_pendingUpdate.IdCompressionInfo = new IdCompressionInfo(_idCompressionInfo);
						Log.WriteTag(35768082u, ComponentId.DataElementGraph, Log.Level.Verbose, "Updating id compression info");
					}
					if (base.IsExtendedCoherencyUpdate)
					{
						if (!_extendedCoherencyInfo.CreationBsn.HasValue)
						{
							_extendedCoherencyInfo.CreationBsn = _bxStore.Reader.CurrentStoreBsn;
						}
						_pendingUpdate.PutBlobCollection(ExtendedCoherencyBlobId, BlobChangeFrequency.Frequent, null, false, new BxStore.Blob(0u, _pendingUpdate.AllocateBsn(), _extendedCoherencyInfo.Serialize(), new BxStore.BlobProperties(BlobTag.General, 0u, uint.MaxValue, nonAggregatable: false, isMutable: true)));
						Log.WriteTag(35768083u, ComponentId.DataElementGraph, Log.Level.Verbose, "Updating/adding extended coherency");
					}
					builder2.CountOfDataElementsAdded = (ulong)_pendingDataElementBlobCollections.Count;
					if (flag)
					{
						builder2.DataElementsAdded = new List<DataElementId>(_pendingDataElementBlobCollections.Select((KeyValuePair<DataElementId, ImmutableList<BxStore.Blob>> x) => x.Key));
					}
					_pendingUpdate.BlackBoxWriter.AddRecord(builder2);
					ContentProperties.UpdateProperties(contentPropertyUpdates, DateTimeNow.GetUtc(), _pendingUpdate.GetIndex(ContentPropertiesIndexId), base.IsExtendedCoherencyUpdate);
					Log.WriteTag(35768084u, ComponentId.DataElementGraph, Log.Level.Verbose, "Committing BxStore update");
					_pendingUpdate.Commit(out var bsnStart, out var bsnFinish, new BlobTag[4]
					{
						BlobTag.LeafOrOdbData,
						BlobTag.HashedData | BlobTag.LeafOrOdbData,
						BlobTag.HashedData,
						BlobTag.General
					});
					_pendingUpdate = null;
					_pendingDataElementBlobCollections = null;
					if (flag2)
					{
						_extendedCoherencyInfo = null;
						_retrievedExtendedCoherency = false;
					}
					_masterInfo.IsDirty = false;
					_idCompressionInfo.IsDirty = false;
					if (transactionContext != TransactionContext.MultiSession)
					{
						if (clientCurrentWaterline >= bsnStart)
						{
							Log.WriteTag(35768085u, ComponentId.DataElementGraph, Log.Level.Verbose, "Client waterline ({0}) above or equal to initial store waterline ({1}). Returning updated client waterline ({2})", clientCurrentWaterline, bsnStart, bsnFinish);
							bsnStart = 0uL;
							updatedWaterline = bsnFinish;
						}
						else
						{
							SerialNumberKnowledge.Builder builder3 = new SerialNumberKnowledge.Builder();
							builder3.AddSerialNumberRange(new SerialNumberRange(_masterInfo.DataElementKnowledgeGuid, new RangeSet(Range.CreateFromFirstLast(0, maxSerialNumberBsn))));
							builder3.AddSerialNumberRange(new SerialNumberRange(_masterInfo.IndexKnowledgeGuid, new RangeSet(Range.CreateFromFirstLast(0, maxSerialNumberBsn))));
							ContainedKnowledge containedKnowledgeInput = builder3.FinishBuild();
							SerialNumberKnowledge serialNumberKnowledge = clientCurrentKnowledge?.GetContainedKnowledge<SerialNumberKnowledge>();
							if (serialNumberKnowledge != null && serialNumberKnowledge.KnowsTheSameOrMore(containedKnowledgeInput))
							{
								Log.WriteTag(35768086u, ComponentId.DataElementGraph, Log.Level.Verbose, "Client waterline ({0}) below current store waterline ({1}) but we were able to give back optimized knowledge anyway based on the serial number knowledge.", clientCurrentWaterline, bsnStart);
								bsnStart = 0uL;
								updatedWaterline = bsnFinish;
							}
							else
							{
								Log.WriteTag(35768087u, ComponentId.DataElementGraph, Log.Level.Verbose, "Client waterline ({0}) below current store waterline ({1}). Unabled to update client waterline", clientCurrentWaterline, bsnStart);
								updatedWaterline = clientCurrentWaterline;
							}
						}
						if (!Config.O15SharePointHackMainStoreChangeNotPersisted)
						{
							serialNumberKnowledgeBuilder.AddSerialNumberRange(new SerialNumberRange(_masterInfo.DataElementKnowledgeGuid, RangeSet.CreateFromFirstLast(bsnStart, _masterInfo.MaxSerialNumberBsn)));
							serialNumberKnowledgeBuilder.AddSerialNumberRange(new SerialNumberRange(_masterInfo.IndexKnowledgeGuid, RangeSet.CreateFromFirstLast(bsnStart, _masterInfo.MaxSerialNumberBsn)));
						}
					}
					else
					{
						updatedWaterline = _bxStore.Reader.CurrentStoreBsn;
					}
				}
			}
		}
	}

	protected override void OnRefresh(bool prefetchTopology)
	{
		_retrievedMasterInfo = false;
		_retrievedExtendedCoherency = false;
		if (prefetchTopology)
		{
			PrefetchGraphExcludeLeaves();
		}
	}

	protected override IList<Tuple<CellId, RevisionId>> OnGetCoherentRevisions()
	{
		return TheExtendedCoherencyInfo.CoherentRevisions;
	}

	protected override void OnAddToCoherentRevisions(CellId cellId, RevisionId coherentRevisionId)
	{
		TheExtendedCoherencyInfo.CoherentRevisions.Add(new Tuple<CellId, RevisionId>(cellId, coherentRevisionId));
	}

	public override void GetDataElementIds(out IEnumerable<DataElementId> dataElementIds, out IEnumerable<IndexNodeId> keys)
	{
		QueryChangesResult queryChangesResult = QueryChanges(0uL, null, ulong.MaxValue, allowFragments: false, includeDataElements: true, includeIndexChanges: true, excludeLeafData: false, excludeOdbData: false, excludeHashedData: false);
		List<DataElementId> list = new List<DataElementId>();
		List<IndexNodeId> list2 = new List<IndexNodeId>();
		if (queryChangesResult.QueriedDataElements != null)
		{
			foreach (DataElement queriedDataElement in queryChangesResult.QueriedDataElements)
			{
				if (!(queriedDataElement is StorageIndex) && (TheExtendedCoherencyInfo.OrphanedDataElementIds == null || !TheExtendedCoherencyInfo.OrphanedDataElementIds.Contains(queriedDataElement.Id)))
				{
					list.Add(queriedDataElement.Id);
				}
			}
			list2.AddRange(queryChangesResult.QueriedIndexEntries.IndexEntries.Select((IndexEntry entry) => entry.IndexNodeId));
		}
		dataElementIds = list;
		keys = list2;
	}

	public void AllocateExtendedGuidRange(uint requestedIdCount, bool opportunisticallyReserve, out ExtendedGuidRange allocatedRange, out bool wroteToStore)
	{
		TheIdCompressionInfo.AllocateExtendedGuidRange(Math.Min(requestedIdCount, Config.MaxAllocationsPerAllocRequest), Config.MinAllocationsPerAllocRequest, Config.MaxGuidAllocations, _pendingUpdate != null, opportunisticallyReserve, out allocatedRange, out wroteToStore);
	}

	public void CommitOpportunisticExtendedGuidRange(ExtendedGuidRange extendedGuidRange)
	{
		TheIdCompressionInfo.CommitOpportunisticExtendedGuidRange(extendedGuidRange);
	}

	public void TryTransferExtendedGuidRange(ArrayGuid guidComponent, uint integerRangeStart)
	{
		TheIdCompressionInfo.TryTransferExtendedGuidRange(guidComponent, integerRangeStart);
	}

	public override void StartUpdateTransactionExtendedGuidAllocator()
	{
		if (_pendingUpdate == null)
		{
			throw new InvalidOperationException("StartUpdateTransaction not called");
		}
		if (_updatedTransactionExtendedGuidAllocator != null)
		{
			throw new InvalidOperationException("StartUpdateTransactionExtendedGuidAllocator already called");
		}
		try
		{
			AllocateExtendedGuidRange(uint.MaxValue, opportunisticallyReserve: true, out var allocatedRange, out var _);
			_updatedTransactionExtendedGuidAllocator = new ExtendedGuid.Allocator(allocatedRange);
		}
		catch (ErrorException ex)
		{
			if (ex.Error.ErrorValue != ErrorValue.UnableToAllocateId)
			{
				throw;
			}
		}
	}

	public override void FinishUpdateTransactionExtendedGuidAllocator()
	{
		_updatedTransactionExtendedGuidAllocator = null;
	}

	private void EnsureCoreInfo()
	{
		if (_retrievedMasterInfo && _retrievedExtendedCoherency && _retrievedCollabVectorClock)
		{
			return;
		}
		using (new LogScope(ComponentId.DataElementGraph, Log.Level.Verbose, "Requesting master and extended coherency blobs"))
		{
			BxStore.BlobCollectionQuery blobCollectionQuery = null;
			BxStore.BlobCollectionQuery blobCollectionQuery2 = null;
			if (!_retrievedExtendedCoherency)
			{
				BxStore.BlobCollectionQuery blobCollectionQuery3 = new BxStore.BlobCollectionQuery();
				blobCollectionQuery3.BlobCollectionId = ExtendedCoherencyBlobId;
				blobCollectionQuery = blobCollectionQuery3;
			}
			if (!_retrievedCollabVectorClock)
			{
				BxStore.BlobCollectionQuery blobCollectionQuery4 = new BxStore.BlobCollectionQuery();
				blobCollectionQuery4.BlobCollectionId = CollabVectorClockBlobId;
				blobCollectionQuery2 = blobCollectionQuery4;
			}
			ExecuteBxStoreQueries(new StoreQuery[2] { blobCollectionQuery, blobCollectionQuery2 });
			if (blobCollectionQuery2 != null)
			{
				if (blobCollectionQuery2.QueriedBlobCollection != null)
				{
					_collabVectorClock = CollabVectorClock.FromBlob(blobCollectionQuery2.QueriedBlobCollection.Data);
					_collabVectorClock.ExpiryTimeInHours = _config.CollabVectorClockExpiryTimeInHours;
					_collabVectorClock.RemoveItemsOlderThanExpiryTime();
				}
				else
				{
					_collabVectorClock = new CollabVectorClock();
				}
				_retrievedCollabVectorClock = true;
			}
			if (blobCollectionQuery != null)
			{
				if (blobCollectionQuery.QueriedBlobCollection != null)
				{
					using (new PushGlobalGuidTable(_idCompressionInfo.GuidTable))
					{
						_extendedCoherencyInfo = ExtendedCoherencyInfo.FromBlob(blobCollectionQuery.QueriedBlobCollection.Data);
					}
				}
				else
				{
					_extendedCoherencyInfo = new ExtendedCoherencyInfo();
				}
			}
			_retrievedExtendedCoherency = true;
		}
	}

	public static bool IsKnownMutableBlob(BinaryId blobCollectionId)
	{
		if (!(blobCollectionId == MasterBlobId) && !(blobCollectionId == ExtendedCoherencyBlobId))
		{
			return blobCollectionId == CollabVectorClockBlobId;
		}
		return true;
	}

	public static bool IsExtendedCoherencyVersion(HostBlobStore hostBlobStore, ulong bsn)
	{
		BxStore bxStore = BxStoreOnBlobStore.Create(hostBlobStore);
		IdCompressionInfoQuery idCompressionInfoQuery = new IdCompressionInfoQuery();
		BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
		blobCollectionQuery.BlobCollectionId = MasterBlobId;
		BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
		BxStore.BlobCollectionQuery blobCollectionQuery3 = new BxStore.BlobCollectionQuery();
		blobCollectionQuery3.BlobCollectionId = ExtendedCoherencyBlobId;
		BxStore.BlobCollectionQuery blobCollectionQuery4 = blobCollectionQuery3;
		bxStore.Reader.ExecuteQuery(idCompressionInfoQuery, blobCollectionQuery2, blobCollectionQuery4);
		if (blobCollectionQuery2.QueriedBlobCollection == null)
		{
			return false;
		}
		using ((idCompressionInfoQuery.IdCompressionInfo != null) ? new PushGlobalGuidTable(idCompressionInfoQuery.IdCompressionInfo.GuidTable) : null)
		{
			MasterInfo masterInfo = MasterInfo.FromBlob(blobCollectionQuery2.QueriedBlobCollection);
			ExtendedCoherencyInfo extendedCoherencyInfo = ((blobCollectionQuery4.QueriedBlobCollection != null) ? ExtendedCoherencyInfo.FromBlob(blobCollectionQuery4.QueriedBlobCollection.Data) : new ExtendedCoherencyInfo());
			return bsn <= masterInfo.MaxSerialNumberBsn && extendedCoherencyInfo.CreationBsn.HasValue && bsn >= extendedCoherencyInfo.CreationBsn.Value;
		}
	}

	private void OnBxStoreUpdated(object sender, StoreBase.UpdateEventArgs eventArgs)
	{
		if (eventArgs.UpdatingAgent != this)
		{
			Reset();
		}
	}
}
