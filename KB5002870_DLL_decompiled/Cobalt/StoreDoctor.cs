using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.Serialization;
using Cobalt.SerializationElements.HostBlob;
using Cobalt.SerializationElements.IdCompressionInfo;

namespace Cobalt;

public class StoreDoctor
{
	public enum RecoverResult
	{
		AlreadyHealthy,
		UnableToRepair,
		Recovered
	}

	public class RawHostBlob
	{
		public Atom Data { get; private set; }

		public ulong? Bsn { get; private set; }

		public RawHostBlob(Atom data, ulong? bsn)
		{
			Data = data;
			Bsn = bsn;
		}
	}

	public class RecoveredState
	{
		public DataElementsDump Dump { get; private set; }

		public BsnVersionToken VersionToken { get; private set; }

		public RecoveredHow RecoveredHow { get; private set; }

		public RecoveredState(DataElementsDump dump, BsnVersionToken versionToken, RecoveredHow recoveredHow)
		{
			Dump = dump;
			VersionToken = versionToken;
			RecoveredHow = recoveredHow;
		}

		public override string ToString()
		{
			return string.Format("{1}, Version: {0}", RecoveredHow, VersionToken);
		}
	}

	public enum RecoveredHow
	{
		FromHealthyState,
		Repaired
	}

	public class GuidTableManager
	{
		private readonly SortedList<ulong, GuidTable> _guidTables = new SortedList<ulong, GuidTable>();

		private readonly GuidTable _singleEffectiveGuidTable;

		public GuidTableManager(IList<KeyValuePair<ulong?, GuidTable>> guidTables)
		{
			if (guidTables.Any())
			{
				GuidTable guidTable = GuidTable.Merge(guidTables.Select((KeyValuePair<ulong?, GuidTable> kv) => kv.Value));
				if (guidTable == null)
				{
					_guidTables = new SortedList<ulong, GuidTable>();
					{
						foreach (KeyValuePair<ulong?, GuidTable> guidTable2 in guidTables)
						{
							if (!guidTable2.Key.HasValue)
							{
								throw new StoreDoctorException("Forked GuidTables detected, but no BSNs are present on raw blobs to provide disambiguation");
							}
							_guidTables.Add(guidTable2.Key.Value, GuidTable.CreateDynamicForRecovery(guidTable2.Value));
						}
						return;
					}
				}
				_singleEffectiveGuidTable = GuidTable.CreateDynamicForRecovery(guidTable);
			}
			else
			{
				_singleEffectiveGuidTable = GuidTable.CreateDynamicForRecovery();
			}
		}

		public GuidTable GetGuidTable(ulong bsnContext)
		{
			if (_singleEffectiveGuidTable != null)
			{
				return _singleEffectiveGuidTable;
			}
			return _guidTables.SkipWhile((KeyValuePair<ulong, GuidTable> x) => x.Key < bsnContext).FirstOrDefault().Value;
		}

		public GuidTable GetGuidTable()
		{
			if (_singleEffectiveGuidTable == null)
			{
				throw new StoreDoctorException("Forked GuidTables detected, but no BSNs was provided for disambiguation");
			}
			return _singleEffectiveGuidTable;
		}
	}

	public class ImmutableState
	{
		public class CandidateState
		{
			private readonly bool _dataElementsAvailable;

			private readonly List<DataElement> _dataElements = new List<DataElement>();

			private readonly List<RevisionMapping> _revisionMappings = new List<RevisionMapping>();

			public IEnumerable<DataElement> DataElements
			{
				get
				{
					if (!_dataElementsAvailable)
					{
						throw new NotSupportedException();
					}
					return _dataElements;
				}
			}

			public IEnumerable<RevisionMapping> RevisionMappings => _revisionMappings;

			public CandidateState(bool dataElementsAvailable)
			{
				_dataElementsAvailable = dataElementsAvailable;
			}

			public void Add(DataElement dataElement)
			{
				if (!_dataElementsAvailable)
				{
					throw new NotSupportedException();
				}
				_dataElements.Add(dataElement);
			}

			public void Add(RevisionMapping revisionMapping)
			{
				_revisionMappings.Add(revisionMapping);
			}
		}

		private readonly Dictionary<DataElementId, RecoveredDataElement> _recoveredDataElements = new Dictionary<DataElementId, RecoveredDataElement>();

		private readonly Dictionary<IndexNodeId, RecoveredRevisionMapping> _recoveredRevisionMappings = new Dictionary<IndexNodeId, RecoveredRevisionMapping>();

		public IEnumerable<DataElementId> DataElementIds => _recoveredDataElements.Select((KeyValuePair<DataElementId, RecoveredDataElement> x) => x.Key);

