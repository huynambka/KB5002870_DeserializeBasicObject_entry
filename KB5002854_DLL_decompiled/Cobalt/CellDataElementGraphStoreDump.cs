using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.ReportMetrics;
using Cobalt.SerializationElements.DataElementGraphOnStoreElements;

namespace Cobalt;

public class CellDataElementGraphStoreDump : Dump, IDiagnosticDumpable
{
	private class IdCompressionVerifier
	{
		private readonly IdCompressionInfo _idCompressionInfo;

		public IdCompressionVerifier(IdCompressionInfo idCompressionInfo)
		{
			_idCompressionInfo = idCompressionInfo;
		}

		public void AddUsage(BinaryId binaryId, ulong bsn)
		{
			if (binaryId.IsExtendedGuid)
			{
				ExtendedGuid asExtendedGuid = binaryId.AsExtendedGuid;
				_idCompressionInfo.GuidTable.ContainsGuid(asExtendedGuid.Guid);
				if (_idCompressionInfo.Primary.AllocationGuid == asExtendedGuid.Guid)
				{
					_ = asExtendedGuid.Integer;
					_ = _idCompressionInfo.Primary.NextFreeInteger;
				}
			}
		}
	}

	public class StoredIndexEntry
	{
		public IndexEntry StorageIndexEntry { get; private set; }

		public int RefCount { get; private set; }

		public int CellRefCount { get; private set; }

		public StoredIndexEntry(IndexEntry storageIndexEntry, int refCount, int cellRefCount)
		{
			StorageIndexEntry = storageIndexEntry;
			RefCount = refCount;
			CellRefCount = cellRefCount;
		}
	}

	private class StoreImpl : ReadOnlyDataElementGraphStoreFromDataElements
	{
		private readonly CellDataElementGraphStoreDump _dump;

		public StoreImpl(CellDataElementGraphStoreDump dump)
			: base(dump.DataElements, dump.StorageIndex)
		{
			_dump = dump;
		}

		public override Knowledge GetStoreKnowledge()
		{
			return _dump.Knowledge;
		}
	}

	private readonly DumpReport _report;

	private readonly DictionaryDupeTracking<IndexNodeId, StoredIndexEntry> _indexEntries;

	private readonly DictionaryDupeTracking<DataElementId, Tuple<DataElement, DataElementGraph.DataElementInfo>> _dataElements;

	private Dictionary<DataElementId, ISet<BxStoreDump.BxStoreDumpBlob>> _dataElementToBlobs;

	public DataElementGraphOnStore.MasterInfo MasterInfo { get; private set; }

	public CollabVectorClock CollabVectorClock { get; private set; }

	public DataElementGraphOnStore.ExtendedCoherencyInfo ExtendedCoherencyInfo { get; private set; }

	public ISet<DataElementId> ExtendedCoherenecyOrphanedDataElementIds { get; private set; }

	public DataElementCollection DataElements { get; private set; }

	public StorageIndex StorageIndex { get; private set; }

	public Knowledge Knowledge { get; private set; }

	public DataElementGraphStore Store { get; private set; }

	public FormattedString DiagnosticDumpName => "DataElementGraph Dump";

	public static bool IsDataElementGraphStore(BxStoreDump bxStoreDump)
	{
		if (bxStoreDump == null)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		if (bxStoreDump.TryGetBlobCollection(DataElementGraphOnStore.MasterBlobId, out var blobCollection) && blobCollection.TryGetBlob(0u, out var blob))
		{
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(blob.Data);
			flag = blob.Data.Length > 16 && cobaltBinaryReader.ReadGuid() == DataElementGraphOnStore.MasterInfo.MasterBlobSignatureGuid;
			flag2 = true;
		}
		if (flag)
		{
			return true;
		}
		if (!flag2 && !bxStoreDump.IsEmpty)
		{
			return true;
		}
		return false;
	}

