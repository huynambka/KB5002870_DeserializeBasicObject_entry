using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.Serialization;
using Cobalt.SerializationElements.HostBlob;
using Cobalt.SerializationElements.HostBlobStoreDumpX;

namespace Cobalt;

public sealed class HostBlobStoreDump : CoreDump, IDiagnosticDumpable
{
	private class HostBlobStoreFileHeader : BinaryHeader
	{
		private readonly byte[] _signature = new Guid("E1260B7D-E5E4-4C0D-80B0-0ED0AE266CEC").ToByteArray();

		public override byte[] Signature => _signature;

		public override ushort VersionNumber => 1;

		public override ushort VersionNumberOldestCompatible => 1;

		public override ushort OldestVersionNumberWeCanParse => 1;

		public override bool HasVersionNumbers => true;

		protected override Error SignatureError => new Error(ErrorValue.IncompatibleVersion);

		protected override Error VersionTooOld => new Error(ErrorValue.IncompatibleVersion);

		protected override Error VersionTooNew => new Error(ErrorValue.IncompatibleVersion);

		protected override Error InvalidData => new Error(ErrorValue.InvalidSerialization);
	}

	private class HostBlobStoreImpl : HostBlobStore
	{
		private readonly HostBlobStoreDump _dump;

		private readonly HostBlobStoreMetrics _metrics = new HostBlobStoreMetrics();

		public override SupportedQueriesFlags SupportedQueries => SupportedQueriesFlags.BlobQuery | SupportedQueriesFlags.ChangesQuery;

		public override ArrayGuid UniqueId => _dump.UniqueId;

		public override HostBlobStoreIds HostBlobStoreIds => _dump.HostBlobStoreIds;

		public HostBlobStoreImpl(HostBlobStoreDump dump)
		{
			_dump = dump;
		}

		public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
		{
			checked
			{
				_metrics.Roundtrips++;
				_metrics.Queries++;
				foreach (StoreQuery query in queries)
				{
					if (query is BlobQuery)
					{
						BlobQuery blobQuery = query as BlobQuery;
						_dump.TryGetBlob(blobQuery.HostBlobId, out var blob);
						blobQuery.QueriedBlob = blob;
						_metrics.ReadBlobBytes += ((blob != null) ? ((ulong)blob.Data.Length) : 0);
						_metrics.ReadBlobsFound += ((blob != null) ? 1 : 0);
						_metrics.ReadBlobsNotFound += ((blob == null) ? 1 : 0);
						continue;
					}
					if (query is ChangesQuery)
					{
						ChangesQuery changesQuery = query as ChangesQuery;
						List<Blob> list = new List<Blob>();
						foreach (HostBlobStoreBlob hostBlob in _dump.HostBlobs)
						{
							if (hostBlob.Bsn > changesQuery.WaterlineBsn && !changesQuery.ExcludeFilter.ShouldExcludeBlobWithTag(hostBlob.Tag))
							{
								list.Add(hostBlob);
							}
						}
						changesQuery.QueriedBlobs = list;
						changesQuery.NewWaterlineBsn = _dump.HostBlobStoreIds.StoreBsn;
						changesQuery.AreChangesIncomplete = false;
						_metrics.ChangeQueriedBlobs += list.Count;
						_metrics.ChangeQueriedBlobBytes += list.Aggregate(0uL, (ulong acc, Blob blob2) => acc + (ulong)blob2.Data.Length);
						continue;
					}
					throw new ArgumentException("Unknown query type to ExecuteQuery.");
				}
			}
		}

		public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
		{
			throw new NotSupportedException("HostBlobStoreDump does not support writes. Copy to a LocalHostBlobStore if you need this functionality.");
		}

		public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
		{
			throw new NotSupportedException("HostBlobStoreDump does not support writes. Copy to a LocalHostBlobStore if you need this functionality.");
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			throw new NotSupportedException("HostBlobStoreDump does not support writes. Copy to a LocalHostBlobStore if you need this functionality.");
		}

		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
		{
			return _dump.HostBlobStoreIds.GetCurrentStoreBsn(transactionContext);
		}

		public override HostBlobStoreMetrics GetMetrics()
		{
			return _metrics;
		}
	}

	public class HostBlobStoreBlob : HostBlobStore.Blob, IDiagnosticDumpable
	{
		public object DiagnosticObject { get; set; }

		public FormattedString DiagnosticDumpName => "HostBlob";

		public HostBlobStoreBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType)
			: base(hostBlobId, bsn, data, changeFrequency, tag, commitType)
		{
		}

		public HostBlobStoreBlob(HostBlobStore.Blob blob)
			: base(blob.HostBlobId, blob.Bsn, blob.Data, blob.ChangeFrequency, blob.Tag, blob.CommitType)
		{
		}