		public void AddDataElement(DataElement dataElement, ulong bsn)
		{
			DataElementId id = ((dataElement is DataElementFragment) ? ((DataElementFragment)dataElement).FragmentOf : dataElement.Id);
			((IDictionary<DataElementId, RecoveredDataElement>)_recoveredDataElements).GetAddIfNot(id, (Func<RecoveredDataElement>)(() => new RecoveredDataElement(id))).AddDataElement(dataElement);
		}

		public void AddRevisionMapping(IndexEntry indexEntry, ulong bsn)
		{
			if (indexEntry.IndexNodeType != IndexNodeType.RevisionId)
			{
				throw new ArgumentException();
			}
			RevisionId revisionId = indexEntry.IndexNodeId.AsRevisionId();
			((IDictionary<IndexNodeId, RecoveredRevisionMapping>)_recoveredRevisionMappings).GetAddIfNot(indexEntry.IndexNodeId, (Func<RecoveredRevisionMapping>)(() => new RecoveredRevisionMapping(revisionId))).AddValue(new RevisionMapping(revisionId, indexEntry.Edge.TargetNodeId.AsDataElementId, bsn));
		}

		public IEnumerable<RecoveredDataElement> GetDataElementsOfType<T>() where T : DataElement
		{
			EnsureDataElementsProcessed();
			try
			{
				RecoveredDataElement[] array = _recoveredDataElements.Values.ToArray();
				foreach (RecoveredDataElement recoveredDataElement in array)
				{
					if (recoveredDataElement.PossibleVariations.OfType<T>().Any())
					{
						yield return recoveredDataElement;
					}
				}
			}
			finally
			{
			}
		}

		public IEnumerable<CandidateState> GetCandidates()
		{
			EnsureDataElementsProcessed();
			IEnumerable<IList<object>> dataElementsAsObjects = _recoveredDataElements.Values.Select((RecoveredDataElement x) => x.PossibleVariations.CastList<DataElement, object>());
			IEnumerable<IList<object>> revisionMappingsAsObjects = _recoveredRevisionMappings.Values.Select((RecoveredRevisionMapping x) => x.AllVersions.CastList<RevisionMapping, object>());
			IList<object>[] objects = dataElementsAsObjects.Concat(revisionMappingsAsObjects).ToArray();
			CombinationEnumerator<object> combos = CombinationEnumerator<object>.Create(objects);
			while (combos.MoveNext())
			{
				CandidateState candidateState = new CandidateState(dataElementsAvailable: true);
				foreach (object item in combos.Current)
				{
					if (item is DataElement)
					{
						DataElement dataElement = item as DataElement;
						candidateState.Add(dataElement);
						continue;
					}
					if (item is RevisionMapping)
					{
						RevisionMapping revisionMapping = item as RevisionMapping;
						candidateState.Add(revisionMapping);
						continue;
					}
					throw new CatastrophicBugException();
				}
				yield return candidateState;
			}
		}

		public IEnumerable<CandidateState> GetCandidatesRevisionMappingsOnly()
		{
			CombinationEnumerator<RevisionMapping> combos = CombinationEnumerator<RevisionMapping>.Create(_recoveredRevisionMappings.Values.Select((RecoveredRevisionMapping x) => x.AllVersions));
			while (combos.MoveNext())
			{
				CandidateState candidateState = new CandidateState(dataElementsAvailable: false);
				foreach (RevisionMapping item in combos.Current)
				{
					candidateState.Add(item);
				}
				yield return candidateState;
			}
		}

		private void EnsureDataElementsProcessed()
		{
			foreach (RecoveredDataElement value in _recoveredDataElements.Values)
			{
				value.Process();
			}
		}
	}

	public class RecoveredDataElement
	{
		private class DataElementComparer : IEqualityComparer<DataElement>
		{
			public bool Equals(DataElement x, DataElement y)
			{
				return x.ComputeCrc64Checksum(0uL) == y.ComputeCrc64Checksum(0uL);
			}

			public int GetHashCode(DataElement obj)
			{
				return Hashing.Hash(obj.ComputeCrc64Checksum(0uL));
			}
		}

		private readonly List<DataElement> _dataElements = new List<DataElement>();

		private readonly List<DataElementFragment> _fragments = new List<DataElementFragment>();

		private List<DataElement> _processedDataElements;

		public DataElementId DataElementId { get; private set; }

		public IList<DataElement> PossibleVariations
		{
			get
			{
				if (_processedDataElements == null)
				{
					throw new InvalidOperationException("Process() must have been called");
				}
				return _processedDataElements;
			}
		}

		public RecoveredDataElement(DataElementId dataElementId)
		{
			DataElementId = dataElementId;
		}