	public CellDataElementGraphStoreDump(BxStoreDump dump, Progress progress = null)
	{
		checked
		{
			try
			{
				using (progress = Progress.Ensure(progress, "Analyzing data element store"))
				{
					using (new PushGlobalGuidTable(dump.GlobalGuidTable))
					{
						DumpReport dumpReport = new DumpReport("CellDataElementGraphStore");
						dumpReport.AddDiagnosticObject("Metrics", new CellStorageOnBxStoreMetrics());
						DataElementGraphOnStore.MasterInfo masterInfo;
						Knowledge knowledge;
						using (Progress progress2 = progress.CreateChildProgress("Extracting master info"))
						{
							ExtractMasterInfo(dump, dumpReport, progress2, out masterInfo, out knowledge);
						}
						StorageIndex storageIndex;
						DictionaryDupeTracking<IndexNodeId, StoredIndexEntry> indexEntries;
						using (Progress progress3 = progress.CreateChildProgress("Extracting storage index"))
						{
							ExtractStorageIndex(dump, dumpReport, progress3, masterInfo?.IndexKnowledgeGuid ?? ArrayGuid.Empty, out storageIndex, out indexEntries);
						}
						IdCompressionVerifier verifier = new IdCompressionVerifier(dump.IdCompressionInfo);
						DataElementCollection dataElementCollection;
						DictionaryDupeTracking<DataElementId, Tuple<DataElement, DataElementGraph.DataElementInfo>> dataElements;
						Dictionary<DataElementId, ISet<BxStoreDump.BxStoreDumpBlob>> dataElementToBlobs;
						using (Progress progress4 = progress.CreateChildProgress("Extracting data elements"))
						{
							ExtractDataElements(dump, dumpReport, progress4, verifier, masterInfo?.DataElementKnowledgeGuid ?? ArrayGuid.Empty, masterInfo?.CachedCellSchemaId ?? ArrayGuid.Empty, out dataElementCollection, out dataElements, out dataElementToBlobs);
						}
						if (masterInfo != null && dataElements.Any())
						{
							ulong num = dataElements.Values.Max((Tuple<DataElement, DataElementGraph.DataElementInfo> d) => d.Item1.SerialNumber.Sequential);
							if (masterInfo.MaxSerialNumberBsn != 0 && num > masterInfo.MaxSerialNumberBsn + 1)
							{
								dumpReport.AddIssue("MasterInfo.MaxSerialNumberBsn {0} is invalid. BSNs exist above this waterline (max is {1})", masterInfo.MaxSerialNumberBsn, num);
							}
						}
						DataElementGraphOnStore.ExtendedCoherencyInfo extendedCoherencyInfo = null;
						HashSet<DataElementId> hashSet = new HashSet<DataElementId>();
						if (dump.TryGetBlobCollection(DataElementGraphOnStore.ExtendedCoherencyBlobId, out var blobCollection))
						{
							if (blobCollection.Blobs.Count != 1)
							{
								dumpReport.AddIssue("Extended coherency blob collection contains more than one blob");
							}
							if (blobCollection.TryGetBlob(0u, out var blob))
							{
								try
								{
									extendedCoherencyInfo = (DataElementGraphOnStore.ExtendedCoherencyInfo)(blob.DiagnosticObject = DataElementGraphOnStore.ExtendedCoherencyInfo.FromBlob(blob.Data));
									int num2 = 0;
									foreach (DataElementId orphanedDataElementId in extendedCoherencyInfo.OrphanedDataElementIds)
									{
										hashSet.Add(orphanedDataElementId);
										if (dataElementCollection.TryGetDataElement(orphanedDataElementId, out var dataElement))
										{
											dumpReport.GetObject<CellStorageOnBxStoreMetrics>().ExtendedCoherencyOrphanedDataElements++;
											dumpReport.GetObject<CellStorageOnBxStoreMetrics>().ExtendedCoherencyOrphanedDataElementSizes.Add((long)dataElement.SerializedSize);
										}
										else
										{
											num2++;
										}
									}
									if (num2 > 0)
									{
										dumpReport.AddIssue("Extended coherency references {0} data elements that cannot be found", num2);
									}
								}
								catch (ErrorException exception)
								{
									dumpReport.AddIssue("ExtendedCoherencyInfo deserialization failed", exception);
								}
							}
							else
							{
								dumpReport.AddIssue("Could not find extended coherency blob 0 in extended coherency blob collection. Collection contains {0} blobs", blobCollection.Blobs.Count);
							}
						}
						int num3 = 0;
						foreach (DataElement item in dataElementCollection)
						{
							if (item is ObjectGroup objectGroup)
							{
								num3 += objectGroup.ObjectStates.Count;
							}
						}
						DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
						diagnosticDumpTable.AddRow("# object states", num3);
						dumpReport.AddDiagnosticObject("Metrics", diagnosticDumpTable);
						CollabVectorClock collabVectorClock;
						using (Progress progress5 = progress.CreateChildProgress("Extracting Collab Vector Clock"))
						{
							ExtractCollabVectorClock(dump, dumpReport, progress5, out collabVectorClock);
						}
						dumpReport.SortIssues();
						dumpReport.MarkChecked();
						_report = dumpReport;
						MasterInfo = masterInfo;
						Knowledge = knowledge;
						StorageIndex = storageIndex;
						_indexEntries = indexEntries;
						DataElements = dataElementCollection;
						_dataElements = dataElements;
						_dataElementToBlobs = dataElementToBlobs;
						ExtendedCoherencyInfo = extendedCoherencyInfo;
						ExtendedCoherenecyOrphanedDataElementIds = hashSet;
						CollabVectorClock = collabVectorClock;
						Store = new StoreImpl(this);
						using Progress progress6 = progress.CreateChildProgress();
						WalkTopology(dumpReport, progress6);
					}
				}
			}
			catch (Exception exception2)
			{
				_report = new DumpReport("CellDataElementGraphStore");
				_report.MarkChecked();
				_report.AddIssue("Dump creation failed", exception2);
			}
		}
	}