		public override string ToString()
		{
			return $"BlobId:{base.HostBlobId}, Bsn:{base.Bsn}";
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("HostBlobId", base.HostBlobId);
			diagnosticDumpTable.AddRow("Size", new ByteSize(Data.Length));
			diagnosticDumpTable.AddRow("Bsn", base.Bsn);
			diagnosticDumpTable.AddRow("Change Frequency", base.ChangeFrequency);
			diagnosticDumpTable.AddRow("Tag", base.Tag);
			diagnosticDumpTable.AddRow("CommitType", base.CommitType);
			diagnosticDumpTable.AddRow("Contents", DiagnosticObject ?? new BytesDump(Data, readAll: true));
			return diagnosticDumpTable;
		}
	}

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(HostStoreElement),
		1
	} };

	private static readonly HostBlobStoreFileHeader FileHeader = new HostBlobStoreFileHeader();

	private readonly DictionaryDupeTracking<ulong, HostBlobStoreBlob> _blobs;

	private readonly DictionaryDupeTracking<ulong, HostBlobStoreBlob> _multiSessionBlobs;

	private readonly Dictionary<ulong, HashSet<HostBlobStoreBlob>> _bsnMappings;

	private readonly Exception _dumpGenerationException;

	public IList<HostBlobStoreBlob> HostBlobs => _blobs.ValueList;

	public IEnumerable<HostBlobStoreBlob> DuplicateHostBlobs => _blobs.DuplicateValues;

	public IEnumerable<HostBlobStoreBlob> AllHostBlobs => HostBlobs.Concat(DuplicateHostBlobs);

	public IList<HostBlobStoreBlob> MultiSessionHostBlobs
	{
		get
		{
			if (_multiSessionBlobs == null)
			{
				return new List<HostBlobStoreBlob>();
			}
			return _multiSessionBlobs.ValueList;
		}
	}

	public IEnumerable<HostBlobStoreBlob> DuplicateMultiSessionHostBlobs
	{
		get
		{
			if (_multiSessionBlobs == null)
			{
				return new List<HostBlobStoreBlob>();
			}
			return _multiSessionBlobs.DuplicateValues;
		}
	}

	public bool IncludesMultiSessionState { get; private set; }

	public bool HasMultiSessionState
	{
		get
		{
			if (IncludesMultiSessionState)
			{
				return _multiSessionBlobs.Any();
			}
			return false;
		}
	}

	public ArrayGuid UniqueId { get; private set; }

	public HostBlobStoreIds HostBlobStoreIds { get; private set; }

	public ulong NextBlobId { get; private set; }

	public HostBlobStore HostBlobStore { get; private set; }

	public IEnumerable<Tuple<ulong, ISet<HostBlobStoreBlob>>> BsnToBlobs => _bsnMappings.Select((KeyValuePair<ulong, HashSet<HostBlobStoreBlob>> kv) => new Tuple<ulong, ISet<HostBlobStoreBlob>>(kv.Key, kv.Value));

	public FormattedString DiagnosticDumpName => "Host Blob Store";

	public HostBlobStoreDump(HostBlobStore hostBlobStore, bool includeMultiSessionState = false)
		: this()
	{
		try
		{
			_blobs = new DictionaryDupeTracking<ulong, HostBlobStoreBlob>();
			_multiSessionBlobs = new DictionaryDupeTracking<ulong, HostBlobStoreBlob>();
			_bsnMappings = new Dictionary<ulong, HashSet<HostBlobStoreBlob>>();
			ulong waterlineBsn = 0uL;
			HostBlobStore.ChangesQuery changesQuery;
			do
			{
				changesQuery = new HostBlobStore.ChangesQuery
				{
					WaterlineBsn = waterlineBsn,
					BlobBytesQuota = 8388608uL,
					IncludeMultiSessionUpdateHostBlobs = includeMultiSessionState
				};
				hostBlobStore.ExecuteQuery(changesQuery);
				foreach (HostBlobStore.Blob queriedBlob in changesQuery.QueriedBlobs)
				{
					HostBlobStoreBlob hostBlobStoreBlob = new HostBlobStoreBlob(queriedBlob);
					if (hostBlobStoreBlob.CommitType == BlobCommitType.CommittedBlob)
					{
						_blobs.Add(queriedBlob.HostBlobId, hostBlobStoreBlob);
					}
					else
					{
						_multiSessionBlobs.Add(queriedBlob.HostBlobId, hostBlobStoreBlob);
					}
					_bsnMappings.GetAddIfNot(queriedBlob.Bsn).Add(hostBlobStoreBlob);
				}
				waterlineBsn = changesQuery.NewWaterlineBsn;
			}
			while (changesQuery.AreChangesIncomplete);
			IncludesMultiSessionState = includeMultiSessionState;
			UniqueId = hostBlobStore.UniqueId;
			HostBlobStoreIds = hostBlobStore.HostBlobStoreIds;
		}
		catch (Exception dumpGenerationException)
		{
			_dumpGenerationException = dumpGenerationException;
		}
	}

	public static HostBlobStoreDump Download(CobaltEndpoint endpoint, Progress progress = null, UserAgent userAgent = null, ulong bufferSize = 0uL, VersionToken versionToken = null, FilePartitionId? partitionId = null, bool includeMultiSessionState = false)
	{
		Atom serialization = DownloadSerializedDumpFromEndpoint(endpoint, progress, userAgent, bufferSize, versionToken, partitionId, includeMultiSessionState);
		return new HostBlobStoreDump(serialization);
	}

	public static Atom DownloadSerializedDumpFromEndpoint(CobaltEndpoint endpoint, Progress progress = null, UserAgent userAgent = null, ulong bufferSize = 0uL, VersionToken versionToken = null, FilePartitionId? partitionId = null, bool includeMultiSessionState = false)
	{
		using (progress = Progress.Ensure(progress, "Downloading Dump"))
		{
			ulong coherencyId = 0uL;
			ulong startPoint = 0uL;
			List<Atom> list = new List<Atom>();
			QueryDiagnosticStorageDumpRequest queryDiagnosticStorageDumpRequest;
			do
			{
				RequestBatch requestBatch = new RequestBatch();
				requestBatch.CoreRequestBatchOption.Input.RoundtripClientScenario = new RoundtripClientScenario
				{
					RequestSourceProp = RoundtripClientScenario.RequestSource.UserGenerated
				};
				if (userAgent != null)
				{
					requestBatch.CoreRequestBatchOption.Input.UserAgent = userAgent;
				}
				queryDiagnosticStorageDumpRequest = requestBatch.CreateRequest<QueryDiagnosticStorageDumpRequest>();
				queryDiagnosticStorageDumpRequest.Input = new QueryDiagnosticStorageDumpRequest.InputType
				{
					DumpFormatId = (includeMultiSessionState ? QueryDiagnosticStorageDumpRequest.HostBlobStoreWithMultiSessionFormatId : QueryDiagnosticStorageDumpRequest.HostBlobStoreFormatId),
					CoherencyId = coherencyId,
					StartPoint = startPoint,
					Quota = Math.Max(bufferSize, 1048576uL),
					Version = versionToken
				};
				queryDiagnosticStorageDumpRequest.PartitionId = partitionId ?? FilePartitionId.Content;
				endpoint.ExecuteRequestBatchWithRetry(requestBatch, Progress.Nil, 5, new TimeSpan(0, 0, 0, 2));
				queryDiagnosticStorageDumpRequest.ThrowIfError();
				list.Add(queryDiagnosticStorageDumpRequest.Output.Dump);
				coherencyId = queryDiagnosticStorageDumpRequest.Output.CoherencyId;
				startPoint = queryDiagnosticStorageDumpRequest.Output.NextStartPoint;
				progress.Tickle();
			}
			while (queryDiagnosticStorageDumpRequest.Output.IsPartialResult);
			return Merge(list);
		}
	}

	public HostBlobStoreDump(Atom serialization, ArrayGuid? storeGuidOverride = null)
		: this(new Atom[1] { serialization }, storeGuidOverride)
	{
	}

	public HostBlobStoreDump(IEnumerable<Atom> serializations, ArrayGuid? storeGuidOverride = null)
		: this()
	{
		try
		{
			using (new PushIdNamespace(IdNamespace))
			{
				_blobs = new DictionaryDupeTracking<ulong, HostBlobStoreBlob>();
				_multiSessionBlobs = new DictionaryDupeTracking<ulong, HostBlobStoreBlob>();
				_bsnMappings = new Dictionary<ulong, HashSet<HostBlobStoreBlob>>();
				bool flag = false;
				ulong num = 0uL;
				foreach (Atom serialization in serializations)
				{
					HostStoreElement hostStoreElement = HostStoreElement.Read(FileHeader, serialization, nullIfSignatureError: true);
					if (hostStoreElement == null)
					{
						continue;
					}
					if (flag && IncludesMultiSessionState != hostStoreElement.IncludesMultiSessionState)
					{
						throw new ErrorExceptionTag(35497031u, ErrorValue.InvalidSerialization);
					}
					if (flag && HostBlobStoreIds.StoreBsn != hostStoreElement.CurrentStoreBsn)
					{
						throw new ErrorExceptionTag(35497032u, ErrorValue.InvalidSerialization);
					}
					if (flag && HostBlobStoreIds.MultiSessionStoreBsn != hostStoreElement.MultiSessionCurrentStoreBsn && hostStoreElement.MultiSessionCurrentStoreBsn != 0)
					{
						throw new ErrorExceptionTag(35497033u, ErrorValue.InvalidSerialization);
					}
					IncludesMultiSessionState = hostStoreElement.IncludesMultiSessionState;
					UniqueId = storeGuidOverride ?? hostStoreElement.UniqueId;
					HostBlobStoreIds = new HostBlobStoreIds(hostStoreElement.CurrentStoreBsn, (hostStoreElement.MultiSessionCurrentStoreBsn != 0) ? hostStoreElement.MultiSessionCurrentStoreBsn : hostStoreElement.CurrentStoreBsn);
					num = Math.Max(num, hostStoreElement.WaterlineBsn);
					flag = true;
					if (hostStoreElement.HostBlobs != null)
					{
						if (hostStoreElement.HostBlobs.Blobs != null)
						{
							foreach (SerializedHostBlobElementCustomTagFormat item in hostStoreElement.HostBlobs.Blobs.Where((SerializedHostBlobElementCustomTagFormat x) => !x.IsDuplicate))
							{
								HostBlobStoreBlob hostBlobStoreBlob = new HostBlobStoreBlob(item.HostBlobId, item.Bsn, item.Data, (BlobChangeFrequency)checked((uint)item.ChangeFrequency), (BlobTag)checked((uint)item.Tag), BlobCommitType.CommittedBlob);
								_blobs.Add(item.HostBlobId, hostBlobStoreBlob);
								_bsnMappings.GetAddIfNot(item.Bsn).Add(hostBlobStoreBlob);
							}
							foreach (SerializedHostBlobElementCustomTagFormat item2 in hostStoreElement.HostBlobs.Blobs.Where((SerializedHostBlobElementCustomTagFormat x) => x.IsDuplicate))
							{
								HostBlobStoreBlob hostBlobStoreBlob2 = new HostBlobStoreBlob(item2.HostBlobId, item2.Bsn, item2.Data, (BlobChangeFrequency)checked((uint)item2.ChangeFrequency), (BlobTag)checked((uint)item2.Tag), BlobCommitType.CommittedBlob);
								_blobs.Add(item2.HostBlobId, hostBlobStoreBlob2);
								_bsnMappings.GetAddIfNot(item2.Bsn).Add(hostBlobStoreBlob2);
							}
						}
						if (hostStoreElement.HostBlobs.MultiSessionBlobs == null)
						{
							continue;
						}
						foreach (SerializedMultiSessionHostBlobElement item3 in hostStoreElement.HostBlobs.MultiSessionBlobs.Where((SerializedMultiSessionHostBlobElement x) => !x.IsDuplicate))
						{
							HostBlobStoreBlob hostBlobStoreBlob3 = new HostBlobStoreBlob(item3.HostBlobId, item3.Bsn, item3.Data, (BlobChangeFrequency)checked((uint)item3.ChangeFrequency), (BlobTag)checked((uint)item3.Tag), BlobCommitType.MultiSessionUpdateBlob);
							_multiSessionBlobs.Add(item3.HostBlobId, hostBlobStoreBlob3);
							_bsnMappings.GetAddIfNot(item3.Bsn).Add(hostBlobStoreBlob3);
						}
						foreach (SerializedMultiSessionHostBlobElement item4 in hostStoreElement.HostBlobs.MultiSessionBlobs.Where((SerializedMultiSessionHostBlobElement x) => x.IsDuplicate))
						{
							HostBlobStoreBlob hostBlobStoreBlob4 = new HostBlobStoreBlob(item4.HostBlobId, item4.Bsn, item4.Data, (BlobChangeFrequency)checked((uint)item4.ChangeFrequency), (BlobTag)checked((uint)item4.Tag), BlobCommitType.MultiSessionUpdateBlob);
							_multiSessionBlobs.Add(item4.HostBlobId, hostBlobStoreBlob4);
							_bsnMappings.GetAddIfNot(item4.Bsn).Add(hostBlobStoreBlob4);
						}
					}
					else if (!BytesUtils.TryRawAndTextDecoded(serialization, delegate(Atom decodedData)
					{
						HostBlobElement hostBlobElement = HostBlobElement.Read(decodedData, 0uL);
						if (hostBlobElement.ElementId != 1)
						{
							return false;
						}
						HostBlobStoreBlob value = new HostBlobStoreBlob(1uL, 9223372036854775807uL, decodedData, BlobChangeFrequency.Frequent, BlobTag.General, BlobCommitType.CommittedBlob);
						_blobs.Add(1uL, value);
						return true;
					}))
					{
						throw new ErrorExceptionTag(35497034u, ErrorValue.InvalidSerialization);
					}
				}
				if (HostBlobStoreIds.StoreBsn == 0 && HostBlobStoreIds.MultiSessionStoreBsn == 0 && !IncludesMultiSessionState)
				{
					HostBlobStoreIds = new HostBlobStoreIds(num);
				}
				ulong val = ((_blobs.Count > 0) ? _blobs.Keys.Max() : 0);
				ulong val2 = ((_multiSessionBlobs.Count > 0) ? _multiSessionBlobs.Keys.Max() : 0);
				NextBlobId = checked(Math.Max(val, val2) + 1);
				if (!flag)
				{
					throw new ErrorExceptionTag(35497035u, ErrorValue.InvalidSerialization);
				}
			}
		}
		catch (Exception dumpGenerationException)
		{
			_dumpGenerationException = dumpGenerationException;
		}
	}

	public HostBlobStoreDump(IEnumerable<HostBlobStore.Blob> blobs, ulong waterlineBsn)
		: this()
	{
		try
		{
			_blobs = new DictionaryDupeTracking<ulong, HostBlobStoreBlob>();
			_bsnMappings = new Dictionary<ulong, HashSet<HostBlobStoreBlob>>();
			foreach (HostBlobStore.Blob blob in blobs)
			{
				HostBlobStoreBlob hostBlobStoreBlob = new HostBlobStoreBlob(blob);
				_blobs.Add(blob.HostBlobId, hostBlobStoreBlob);
				_bsnMappings.GetAddIfNot(blob.Bsn).Add(hostBlobStoreBlob);
				waterlineBsn = Math.Max(waterlineBsn, blob.Bsn);
			}
			HostBlobStoreIds = new HostBlobStoreIds(waterlineBsn);
			NextBlobId = ((_blobs.Count > 0) ? checked(_blobs.Keys.Max() + 1) : 1);
		}
		catch (Exception dumpGenerationException)
		{
			_dumpGenerationException = dumpGenerationException;
		}
	}

	private HostBlobStoreDump()
	{
		HostBlobStore = new HostBlobStoreImpl(this);
	}

	public override DumpReport GetReport(Progress progress)
	{
		DumpReport dumpReport = new DumpReport("HostBlobStore");
		if (_dumpGenerationException != null)
		{
			dumpReport.AddIssue("Creating a HostBlobStoreDump failed.", _dumpGenerationException);
		}
		foreach (HostBlobStoreBlob duplicateValue in _blobs.DuplicateValues)
		{
			dumpReport.AddIssue("HostBlob {0} has a duplicate HostBlobId with another host blob", duplicateValue.HostBlobId);
		}
		foreach (HostBlobStoreBlob item in HostBlobs.Where((HostBlobStoreBlob hostBlob) => hostBlob.Bsn > HostBlobStoreIds.StoreBsn))
		{
			dumpReport.AddIssue("HostBlob {0} has an invalid BSN {1} which is > current store BSN of {2}", item.HostBlobId, item.Bsn, HostBlobStoreIds.StoreBsn);
		}
		foreach (Tuple<ulong, ISet<HostBlobStoreBlob>> item2 in BsnToBlobs.Where((Tuple<ulong, ISet<HostBlobStoreBlob>> tuple) => tuple.Item2.Count > 1))
		{
			dumpReport.AddIssue("BSN {0} is shared across blobs {1}", item2.Item1, string.Join(", ", item2.Item2.Select((HostBlobStoreBlob b) => b.HostBlobId)));
		}
		if (_multiSessionBlobs != null && _multiSessionBlobs.Any())
		{
			foreach (HostBlobStoreBlob item3 in MultiSessionHostBlobs.Where((HostBlobStoreBlob multiSessionHostBlob) => multiSessionHostBlob.Bsn < HostBlobStoreIds.StoreBsn))
			{
				dumpReport.AddIssue("Multi-sessions hostBlob {0} has an invalid BSN {1} which is <= current store BSN of {2}", item3.HostBlobId, item3.Bsn, HostBlobStoreIds.StoreBsn);
			}
		}
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("HostBlobCount", _blobs.Count);
		diagnosticDumpTable.AddRow("HostBlobSizes", Values<long, ValuesUnits.Bytes>.Create(_blobs.Values, (HostBlobStoreBlob x) => x.Data.Length));
		if (_multiSessionBlobs != null && _multiSessionBlobs.Any())
		{
			diagnosticDumpTable.AddRow("MultiSessionHostBlobCount", _multiSessionBlobs.Count);
			diagnosticDumpTable.AddRow("MultiSessionHostBlobSizes", Values<long, ValuesUnits.Bytes>.Create(_multiSessionBlobs.Values, (HostBlobStoreBlob x) => x.Data.Length));
		}
		dumpReport.AddDiagnosticObject("Metrics", diagnosticDumpTable);
		dumpReport.MarkChecked();
		return dumpReport;
	}

	public override Atom Serialize()
	{
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(FileHeader);
		binarySerializationWriter.Write(new HostStoreElement
		{
			CurrentStoreBsn = HostBlobStoreIds.StoreBsn,
			MultiSessionCurrentStoreBsn = HostBlobStoreIds.MultiSessionStoreBsn,
			WaterlineBsn = Math.Max(HostBlobStoreIds.StoreBsn, HostBlobStoreIds.MultiSessionStoreBsn),
			IncludesMultiSessionState = IncludesMultiSessionState,
			UniqueId = UniqueId,
			HostBlobs = new SerializedHostStoreBlobsElement
			{
				Blobs = new List<SerializedHostBlobElementCustomTagFormat>(HostBlobs.Select((HostBlobStoreBlob blob) => new SerializedHostBlobElementCustomTagFormat
				{
					HostBlobId = blob.HostBlobId,
					Bsn = blob.Bsn,
					Data = blob.Data,
					ChangeFrequency = (ulong)blob.ChangeFrequency,
					Tag = (ulong)blob.Tag
				}).Concat(DuplicateHostBlobs.Select((HostBlobStoreBlob blob) => new SerializedHostBlobElementCustomTagFormat
				{
					HostBlobId = blob.HostBlobId,
					Bsn = blob.Bsn,
					Data = blob.Data,
					ChangeFrequency = (ulong)blob.ChangeFrequency,
					Tag = (ulong)blob.Tag,
					IsDuplicate = true
				}))),
				MultiSessionBlobs = new List<SerializedMultiSessionHostBlobElement>(MultiSessionHostBlobs.Select((HostBlobStoreBlob blob) => new SerializedMultiSessionHostBlobElement
				{
					HostBlobId = blob.HostBlobId,
					Bsn = blob.Bsn,
					Data = blob.Data,
					ChangeFrequency = (ulong)blob.ChangeFrequency,
					Tag = (ulong)blob.Tag
				}).Concat(DuplicateMultiSessionHostBlobs.Select((HostBlobStoreBlob blob) => new SerializedMultiSessionHostBlobElement
				{
					HostBlobId = blob.HostBlobId,
					Bsn = blob.Bsn,
					Data = blob.Data,
					ChangeFrequency = (ulong)blob.ChangeFrequency,
					Tag = (ulong)blob.Tag,
					IsDuplicate = true
				})))
			}
		}, 1);
		return binarySerializationWriter.FinishAndGetAtom();
	}

	public static bool IsHostBlobStoreSerialization(Atom data)
	{
		try
		{
			if (FileHeader.Read(new CobaltBinaryReader(data), falseIfWrongSignature: true))
			{
				return true;
			}
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
		}
		try
		{
			return BytesUtils.TryRawAndTextDecoded(data, delegate(Atom decodedData)
			{
				HostBlobElement hostBlobElement = HostBlobElement.Read(decodedData, 0uL);
				return hostBlobElement.ElementId == 1;
			});
		}
		catch (Exception e2)
		{
			if (HostServices.Current.IsInternalHostException(e2))
			{
				throw;
			}
		}
		return false;
	}

	public static Atom Merge(IEnumerable<Atom> serializations)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			bool flag = false;
			bool flag2 = false;
			ulong num = 0uL;
			ulong num2 = 0uL;
			ulong num3 = 0uL;
			List<SerializedHostBlobElementCustomTagFormat> list = new List<SerializedHostBlobElementCustomTagFormat>();
			List<SerializedMultiSessionHostBlobElement> list2 = new List<SerializedMultiSessionHostBlobElement>();
			foreach (Atom serialization in serializations)
			{
				HostStoreElement hostStoreElement = HostStoreElement.Read(FileHeader, serialization);
				if (flag && flag2 != hostStoreElement.IncludesMultiSessionState)
				{
					throw new ErrorExceptionTag(35497036u, ErrorValue.InvalidSerialization);
				}
				if (flag && num != hostStoreElement.CurrentStoreBsn)
				{
					throw new ErrorExceptionTag(35497037u, ErrorValue.InvalidSerialization);
				}
				if (flag && num2 != hostStoreElement.MultiSessionCurrentStoreBsn)
				{
					throw new ErrorExceptionTag(35497038u, ErrorValue.InvalidSerialization);
				}
				flag2 = hostStoreElement.IncludesMultiSessionState;
				num = hostStoreElement.CurrentStoreBsn;
				num2 = hostStoreElement.MultiSessionCurrentStoreBsn;
				num3 = Math.Max(num3, hostStoreElement.WaterlineBsn);
				flag = true;
				if (hostStoreElement.HostBlobs != null && hostStoreElement.HostBlobs.Blobs != null)
				{
					list.AddRange(hostStoreElement.HostBlobs.Blobs);
				}
				if (hostStoreElement.HostBlobs != null && hostStoreElement.HostBlobs.MultiSessionBlobs != null)
				{
					list2.AddRange(hostStoreElement.HostBlobs.MultiSessionBlobs);
				}
			}
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(FileHeader);
			binarySerializationWriter.Write(new HostStoreElement
			{
				CurrentStoreBsn = num,
				MultiSessionCurrentStoreBsn = num2,
				IncludesMultiSessionState = flag2,
				WaterlineBsn = num3,
				HostBlobs = new SerializedHostStoreBlobsElement
				{
					Blobs = new List<SerializedHostBlobElementCustomTagFormat>(list),
					MultiSessionBlobs = new List<SerializedMultiSessionHostBlobElement>(list2)
				}
			});
			return binarySerializationWriter.FinishAndGetAtom();
		}
	}

	public static void Serialize(HostBlobStore hostBlobStore, ulong startWaterline, ulong? quota, bool includeMultiSessionUpdateHostBlobs, out Atom serializedData, out ulong updatedWaterline, out bool isIncomplete)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			HostBlobStore.ChangesQuery changesQuery = new HostBlobStore.ChangesQuery();
			changesQuery.WaterlineBsn = startWaterline;
			changesQuery.BlobBytesQuota = quota;
			changesQuery.IncludeMultiSessionUpdateHostBlobs = includeMultiSessionUpdateHostBlobs;
			HostBlobStore.ChangesQuery changesQuery2 = changesQuery;
			hostBlobStore.ExecuteQuery(changesQuery2);
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(FileHeader);
			binarySerializationWriter.Write(new HostStoreElement
			{
				UniqueId = hostBlobStore.UniqueId,
				WaterlineBsn = changesQuery2.NewWaterlineBsn,
				CurrentStoreBsn = hostBlobStore.CurrentStoreBsn,
				MultiSessionCurrentStoreBsn = (includeMultiSessionUpdateHostBlobs ? hostBlobStore.GetCurrentStoreBsn(TransactionContext.MultiSession) : 0),
				IncludesMultiSessionState = includeMultiSessionUpdateHostBlobs,
				HostBlobs = new SerializedHostStoreBlobsElement
				{
					Blobs = new List<SerializedHostBlobElementCustomTagFormat>(from blob in changesQuery2.QueriedBlobs
						where blob.CommitType == BlobCommitType.CommittedBlob
						select new SerializedHostBlobElementCustomTagFormat
						{
							HostBlobId = blob.HostBlobId,
							Bsn = blob.Bsn,
							Data = blob.Data,
							ChangeFrequency = (ulong)blob.ChangeFrequency,
							Tag = (ulong)blob.Tag
						}),
					MultiSessionBlobs = new List<SerializedMultiSessionHostBlobElement>(from blob in changesQuery2.QueriedBlobs
						where blob.CommitType == BlobCommitType.MultiSessionUpdateBlob
						select new SerializedMultiSessionHostBlobElement
						{
							HostBlobId = blob.HostBlobId,
							Bsn = blob.Bsn,
							Data = blob.Data,
							ChangeFrequency = (ulong)blob.ChangeFrequency,
							Tag = (ulong)blob.Tag
						})
				}
			});
			serializedData = binarySerializationWriter.FinishAndGetAtom();
			updatedWaterline = changesQuery2.NewWaterlineBsn;
			isIncomplete = changesQuery2.AreChangesIncomplete;
		}
	}

	public static Atom Serialize(HostBlobStore hostBlobStore, bool includeMultiSessionUpdateHostBlobs = false)
	{
		Serialize(hostBlobStore, 0uL, null, includeMultiSessionUpdateHostBlobs, out var serializedData, out var _, out var _);
		return serializedData;
	}

	public IList<HostBlobStoreBlob> GetNormalNonRootHostBlobs(bool excludeRoot)
	{
		if (_blobs == null)
		{
			return new HostBlobStoreBlob[0];
		}
		return _blobs.ValueList.Where((HostBlobStoreBlob x) => !BlobAggregatorNew.IsRootHostBlob(x.HostBlobId) || (!excludeRoot && x.HostBlobId == BlobAggregatorNew.GetRootHostBlobId(TransactionContext.Normal))).ToArray();
	}

	public IList<HostBlobStoreBlob> GetMultiSessionNonRootHostBlobs()
	{
		if (_multiSessionBlobs == null)
		{
			return new HostBlobStoreBlob[0];
		}
		return _multiSessionBlobs.ValueList.Where((HostBlobStoreBlob x) => !BlobAggregatorNew.IsRootHostBlob(x.HostBlobId) || x.HostBlobId == BlobAggregatorNew.GetRootHostBlobId(TransactionContext.MultiSession)).ToArray();
	}

	public bool TryGetBlob(ulong hostBlobId, out HostBlobStoreBlob blob, bool includeMultiSession = false)
	{
		if (includeMultiSession && _multiSessionBlobs != null && _multiSessionBlobs.TryGetValue(hostBlobId, out blob))
		{
			return true;
		}
		return _blobs.TryGetValue(hostBlobId, out blob);
	}

	public HostBlobStore CreateReadWriteHostBlobStoreCopy(LocalHostBlobStore.Config config)
	{
		return LocalHostBlobStore.CreateFromDeepStoreCopy(HostBlobStore, config);
	}

	public object ToDiagnosticDump()
	{
		List<HostBlobStoreBlob> list = new List<HostBlobStoreBlob>(HostBlobs);
		list.Sort((HostBlobStoreBlob blob1, HostBlobStoreBlob blob2) => blob1.HostBlobId.CompareTo(blob2.HostBlobId));
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Current Store BSN", HostBlobStoreIds.StoreBsn);
		diagnosticDumpTable.AddRow("Current Store MultiSession BSN", HostBlobStoreIds.MultiSessionStoreBsn);
		diagnosticDumpTable.AddRow("Number of blobs", HostBlobs.Count);
		diagnosticDumpTable.AddRow("Total size of blobs", new ByteSize((HostBlobs.Count > 0) ? HostBlobs.Sum((HostBlobStoreBlob blob) => blob.Data.Length) : 0));
		diagnosticDumpTable.AddRow("Average size of blobs", new ByteSize((HostBlobs.Count > 0) ? HostBlobs.Average((HostBlobStoreBlob blob) => blob.Data.Length) : 0.0));
		diagnosticDumpTable.AddRow("Size of Tagged Blobs", GetTagSizeDistribution(HostBlobs));
		checked
		{
			diagnosticDumpTable.AddRow("Size Histogram", Histogram.CreateLogHistogram("Blob Size", "Count", HostBlobs.Select((HostBlobStoreBlob blob) => (ulong)blob.Data.Length), (ulong x) => new ByteSize(x)));
			if (MultiSessionHostBlobs != null && MultiSessionHostBlobs.Any())
			{
				diagnosticDumpTable.AddRow("Number of multi-session blobs", MultiSessionHostBlobs.Count);
				diagnosticDumpTable.AddRow("Total size of multi-session blobs", new ByteSize((MultiSessionHostBlobs.Count > 0) ? MultiSessionHostBlobs.Sum((HostBlobStoreBlob blob) => blob.Data.Length) : 0));
				diagnosticDumpTable.AddRow("Average size of multi-session blobs", new ByteSize((MultiSessionHostBlobs.Count > 0) ? MultiSessionHostBlobs.Average((HostBlobStoreBlob blob) => blob.Data.Length) : 0.0));
				diagnosticDumpTable.AddRow("Size of tagged multi-session blobs", GetTagSizeDistribution(MultiSessionHostBlobs));
				diagnosticDumpTable.AddRow("Size Histogram", Histogram.CreateLogHistogram("Blob Size", "Count", MultiSessionHostBlobs.Select((HostBlobStoreBlob blob) => (ulong)blob.Data.Length)));
			}
			diagnosticDumpTable.AddRow("Blobs", list);
			if (MultiSessionHostBlobs != null && MultiSessionHostBlobs.Any())
			{
				List<HostBlobStoreBlob> list2 = new List<HostBlobStoreBlob>(MultiSessionHostBlobs);
				list2.Sort((HostBlobStoreBlob blob1, HostBlobStoreBlob blob2) => blob1.HostBlobId.CompareTo(blob2.HostBlobId));
				diagnosticDumpTable.AddRow("Multi-session Blobs", list2);
			}
			return diagnosticDumpTable;
		}
	}

	private DiagnosticDumpTable GetTagSizeDistribution(IEnumerable<HostBlobStoreBlob> blobs)
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Tag", "Size");
		foreach (BlobTag tag in Enum.GetValues(typeof(BlobTag)).Cast<BlobTag>())
		{
			object[] array = new object[2]
			{
				Enum.GetName(typeof(BlobTag), tag),
				null
			};
			Func<HostBlobStoreBlob, bool> predicate = (HostBlobStoreBlob blob) => blob.Tag == tag;
			array[1] = new ByteSize(blobs.Where(predicate).Sum((HostBlobStoreBlob blob) => blob.Data.Length));
			diagnosticDumpTable.AddRow(array);
		}
		return diagnosticDumpTable;
	}
}