		public void AddDataElement(DataElement dataElement)
		{
			if (dataElement is DataElementFragment dataElementFragment)
			{
				if (dataElementFragment.FragmentOf != DataElementId)
				{
					throw new ArgumentException();
				}
				_fragments.Add(dataElementFragment);
			}
			else
			{
				if (dataElement.Id != DataElementId)
				{
					throw new ArgumentException();
				}
				_dataElements.Add(dataElement);
			}
		}

		public void Process()
		{
			_processedDataElements = new List<DataElement>();
			try
			{
				FragmentAssemblingDataElementCollection fragmentAssemblingDataElementCollection = new FragmentAssemblingDataElementCollection();
				fragmentAssemblingDataElementCollection.AddDataElements(_fragments);
				fragmentAssemblingDataElementCollection.AssembleFragments();
				fragmentAssemblingDataElementCollection.TryGetDataElement(DataElementId, out var dataElement);
				if (dataElement != null)
				{
					_dataElements.Add(dataElement);
				}
				_fragments.Clear();
			}
			catch (Exception)
			{
			}
			_processedDataElements.AddRange(_dataElements.Distinct(new DataElementComparer()));
		}
	}

	public class RecoveredRevisionMapping
	{
		private readonly List<RevisionMapping> _values = new List<RevisionMapping>();

		public RevisionId RevisionId { get; private set; }

		public IList<RevisionMapping> AllVersions => _values;

		public RecoveredRevisionMapping(RevisionId revisionId)
		{
			RevisionId = revisionId;
		}

		public void AddValue(RevisionMapping revisionMapping)
		{
			if (revisionMapping.RevisionId != RevisionId)
			{
				throw new ArgumentException();
			}
			_values.Add(revisionMapping);
		}
	}

	public class RevisionMapping
	{
		public RevisionId RevisionId { get; private set; }

		public DataElementId DataElementId { get; private set; }

		public ulong Bsn { get; private set; }

		public RevisionMapping(RevisionId revisionId, DataElementId dataElementId, ulong bsn)
		{
			RevisionId = revisionId;
			DataElementId = dataElementId;
			Bsn = bsn;
		}

		public IndexEntry GetIndexEntry(ArrayGuid guidForSerialNumber)
		{
			return IndexEntry.ForRevision(RevisionId, DataElementId, new SerialNumber(guidForSerialNumber, Bsn));
		}
	}

	public class RecoveredStorageIndexes
	{
		public class RecoveredStorageIndexVersion
		{
			private readonly RecoveredStorageIndexes _parent;

			public BsnVersionToken VersionToken { get; private set; }

			public RecoveredStorageIndexVersion(RecoveredStorageIndexes parent, BsnVersionToken versionToken)
			{
				_parent = parent;
				VersionToken = versionToken;
			}

			public StorageIndex GetStorageIndex(IEnumerable<RevisionMapping> revisionMappings)
			{
				StorageIndex.Builder builder = new StorageIndex.Builder();
				foreach (RecoveredIndexEntry value in _parent._recoveredEntries.Values)
				{
					if (value.TryGetEntryAtVersion(VersionToken, out var indexEntry))
					{
						builder.AddEntry(indexEntry);
					}
				}
				foreach (RevisionMapping revisionMapping in revisionMappings)
				{
					builder.AddEntry(revisionMapping.GetIndexEntry(_parent._guidForSerialNumbers));
				}
				return builder.FinishBuild();
			}
		}

		private class RecoveredIndexEntry
		{
			private readonly IndexNodeId _indexNodeId;

			private readonly ArrayGuid _guidForSerialNumbers;

			private readonly List<Tuple<ulong, DataElementId>> _values = new List<Tuple<ulong, DataElementId>>();

			public IEnumerable<Tuple<ulong, DataElementId>> Values => _values;

			public RecoveredIndexEntry(IndexNodeId indexNodeId, ArrayGuid guidForSerialNumbers)
			{
				_indexNodeId = indexNodeId;
				_guidForSerialNumbers = guidForSerialNumbers;
			}

			public void GetVersionAndNextBsns(ulong bsnVersion, out ulong bsnSameVersion, out ulong bsnNextVersion)
			{
				bsnSameVersion = 0uL;
				bsnNextVersion = 0uL;
				IOrderedEnumerable<ulong> source = from x in _values.Select((Tuple<ulong, DataElementId> x) => x.Item1).Distinct()
					orderby x descending
					select x;
				ulong[] array = source.Where((ulong x) => x <= bsnVersion).Take(2).ToArray();
				if (array.Length > 0)
				{
					bsnSameVersion = array[0];
				}
				if (array.Length > 1)
				{
					bsnNextVersion = array[1];
				}
			}