	public override DumpReport GetReport(Progress progress)
	{
		return _report;
	}

	private void WalkTopology(DumpReport report, Progress progress = null)
	{
		using (progress = Progress.Ensure(progress, "Checking data element graph integrity"))
		{
			HashSet<DataElementId> rootedDataElements = new HashSet<DataElementId>();
			HashSet<IndexNodeId> hashSet = new HashSet<IndexNodeId>();
			try
			{
				progress.Tickle();
				DataElementGraphNew dataElementGraphNew = new DataElementGraphNew(new ReadOnlyDataElementGraphStoreFromDataElements(DataElements, StorageIndex));
				foreach (DataElementGraphNode item in dataElementGraphNew.GetDepthFirstTraverser())
				{
					DataElementNode dataElementNode = item as DataElementNode;
					if (item is MissingDataElementNode missingDataElementNode)
					{
						report.AddIssue("DataElementGraph has unresolved data element reference {0}, parent(s) are of type {1}", missingDataElementNode.Id, string.Join(",", missingDataElementNode.Parents.Select((DataElementGraphNode parent) => parent.GetType().Name)));
					}
					else if (dataElementNode != null)
					{
						rootedDataElements.Add(dataElementNode.Id.AsDataElementId);
						DataElementGraph.DataElementInfo dataElementInfo = GetDataElementInfo(dataElementNode.Id.AsDataElementId, nullIfNotFound: true);
						if (dataElementInfo != null && dataElementInfo.RefCount != item.RefCount)
						{
							report.AddIssue("DataElementGraph has invalid cached ref counts. Node={0} has DEC ref of {1}, but should actually be {2}", item.Id, dataElementInfo.RefCount, item.RefCount);
						}
					}
					if (item is IndexNode indexNode)
					{
						hashSet.Add(indexNode.Id.AsIndexNodeId);
						StoredIndexEntry indexEntry = GetIndexEntry(indexNode.Id.AsIndexNodeId);
						if (indexEntry == null)
						{
							report.AddIssue("IndexEntry {0} has no corresponding stored index entry.", indexNode.Id);
						}
						else if (indexEntry.RefCount != item.RefCount)
						{
							report.AddIssue("DataElementGraph has invalid cached ref counts. Node={0} has index ref of {1}, but should actually be {2}", item.Id, indexEntry.RefCount, item.RefCount);
						}
					}
				}
				HashSet<DataElementId> hashSet2 = new HashSet<DataElementId>();
				foreach (DataElement item2 in DataElements.Where((DataElement x) => !rootedDataElements.Contains(x.Id)))
				{
					if (!ExtendedCoherenecyOrphanedDataElementIds.Contains(item2.Id))
					{
						hashSet2.Add(item2.Id);
						_dataElementToBlobs.TryGetValue(item2.Id, out var value);
						report.AddIssue("Orphaned DE detected {0}. Contained in HostBlobIds={1}", item2.ToDiagnosticString(), (value != null) ? string.Join(",", value.Select((BxStoreDump.BxStoreDumpBlob x) => x.AggregatorContainerBlob.HostBlob.HostBlobId)) : "<unable to find contained blobs>");
						hashSet2.Add(item2.Id);
					}
				}
				Dictionary<HostBlobStoreDump.HostBlobStoreBlob, ISet<BlobStore.BlobId>> dictionary = new Dictionary<HostBlobStoreDump.HostBlobStoreBlob, ISet<BlobStore.BlobId>>();
				foreach (DataElementId item3 in hashSet2)
				{
					if (!_dataElementToBlobs.TryGetValue(item3, out var value2))
					{
						continue;
					}
					foreach (BxStoreDump.BxStoreDumpBlob item4 in value2)
					{
						((IDictionary<HostBlobStoreDump.HostBlobStoreBlob, ISet<BlobStore.BlobId>>)dictionary).GetAddIfNot(item4.AggregatorContainerBlob.HostBlob, (Func<ISet<BlobStore.BlobId>>)(() => new HashSet<BlobStore.BlobId>())).Add(item4.AggregatorContainerBlob.BlobId);
					}
				}
				foreach (KeyValuePair<HostBlobStoreDump.HostBlobStoreBlob, ISet<BlobStore.BlobId>> item5 in dictionary)
				{
					HostBlobStoreDump.HostBlobStoreBlob key = item5.Key;
					ISet<BlobStore.BlobId> value3 = item5.Value;
					HashSet<BlobStore.BlobId> hashSet3 = new HashSet<BlobStore.BlobId>(((BlobAggregatorDump.HostBlobDiagnosticObject)key.DiagnosticObject).Blobs.Select((BlobAggregatorDump.DumpAggregatorBlob x) => x.BlobId));
					bool flag = hashSet3.SetEquals(value3);
					report.AddIssue("HostBlobId {0} contains {1} out of {2} that correspond to orphaned DEs.{3}", key.HostBlobId, value3.Count, hashSet3.Count, flag ? "Confirmed that IDs are all the same" : "");
				}
			}
			catch (Exception ex)
			{
				report.AddIssue("Exception ({0}) during depth first traversal of DataElementGraph", ex.ToString());
			}
		}
	}