			public bool TryGetEntryAtVersion(BsnVersionToken versionToken, out IndexEntry indexEntry)
			{
				Tuple<ulong, DataElementId> tuple = _values.FirstOrDefault((Tuple<ulong, DataElementId> t) => t.Item1 <= versionToken.BlobSequenceNumber);
				if (tuple != null)
				{
					indexEntry = new IndexEntry(new DataElementGraphNodeId(_indexNodeId), BinaryId.Nil, new DataElementGraphNodeId(tuple.Item2), _indexNodeId.IndexNodeType, new SerialNumber(_guidForSerialNumbers, tuple.Item1));
					return true;
				}
				indexEntry = null;
				return false;
			}

			public void AddValue(DataElementId dataElementId, ulong bsn)
			{
				_values.Add(new Tuple<ulong, DataElementId>(bsn, dataElementId));
				_values.Sort(delegate(Tuple<ulong, DataElementId> x, Tuple<ulong, DataElementId> y)
				{
					if (x.Item1 > y.Item1)
					{
						return -1;
					}
					return (x.Item1 < y.Item1) ? 1 : 0;
				});
			}
		}

		private readonly ArrayGuid _guidForSerialNumbers;

		private readonly List<ulong> _descendingClientAlignedVersions;

		private readonly Dictionary<IndexNodeId, RecoveredIndexEntry> _recoveredEntries = new Dictionary<IndexNodeId, RecoveredIndexEntry>();

		public RecoveredStorageIndexes(ArrayGuid guidForSerialNumbers, IEnumerable<BsnVersionToken> versionTokens)
		{
			_guidForSerialNumbers = guidForSerialNumbers;
			_descendingClientAlignedVersions = (from x in versionTokens.Select((BsnVersionToken x) => x.BlobSequenceNumber).Distinct()
				orderby x descending
				select x).ToList();
		}

		public void AddEntry(IndexEntry indexEntry, ulong bsn)
		{
			((IDictionary<IndexNodeId, RecoveredIndexEntry>)_recoveredEntries).GetAddIfNot(indexEntry.IndexNodeId, (Func<RecoveredIndexEntry>)(() => new RecoveredIndexEntry(indexEntry.IndexNodeId, _guidForSerialNumbers))).AddValue(indexEntry.Edge.TargetNodeId.AsDataElementId, bsn);
		}

		public IEnumerable<RecoveredStorageIndexVersion> GetVersionsLatestFirst()
		{
			Queue<ulong> queue = new Queue<ulong>(_descendingClientAlignedVersions);
			List<ulong> list = new List<ulong>();
			ulong num = ulong.MaxValue;
			ulong num2 = ulong.MaxValue;
			while (num2 != 0)
			{
				ulong num3 = 0uL;
				ulong num4 = 0uL;
				foreach (RecoveredIndexEntry value in _recoveredEntries.Values)
				{
					value.GetVersionAndNextBsns(num2, out var bsnSameVersion, out var bsnNextVersion);
					num3 = Math.Max(num3, bsnSameVersion);
					num4 = Math.Max(num4, bsnNextVersion);
				}
				if (queue.Any())
				{
					ulong num5 = queue.Peek();
					if (num5 < num && num5 >= num3)
					{
						num3 = queue.Dequeue();
					}
				}
				list.Add(num3);
				num = num2;
				num2 = num4;
			}
			return list.Select((ulong x) => new RecoveredStorageIndexVersion(this, new BsnVersionToken(x)));
		}
	}

	private readonly IList<RawHostBlob> _allAvailableHostBlobs;

	private readonly DoctorSettings _doctorSettings;

	private readonly List<RecoveredState> _recovered = new List<RecoveredState>();

	public IList<RecoveredState> Recovered => _recovered.AsReadOnly();