	public DataElementGraph.DataElementInfo GetDataElementInfo(DataElementId dataElementId, bool nullIfNotFound)
	{
		if (!_dataElements.TryGetValue(dataElementId, out var value))
		{
			if (nullIfNotFound)
			{
				return null;
			}
			throw new ErrorExceptionTag(35497029u, ErrorValue.ReferencedDataElementNotFound);
		}
		return value.Item2;
	}

	public StoredIndexEntry GetIndexEntry(IndexNodeId id)
	{
		if (!_indexEntries.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	private static void ExtractMasterInfo(BxStoreDump dump, DumpReport report, Progress progress, out DataElementGraphOnStore.MasterInfo masterInfo, out Knowledge knowledge)
	{
		masterInfo = null;
		checked
		{
			if (dump.TryGetBlobCollection(DataElementGraphOnStore.MasterBlobId, out var blobCollection))
			{
				if (blobCollection.Blobs.Count != 1)
				{
					report.AddIssue("Master blob collection contains more than one blob");
				}
				if (blobCollection.TryGetBlob(0u, out var blob))
				{
					MasterBlobElement masterBlobElement = MasterBlobElement.Read(DataElementGraphOnStore.MasterInfo.MasterBlobSignatureGuid, blob.Data);
					masterInfo = new DataElementGraphOnStore.MasterInfo
					{
						StoreMajorVersion = (int)masterBlobElement.MajorVersion,
						StoreMinorVersion = (int)masterBlobElement.MinorVersion,
						DataElementKnowledgeGuid = masterBlobElement.DataElementKnowledgeGuid,
						IndexKnowledgeGuid = masterBlobElement.IndexKnowledgeGuid,
						CachedCellSchemaId = masterBlobElement.CachedCellSchemaId,
						MaxSerialNumberBsn = masterBlobElement.MaxSerialNumberBsn,
						Lineage = (masterBlobElement.Lineage ?? new DataElementGraph.Lineage()),
						LastModifiedSession = masterBlobElement.LastModifiedSession
					};
					if (masterBlobElement.Forensics != null)
					{
						masterInfo.CreationTime = masterBlobElement.Forensics.CreationTime;
						masterInfo.CreationBuildNumber = masterBlobElement.Forensics.CreationBuildNumber;
						masterInfo.LastModifiedTime = masterBlobElement.Forensics.LastModifiedTime;
						masterInfo.LastModifiedBuildNumber = masterBlobElement.Forensics.LastModifiedBuildNumber;
						masterInfo.LastModifiedUserAgent = masterBlobElement.Forensics.LastModifiedUserAgent;
						masterInfo.BuildNumberRangeMin = masterBlobElement.Forensics.BuildNumberRangeMin;
						masterInfo.BuildNumberRangeMax = masterBlobElement.Forensics.BuildNumberRangeMax;
						masterInfo.ChangeCount = (uint)masterBlobElement.Forensics.ChangeCount;
					}
					blob.DiagnosticObject = masterInfo;
				}
				else
				{
					report.AddIssue("Could not find master blob 0 in master blob collection. Collection contains {0} blobs", blobCollection.Blobs.Count);
				}
			}
			if (masterInfo != null)
			{
				WaterlineKnowledge.Builder builder = new WaterlineKnowledge.Builder();
				builder.SetWaterline(new ExtendedGuid(ArrayGuid.Empty, 1u), dump.StoreBsn);
				builder.SetWaterline(new ExtendedGuid(ArrayGuid.Empty, 2u), dump.StoreBsn);
				ContainedKnowledge containedKnowledge = builder.FinishBuild();
				SerialNumberKnowledge.Builder builder2 = new SerialNumberKnowledge.Builder();
				builder2.AddSerialNumberRange(new SerialNumberRange(masterInfo.DataElementKnowledgeGuid, RangeSet.CreateFromFirstLast(0uL, masterInfo.MaxSerialNumberBsn)));
				builder2.AddSerialNumberRange(new SerialNumberRange(masterInfo.IndexKnowledgeGuid, RangeSet.CreateFromFirstLast(0uL, masterInfo.MaxSerialNumberBsn)));
				ContainedKnowledge containedKnowledge2 = builder2.FinishBuild();
				knowledge = new Knowledge(containedKnowledge, containedKnowledge2);
			}
			else
			{
				knowledge = Knowledge.Empty;
			}
		}
	}

	private static void ExtractStorageIndex(BxStoreDump dump, DumpReport report, Progress progress, ArrayGuid indexKnowledgeGuid, out StorageIndex storageIndex, out DictionaryDupeTracking<IndexNodeId, StoredIndexEntry> indexEntries)
	{
		using (progress = Progress.Ensure(progress, "Extracting Storage Index"))
		{
			indexEntries = new DictionaryDupeTracking<IndexNodeId, StoredIndexEntry>();
			DictionaryDupeTracking<IndexNodeId, StoredIndexEntry> indexEntriesLocal = indexEntries;
			if (!dump.TryGetIndex(DataElementGraphOnStore.StorageIndexId, out var index))
			{
				report.AddIssue(DumpReport.IssueSeverity.Warning, "Store contains no index for the storage index.");
				storageIndex = new StorageIndex.Builder().FinishBuild();
				return;
			}
			StorageIndex.Builder builder = new StorageIndex.Builder();
			foreach (BxStoreDump.Index.BxStoreIndexEntry entry in index.Entries)
			{
				progress.Tickle();
				Action action = delegate
				{
					DataElementGraphOnStore.IndexSerialization.DeserializeValue(entry, indexKnowledgeGuid, out var indexEntry, out var refCount, out var cellRefCount);
					builder.AddEntry(indexEntry);
					indexEntriesLocal.Add(indexEntry.IndexNodeId, new StoredIndexEntry(indexEntry, refCount, cellRefCount));
					switch (indexEntry.IndexNodeType)
					{
					case IndexNodeType.Root:
						entry.KeyDiagnosticObject = "Root";
						break;
					case IndexNodeType.CellId:
						entry.KeyDiagnosticObject = $"cid:{indexEntry.IndexNodeId.AsCellId()}";
						break;
					case IndexNodeType.RevisionId:
						entry.KeyDiagnosticObject = $"rid:{indexEntry.IndexNodeId.AsRevisionId()}";
						break;
					default:
						entry.KeyDiagnosticObject = "Unknown";
						break;
					}
					entry.ValueDiagnosticObject = indexEntry;
				};
				report.AddIssueOnException(action, "Failed to deserialize storage index entry with key {0}. Ignoring.", entry);
			}
			storageIndex = builder.FinishBuild();
		}
	}

	private static void ExtractDataElements(BxStoreDump dump, DumpReport report, Progress progress, IdCompressionVerifier verifier, ArrayGuid dataElementKnowledgeGuid, ArrayGuid storageSchema, out DataElementCollection dataElementCollection, out DictionaryDupeTracking<DataElementId, Tuple<DataElement, DataElementGraph.DataElementInfo>> dataElements, out Dictionary<DataElementId, ISet<BxStoreDump.BxStoreDumpBlob>> dataElementToBlobs)
	{
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		using (progress = Progress.Ensure(progress, "Extracting Data Elements"))
		{
			dataElementCollection = new DataElementCollection();
			dataElements = new DictionaryDupeTracking<DataElementId, Tuple<DataElement, DataElementGraph.DataElementInfo>>();
			dataElementToBlobs = new Dictionary<DataElementId, ISet<BxStoreDump.BxStoreDumpBlob>>();
			DictionaryDupeTracking<DataElementId, DataElement> allDataElements = new DictionaryDupeTracking<DataElementId, DataElement>();
			DataElementId dataElementId = default(DataElementId);
			foreach (BxStoreDump.BlobCollection blobCollection in dump.BlobCollections)
			{
				progress.Tickle();
				verifier.AddUsage(blobCollection.BlobCollectionId, 0uL);
				if (DataElementGraphOnStore.IsKnownMutableBlob(blobCollection.BlobCollectionId))
				{
					continue;
				}
				ref DataElementId reference = ref dataElementId;
				reference = new DataElementId(blobCollection.BlobCollectionId);
				DataElementGraph.DataElementInfo dataElementInfo = null;
				if (blobCollection.BlobCollectionInfo != null)
				{
					report.AddIssueOnException(delegate
					{
						dataElementInfo = DataElementGraphOnStore.DataElementCacheSerialization.ReadDecValue(blobCollection.BlobCollectionInfo.BlobCollectionInfo, dataElementKnowledgeGuid);
						blobCollection.BlobCollectionInfo.DiagnosticObject = dataElementInfo;
					}, "Data element cache deserialization failed for DEID={0}", dataElementId);
				}
				else
				{
					report.AddIssue("Data element info not found in blob collection info for data element for DEID={0}.", dataElementId);
				}
				List<DataElement> list = new List<DataElement>();
				List<DataElementFragment> fragments = new List<DataElementFragment>();
				long num = 0L;
				foreach (BxStoreDump.BxStoreDumpBlob serializedDataElementBlob in blobCollection.Blobs)
				{
					num = checked(num + serializedDataElementBlob.Data.Length);
					DataElement deserializedDataElement = null;
					report.AddIssueOnException(delegate
					{
						deserializedDataElement = DataElement.DataElementFromBlob(serializedDataElementBlob.Data, nullIfNotDataElement: true);
					}, "Data element deserialization for DEID={0} failed. BlobId={1}.", dataElementId, serializedDataElementBlob.BlobId);
					if (deserializedDataElement != null)
					{
						if (deserializedDataElement is DataElementFragment dataElementFragment)
						{
							fragments.Add(dataElementFragment);
							allDataElements.Add(dataElementFragment.Id, dataElementFragment);
							verifier.AddUsage(dataElementFragment.Id.Value, serializedDataElementBlob.Bsn);
							verifier.AddUsage(dataElementFragment.FragmentOf.Value, serializedDataElementBlob.Bsn);
						}
						else
						{
							list.Add(deserializedDataElement);
							allDataElements.Add(deserializedDataElement.Id, deserializedDataElement);
							verifier.AddUsage(deserializedDataElement.Id.Value, serializedDataElementBlob.Bsn);
						}
						serializedDataElementBlob.DiagnosticObject = deserializedDataElement;
						((IDictionary<DataElementId, ISet<BxStoreDump.BxStoreDumpBlob>>)dataElementToBlobs).GetAddIfNot(deserializedDataElement.IdOrFragmentOfId, (Func<ISet<BxStoreDump.BxStoreDumpBlob>>)(() => new HashSet<BxStoreDump.BxStoreDumpBlob>())).Add(serializedDataElementBlob);
					}
					else
					{
						report.AddIssue("Blob in blob collection for DEID={0} should be a serialized data element, but isn't. BlobId={1}.", dataElementId, serializedDataElementBlob.BlobId);
					}
				}
				report.GetObject<CellStorageOnBxStoreMetrics>().DataElementSizes.Add(num);
				if (!list.Any() && !fragments.Any())
				{
					report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "No data element or fragments found for DEID={0}. We found a blob collection, so all blobs were probably invalid. See earlier in this report.", dataElementId);
				}
				if (list.Any() && fragments.Any())
				{
					report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "Blob collection for DEID={0} should contain either a non-fragment or multiple fragments", dataElementId);
				}
				if (list.Count > 1)
				{
					report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "Blob collection for DEID={0} contains multiple complete data elements", dataElementId);
				}
				if (fragments.Select((DataElementFragment x) => x.FragmentOf).Any((DataElementId fragmentId) => fragmentId != dataElementId))
				{
					report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "BlobCollection contains a fragments that are not for the correct data element");
				}
				DataElement assembledFromFragmentsDataElement = null;
				if (fragments.Any())
				{
					report.AddIssueOnException(delegate
					{
						FragmentAssemblingDataElementCollection fragmentAssemblingDataElementCollection = new FragmentAssemblingDataElementCollection();
						fragmentAssemblingDataElementCollection.AddDataElements(fragments);
						fragmentAssemblingDataElementCollection.AssembleFragments();
						if (!fragmentAssemblingDataElementCollection.TryGetDataElement(dataElementId, out assembledFromFragmentsDataElement))
						{
							report.AddIssue("Failed to assemble fragments for DEID={0} - fragments are missing", dataElementId);
						}
						else if (assembledFromFragmentsDataElement is DataElementFragment)
						{
							report.AddIssue("Fragment assembly reported success, but resulting data element is still a fragment. DEID={0}", dataElementId);
							assembledFromFragmentsDataElement = null;
						}
						else
						{
							allDataElements.Add(assembledFromFragmentsDataElement.Id, assembledFromFragmentsDataElement);
						}
					}, "Failed to assemble fragments for DEID={0}", dataElementId);
				}
				foreach (ObjectGroupFragment item in fragments.OfType<ObjectGroupFragment>())
				{
					bool flag = false;
					Enumerator<ObjectStateInObjectGroup> enumerator4 = item.GetSortedObjectStates().GetEnumerator();
					try
					{
						while (enumerator4.MoveNext())
						{
							ObjectStateInObjectGroup current2 = enumerator4.Current;
							if (current2 is ObjectStateInlinedData)
							{
								if (flag)
								{
									List<BinaryDataElementFragment> list2 = DataElementSerialization.ConvertDataElementFragmentToBinary(item);
									if (list2.Count > 1)
									{
										report.AddIssue(DumpReport.IssueSeverity.Warning, "ObjectGroupFragment {0} contains inappropriately ordered object states. Binary conversion yields {1} fragments", item.Id, list2.Count);
									}
									break;
								}
							}
							else if (!(current2 is ObjectStateOdbData))
							{
								flag = true;
							}
						}
					}
					finally
					{
						((IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
					}
				}
				DataElement dataElement = list.FirstOrDefault() ?? assembledFromFragmentsDataElement;
				if (dataElement == null)
				{
					continue;
				}
				dataElements.Add(dataElement.Id, new Tuple<DataElement, DataElementGraph.DataElementInfo>(dataElement, dataElementInfo));
				dataElementCollection.Add(dataElement);
				if (dataElementInfo != null && storageSchema == CellStorageUsageConstants.GenericFdaSchemaId)
				{
					if (dataElementInfo.Crc32Checksum == 0)
					{
						report.AddIssue(DumpReport.IssueSeverity.Info, "DataElementInfo does not contain CRC for checksum verification");
					}
					else if (dataElementInfo.Crc32Checksum != dataElement.ComputeCrc32Checksum())
					{
						report.AddIssue("DataElement CRC checksum verification fail (cached CRC does not match calculated");
					}
				}
			}
			foreach (KeyValuePair<DataElementId, List<DataElement>> duplicate in allDataElements.Duplicates)
			{
				DataElementId key = duplicate.Key;
				List<DataElement> value = duplicate.Value;
				report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "Duplicate data element with ID {0} exist. {1}", key, string.Join(", ", from x in allDataElements[key].AsEnumerable().Concat(value)
					select x.Type.ToString()));
			}
			if (dataElements.DuplicateValues.Any())
			{
				report.AddIssue("Found duplicate data elements, but this shouldn't be possible given that we've stripped duplicate blob collections prior to this point");
			}
		}
	}

	private static void ExtractCollabVectorClock(BxStoreDump dump, DumpReport report, Progress progress, out CollabVectorClock collabVectorClock)
	{
		collabVectorClock = null;
		if (dump.TryGetBlobCollection(DataElementGraphOnStore.CollabVectorClockBlobId, out var blobCollection))
		{
			if (blobCollection.Blobs.Count != 1)
			{
				report.AddIssue("Collab Vector Clock blob collection contains more than one blob");
			}
			if (blobCollection.TryGetBlob(0u, out var blob))
			{
				collabVectorClock = CollabVectorClock.FromBlob(blob.Data);
				blob.DiagnosticObject = collabVectorClock;
			}
			else
			{
				report.AddIssue("Could not find CollabVectorClock blob 0 in CollabVectorClock blob collection. Collection contains {0} blobs", blobCollection.Blobs.Count);
			}
		}
	}

	public object ToDiagnosticDump()
	{
		throw new NotImplementedException();
	}
}