	public static RecoverResult Recover(HostBlobStore source, HostBlobStore destination, DoctorSettings doctorSettings = null, Progress progress = null)
	{
		doctorSettings = doctorSettings ?? new DoctorSettings();
		progress = progress ?? Progress.Nil;
		HostBlobStoreDump hostBlobStoreDump = new HostBlobStoreDump(source);
		if (!doctorSettings.ForceRepair)
		{
			using Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(20), "Checking health");
			DumpAnalysis dumpAnalysis = DumpAnalysis.Create(hostBlobStoreDump, progress2);
			if (dumpAnalysis.IsHealthy)
			{
				return RecoverResult.AlreadyHealthy;
			}
		}
		RecoveredState recoveredState = null;
		using (Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(60), "Repairing"))
		{
			IList<RecoveredState> list = Recover(hostBlobStoreDump, doctorSettings, progress3);
			if (list != null)
			{
				recoveredState = list.FirstOrDefault();
			}
			if (recoveredState == null)
			{
				return RecoverResult.UnableToRepair;
			}
		}
		using (Progress progress4 = progress.CreateChildProgress(new PercentageWorkValue(60), "Writing recovered state"))
		{
			using DisposalEscrow disposal = new DisposalEscrow();
			CobaltEndpoint dest = EndpointUtils.CreateCobaltEndpoint(disposal, new HostBlobStoreEmptyOverride(destination), new CellStorageConfig
			{
				StoreFragmentSize = 1048576uL
			});
			recoveredState.Dump.StoreAsDataElements.Upload(dest, progress4, 3145728uL);
		}
		return RecoverResult.Recovered;
	}

	public static IList<RecoveredState> Recover(IList<RawHostBlob> allAvailableHostBlobs, DoctorSettings doctorSettings = null, Progress progress = null)
	{
		StoreDoctor storeDoctor = new StoreDoctor(allAvailableHostBlobs, doctorSettings);
		storeDoctor.Recover(progress);
		return storeDoctor.Recovered;
	}

	public static IList<RecoveredState> Recover(IList<Atom> allAvailableHostBlobs, DoctorSettings doctorSettings = null, Progress progress = null)
	{
		return Recover(allAvailableHostBlobs.Select((Atom x) => new RawHostBlob(x, null)).ToArray());
	}

	public static IList<RecoveredState> Recover(Dump dump, DoctorSettings doctorSettings = null, Progress progress = null)
	{
		using (progress = Progress.Ensure(progress, "Recovering"))
		{
			doctorSettings = doctorSettings ?? new DoctorSettings();
			if (dump is HostBlobStoreDump hostBlobStoreDump)
			{
				progress.NormalOutput.WriteLine("HostBlobStoreDump detected, running full recovery");
				return Recover(hostBlobStoreDump.AllHostBlobs.Select((HostBlobStoreDump.HostBlobStoreBlob x) => new RawHostBlob(x.Data, x.Bsn)).ToArray(), doctorSettings, progress);
			}
			progress.NormalOutput.WriteLine("DataElementsDump detected, only able to repair");
			DataElementsDump dataElementsDump = RepairDoctor.TryRepair((DataElementsDump)dump, doctorSettings.UseZeroForMissingData, progress);
			if (dataElementsDump == null)
			{
				return new RecoveredState[0];
			}
			return new RecoveredState[1]
			{
				new RecoveredState(dataElementsDump, null, RecoveredHow.Repaired)
			};
		}
	}

	private StoreDoctor(IList<RawHostBlob> allAvailableHostBlobs, DoctorSettings doctorSettings)
	{
		_allAvailableHostBlobs = allAvailableHostBlobs;
		_doctorSettings = doctorSettings ?? new DoctorSettings();
	}

	private void Recover(Progress progress = null)
	{
		using (progress = Progress.Ensure(progress, "Recovering"))
		{
			RecoveredStorageIndexes recoveredIndexes;
			ImmutableState immutableState;
			using (progress.CreateChildProgress("Recovering DataElements and index entries from raw data"))
			{
				RecoverBlobs(_allAvailableHostBlobs, out var guidTableManager, out var recoveredBlobs, out var versionBsns);
				RecoverDataElementsAndIndexEntries(guidTableManager, recoveredBlobs, versionBsns, out recoveredIndexes, out immutableState);
				progress.NormalOutput.WriteObject("Available versions for recovery", versionBsns);
			}
			using (progress.CreateChildProgress("Recovering orphaned revisions"))
			{
				RecoverOrphanedRevisions(immutableState, recoveredIndexes);
			}
			int num = 1;
			foreach (ImmutableState.CandidateState candidate in immutableState.GetCandidates())
			{
				using Progress progress2 = progress.CreateChildProgress($"Recovering candidate state #{checked(num++)}");
				foreach (RecoveredStorageIndexes.RecoveredStorageIndexVersion item in recoveredIndexes.GetVersionsLatestFirst())
				{
					if (_doctorSettings.ConstrainToVersions != null && !_doctorSettings.ConstrainToVersions.Contains(item.VersionToken))
					{
						continue;
					}
					using Progress progress3 = progress2.CreateChildProgress($"Attempting to recover version: {item.VersionToken}");
					StorageIndex storageIndex = item.GetStorageIndex(candidate.RevisionMappings);
					DataElementsDump dataElementsDump = new DataElementsDump(new StoreAsDataElements(candidate.DataElements.Concat(storageIndex.AsEnumerable()), storageIndex.Id));
					DumpAnalysis dumpAnalysis = DumpAnalysis.Create(dataElementsDump, progress);
					if (dumpAnalysis.IsHealthy && !_doctorSettings.ForceRepair)
					{
						progress.VerboseOutput.WriteLine("Storage index version is healthy");
						_recovered.Add(new RecoveredState(dataElementsDump, item.VersionToken, RecoveredHow.FromHealthyState));
					}
					else if (_doctorSettings.ForceRepair || _doctorSettings.Strategy.HasFlag(RepairStrategy.Repair))
					{
						using (progress3.CreateChildProgress("Repairing storage index version"))
						{
							DataElementsDump dataElementsDump2 = RepairDoctor.TryRepair(dataElementsDump, _doctorSettings.UseZeroForMissingData, progress);
							if (dataElementsDump2 != null)
							{
								progress.VerboseOutput.WriteLine("Repair successful");
								_recovered.Add(new RecoveredState(dataElementsDump2, item.VersionToken, RecoveredHow.Repaired));
							}
							else
							{
								progress.VerboseOutput.WriteLine("Repair failed");
							}
						}
					}
					if (_recovered.Any() && _doctorSettings.Strategy.HasFlag(RepairStrategy.StopAfterFirstRecovered))
					{
						break;
					}
				}
				if (_recovered.Any() && _doctorSettings.Strategy.HasFlag(RepairStrategy.StopAfterFirstRecovered))
				{
					break;
				}
			}
			progress.VerboseOutput.WriteLineFormat("Recovered {0} states(s)", _recovered.Count);
		}
	}

	private static ulong? GetBsnForRawHostBlob(RawHostBlob rawHostBlob)
	{
		if (rawHostBlob.Bsn.HasValue)
		{
			return rawHostBlob.Bsn;
		}
		ulong? result = null;
		try
		{
			using (new PushGlobalGuidTable(GuidTable.CreateDynamicForRecovery()))
			{
				HostBlobElement hostBlobElement = HostBlobElement.Read(rawHostBlob.Data, 0uL);
				foreach (SerializationElement child in hostBlobElement.Children)
				{
					if (!(child is ContainedBlobsElement))
					{
						continue;
					}
					foreach (SerializationElement child2 in child.Children)
					{
						if (child2 is ContainedBlobElement)
						{
							ContainedBlobElement containedBlobElement = (ContainedBlobElement)child2;
							result = ((!result.HasValue) ? new ulong?(containedBlobElement.BlobSequenceNumber) : new ulong?(Math.Max(result.Value, containedBlobElement.BlobSequenceNumber)));
						}
						else if (child2 is ContainedMoveableBlobElement)
						{
							ContainedMoveableBlobElement containedMoveableBlobElement = (ContainedMoveableBlobElement)child2;
							result = ((!result.HasValue) ? new ulong?(containedMoveableBlobElement.BlobSequenceNumber) : new ulong?(Math.Max(result.Value, containedMoveableBlobElement.BlobSequenceNumber)));
						}
						else if (child2 is ContainedNonAggregatableBlobElement)
						{
							ContainedNonAggregatableBlobElement containedNonAggregatableBlobElement = (ContainedNonAggregatableBlobElement)child2;
							result = ((!result.HasValue) ? new ulong?(containedNonAggregatableBlobElement.BlobSequenceNumber) : new ulong?(Math.Max(result.Value, containedNonAggregatableBlobElement.BlobSequenceNumber)));
						}
					}
					break;
				}
			}
		}
		catch (ErrorException)
		{
			result = null;
		}
		return result;
	}

	private static void RecoverBlobs(IList<RawHostBlob> allAvailableHostBlobs, out GuidTableManager guidTableManager, out IEnumerable<BlobStore.Blob> recoveredBlobs, out IEnumerable<ulong> versionBsns)
	{
		List<BlobStore.Blob> list = new List<BlobStore.Blob>();
		List<ulong> list2 = new List<ulong>();
		List<KeyValuePair<ulong?, GuidTable>> list3 = new List<KeyValuePair<ulong?, GuidTable>>();
		foreach (RawHostBlob allAvailableHostBlob in allAvailableHostBlobs)
		{
			ulong? num = null;
			try
			{
				using (new PushGlobalGuidTable(GuidTable.CreateDynamicForRecovery()))
				{
					HostBlobElement hostBlobElement = HostBlobElement.Read(allAvailableHostBlob.Data, 0uL);
					if (hostBlobElement.HostBlobId != 1)
					{
						continue;
					}
					IdCompressionInfo idCompressionInfo = null;
					foreach (SerializationElement child in hostBlobElement.Children)
					{
						if (child is IdCompressionInfoElement)
						{
							idCompressionInfo = IdCompressionInfo.FromSerialization((IdCompressionInfoElement)child);
						}
						else
						{
							if (!(child is ContainedBlobsElement))
							{
								continue;
							}
							foreach (SerializationElement child2 in child.Children)
							{
								if (child2 is ContainedBlobElement)
								{
									ContainedBlobElement containedBlobElement = (ContainedBlobElement)child2;
									num = ((!num.HasValue) ? new ulong?(containedBlobElement.BlobSequenceNumber) : new ulong?(Math.Max(num.Value, containedBlobElement.BlobSequenceNumber)));
								}
								else if (child2 is ContainedMoveableBlobElement)
								{
									ContainedMoveableBlobElement containedMoveableBlobElement = (ContainedMoveableBlobElement)child2;
									num = ((!num.HasValue) ? new ulong?(containedMoveableBlobElement.BlobSequenceNumber) : new ulong?(Math.Max(num.Value, containedMoveableBlobElement.BlobSequenceNumber)));
								}
								else if (child2 is ContainedNonAggregatableBlobElement)
								{
									ContainedNonAggregatableBlobElement containedNonAggregatableBlobElement = (ContainedNonAggregatableBlobElement)child2;
									num = ((!num.HasValue) ? new ulong?(containedNonAggregatableBlobElement.BlobSequenceNumber) : new ulong?(Math.Max(num.Value, containedNonAggregatableBlobElement.BlobSequenceNumber)));
								}
							}
							break;
						}
					}
					if (idCompressionInfo != null)
					{
						list3.Add(new KeyValuePair<ulong?, GuidTable>(allAvailableHostBlob.Bsn.HasValue ? allAvailableHostBlob.Bsn : num, idCompressionInfo.GuidTable));
					}
				}
			}
			catch (ErrorException)
			{
			}
		}
		guidTableManager = new GuidTableManager(list3);
		foreach (RawHostBlob allAvailableHostBlob2 in allAvailableHostBlobs)
		{
			try
			{
				ulong? bsnForRawHostBlob = GetBsnForRawHostBlob(allAvailableHostBlob2);
				GuidTable guidTable = (bsnForRawHostBlob.HasValue ? guidTableManager.GetGuidTable(bsnForRawHostBlob.Value) : guidTableManager.GetGuidTable());
				using ((guidTable != null) ? new PushGlobalGuidTable(guidTable) : null)
				{
					HostBlobElement hostBlobElement2 = HostBlobElement.Read(allAvailableHostBlob2.Data, 0uL);
					if (hostBlobElement2.HostBlobId == 1 && allAvailableHostBlob2.Bsn.HasValue)
					{
						list2.Add(allAvailableHostBlob2.Bsn.Value);
					}
					foreach (SerializationElement child3 in hostBlobElement2.Children)
					{
						if (!(child3 is ContainedBlobsElement))
						{
							continue;
						}
						foreach (SerializationElement child4 in child3.Children)
						{
							BlobStore.Blob blob = null;
							if (child4 is ContainedBlobElement)
							{
								ContainedBlobElement containedBlobElement2 = (ContainedBlobElement)child4;
								BlobStore.BlobProperties properties = new BlobStore.BlobProperties(checked((byte)containedBlobElement2.BlobType), (BlobChangeFrequency)checked((uint)containedBlobElement2.BlobChangeFrequency), (BlobTag)checked((uint)containedBlobElement2.BlobTag), nonAggregatable: false, storeInRoot: true);
								blob = new BlobStore.Blob(new BlobStore.BlobId(containedBlobElement2.BlobIdExtendedGuid, checked((uint)containedBlobElement2.BlobIdInteger)), containedBlobElement2.BlobSequenceNumber, containedBlobElement2.BlobIdInteger, containedBlobElement2.Data, properties);
							}
							else if (child4 is ContainedMoveableBlobElement)
							{
								ContainedMoveableBlobElement containedMoveableBlobElement2 = (ContainedMoveableBlobElement)child4;
								BlobStore.BlobProperties properties2 = new BlobStore.BlobProperties(checked((byte)containedMoveableBlobElement2.BlobType), (BlobChangeFrequency)checked((uint)containedMoveableBlobElement2.BlobChangeFrequency), (BlobTag)checked((uint)containedMoveableBlobElement2.BlobTag));
								blob = new BlobStore.Blob(new BlobStore.BlobId(containedMoveableBlobElement2.BlobIdExtendedGuid, checked((uint)containedMoveableBlobElement2.BlobIdInteger)), containedMoveableBlobElement2.BlobSequenceNumber, containedMoveableBlobElement2.BlobIdInteger, containedMoveableBlobElement2.Data, properties2);
							}
							else if (child4 is ContainedNonAggregatableBlobElement)
							{
								ContainedNonAggregatableBlobElement containedNonAggregatableBlobElement2 = (ContainedNonAggregatableBlobElement)child4;
								BlobStore.BlobProperties properties3 = new BlobStore.BlobProperties(checked((byte)containedNonAggregatableBlobElement2.BlobType), (BlobChangeFrequency)checked((uint)containedNonAggregatableBlobElement2.BlobChangeFrequency), (BlobTag)checked((uint)containedNonAggregatableBlobElement2.BlobTag), nonAggregatable: true);
								blob = new BlobStore.Blob(new BlobStore.BlobId(containedNonAggregatableBlobElement2.BlobIdExtendedGuid, checked((uint)containedNonAggregatableBlobElement2.BlobIdInteger)), containedNonAggregatableBlobElement2.BlobSequenceNumber, containedNonAggregatableBlobElement2.BlobIdInteger, containedNonAggregatableBlobElement2.Data, properties3);
							}
							if (blob != null)
							{
								list.Add(blob);
							}
						}
						break;
					}
				}
			}
			catch (ErrorException)
			{
			}
		}
		recoveredBlobs = list;
		versionBsns = list2;
	}

	private static void RecoverDataElementsAndIndexEntries(GuidTableManager guidTableManager, IEnumerable<BlobStore.Blob> recoveredBlobs, IEnumerable<ulong> versionBsns, out RecoveredStorageIndexes recoveredIndexes, out ImmutableState immutableState)
	{
		recoveredIndexes = new RecoveredStorageIndexes(ArrayGuid.NewGuid(), versionBsns.Select((ulong x) => new BsnVersionToken(x)));
		immutableState = new ImmutableState();
		ArrayGuid indexKnowledgeGuid = ArrayGuid.NewGuid();
		foreach (BlobStore.Blob recoveredBlob in recoveredBlobs)
		{
			try
			{
				GuidTable guidTable = guidTableManager.GetGuidTable(recoveredBlob.Bsn);
				using ((guidTable != null) ? new PushGlobalGuidTable(guidTable) : null)
				{
					if (recoveredBlob.BlobId.BinaryId == DataElementGraphOnStore.StorageIndexId)
					{
						BxStoreOnBlobStore.Index index = BxStoreOnBlobStore.Index.LoadFromBlob(recoveredBlob, TransactionContext.Normal);
						foreach (BxStore.IndexEntry entry in index.Entries)
						{
							DataElementGraphOnStore.IndexSerialization.DeserializeValue(entry, indexKnowledgeGuid, out var indexEntry, out var _, out var _);
							if (indexEntry.IndexNodeType == IndexNodeType.RevisionId)
							{
								immutableState.AddRevisionMapping(indexEntry, entry.Bsn);
							}
							else
							{
								recoveredIndexes.AddEntry(indexEntry, entry.Bsn);
							}
						}
					}
					else if (!DataElementGraphOnStore.IsKnownMutableBlob(recoveredBlob.BlobId.BinaryId))
					{
						DataElement dataElement = DataElement.DataElementFromBlob(recoveredBlob.Data, nullIfNotDataElement: true);
						if (dataElement != null)
						{
							immutableState.AddDataElement(dataElement, recoveredBlob.Bsn);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private static void RecoverOrphanedRevisions(ImmutableState immutableState, RecoveredStorageIndexes recoveredStorageIndexes)
	{
		HashSet<DataElementId> mappedRevisionManifestIds = new HashSet<DataElementId>();
		foreach (RevisionMapping item in immutableState.GetCandidatesRevisionMappingsOnly().SelectMany((ImmutableState.CandidateState candidateState) => candidateState.RevisionMappings))
		{
			mappedRevisionManifestIds.Add(item.DataElementId);
		}
		foreach (RecoveredDataElement item2 in from x in immutableState.GetDataElementsOfType<RevisionManifest>()
			where !mappedRevisionManifestIds.Contains(x.DataElementId)
			select x)
		{
			if (item2.PossibleVariations.Any())
			{
				ulong bsn = item2.PossibleVariations.Select((DataElement x) => x.SerialNumber.Sequential).Min();
				RevisionId revisionId = RevisionId.New();
				immutableState.AddRevisionMapping(IndexEntry.ForRevision(revisionId, item2.DataElementId, default(SerialNumber)), bsn);
				CellManifest.Builder builder = new CellManifest.Builder();
				builder.CurrrentRevisionId = revisionId;
				CellManifest cellManifest = builder.FinishBuild();
				immutableState.AddDataElement(cellManifest, bsn);
				CellId rootCellId = GenericFdaGraph.RootCellId;
				recoveredStorageIndexes.AddEntry(IndexEntry.ForCell(rootCellId, cellManifest.Id, default(SerialNumber)), bsn);
				StorageManifest.Builder builder2 = new StorageManifest.Builder();
				builder2.SchemaId = GenericFda.SchemaId;
				StorageManifest.Builder builder3 = builder2;
				builder3.RootCells.Add(RootId.Default, rootCellId);
				StorageManifest storageManifest = builder3.FinishBuild();
				immutableState.AddDataElement(storageManifest, bsn);
				recoveredStorageIndexes.AddEntry(IndexEntry.ForRoot(new DataElementGraphNodeId(storageManifest.Id), default(SerialNumber)), bsn);
			}
		}
	}
}
