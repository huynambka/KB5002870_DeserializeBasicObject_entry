using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.ReportMetrics;

namespace Cobalt;

public class BlobAggregatorDump : Dump, IDiagnosticDumpable
{
	public class DumpAggregatorBlob : AggregatorBlob, IDiagnosticDumpable
	{
		public object DiagnosticObject { get; set; }

		public HostBlobStoreDump.HostBlobStoreBlob HostBlob { get; private set; }

		public FormattedString DiagnosticDumpName => "Blob";

		public DumpAggregatorBlob(AggregatorBlob aggregatorBlob, HostBlobStoreDump.HostBlobStoreBlob hostBlob)
			: base(aggregatorBlob)
		{
			HostBlob = hostBlob;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("BlobId", base.BlobId);
			diagnosticDumpTable.AddRow("Size", new ByteSize(base.Data.Length));
			diagnosticDumpTable.AddRow("BSN", base.Bsn);
			diagnosticDumpTable.AddRow("StorageToken", base.StorageToken);
			diagnosticDumpTable.AddRow("Type", base.Properties.Type);
			diagnosticDumpTable.AddRow("StoreInRoot", base.Properties.StoreInRoot);
			diagnosticDumpTable.AddRow("WriteCorrelationId", base.WriteCorrelationId);
			diagnosticDumpTable.AddRow("FromMultiSessionUpdate", base.FromMultiSessionUpdate);
			diagnosticDumpTable.AddRow("Tag", base.Properties.Tag);
			diagnosticDumpTable.AddRow("Contents", DiagnosticObject ?? base.Data);
			return diagnosticDumpTable;
		}
	}

	private class StoreState : IDiagnosticDumpable
	{
		private readonly DictionaryDupeTracking<BlobStore.BlobId, AggregatorBlobInfo> _blobs;

		public IEnumerable<DumpAggregatorBlob> AggregatorBlobs => _blobs.Values.Select((AggregatorBlobInfo x) => x.Blob);

		public int CountOfBlobs => _blobs.Count;

		public ulong StoreBsn { get; private set; }

		public GuidTable GlobalGuidTable { get; private set; }

		public IdCompressionInfo IdCompressionInfo { get; private set; }

		public ImmutableList<SupplementalStoreObject> SupplementalStoreObjects { get; private set; }

		public BlackBox BlackBox { get; private set; }

		public StoreMap StoreMap { get; private set; }

		public FormattedString DiagnosticDumpName => "Transaction State";

		public StoreState(HostBlobStoreDump dump, DumpReport report, bool isMultiSession)
		{
			ulong num = (ulong)(isMultiSession ? 2 : 1);
			StoreBsn = (isMultiSession ? dump.HostBlobStoreIds.MultiSessionStoreBsn : dump.HostBlobStoreIds.StoreBsn);
			IdCompressionInfo idCompressionInfoFromRootBlob = GetIdCompressionInfoFromRootBlob(dump, report, num, !isMultiSession);
			if (idCompressionInfoFromRootBlob != null)
			{
				IdCompressionInfo = idCompressionInfoFromRootBlob;
				GlobalGuidTable = idCompressionInfoFromRootBlob.GuidTable;
			}
			using (new PushGlobalGuidTable(GlobalGuidTable))
			{
				if (dump.TryGetBlob(num, out var blob, includeMultiSession: true))
				{
					AggregatorRootHostBlob aggregatorRootHostBlob = AggregatorRootHostBlob.LoadExistingRoot(blob);
					SupplementalStoreObjects = aggregatorRootHostBlob.SupplementalStoreObjects;
				}
				report.GetObject<BlobAggregatorReportMetrics>().AggregatorBlobsPerHostBlobs = new Values<long, ValuesUnits.Count>();
				if (isMultiSession)
				{
					_blobs = ReadAggregatorBlobs(idCompressionInfoFromRootBlob, dump.GetMultiSessionNonRootHostBlobs(), report.GetObject<BlobAggregatorReportMetrics>().AggregatorBlobsPerHostBlobs);
					DictionaryDupeTracking<BlobStore.BlobId, AggregatorBlobInfo> dictionaryDupeTracking = ReadAggregatorBlobs(idCompressionInfoFromRootBlob, dump.GetNormalNonRootHostBlobs(excludeRoot: true), report.GetObject<BlobAggregatorReportMetrics>().AggregatorBlobsPerHostBlobs);
					foreach (KeyValuePair<BlobStore.BlobId, AggregatorBlobInfo> item in dictionaryDupeTracking)
					{
						if (!_blobs.ContainsKey(item.Key))
						{
							_blobs.Add(item.Key, item.Value);
						}
						_blobs.AddDuplicateValues(item.Key, dictionaryDupeTracking.GetDuplicateValues(item.Key));
					}
				}
				else
				{
					_blobs = ReadAggregatorBlobs(idCompressionInfoFromRootBlob, dump.GetNormalNonRootHostBlobs(excludeRoot: false), report.GetObject<BlobAggregatorReportMetrics>().AggregatorBlobsPerHostBlobs);
				}
				CheckAggregatorBlobs(report);
			}
			if (StoreMap != null)
			{
				HashSet<ulong> hashSet = new HashSet<ulong>(from x in dump.HostBlobs
					select x.HostBlobId into x
					where x >= 100
					select x);
				HashSet<ulong> hashSet2 = new HashSet<ulong>(StoreMap.Blobs);
				if (hashSet.IsProperSupersetOf(hashSet2))
				{
					report.AddIssue("HostBlob store contains extra blobs which should not be present");
				}
				if (hashSet2.IsProperSupersetOf(hashSet))
				{
					report.AddIssue("BlobAggregator StoreMap indicates there are missing host blobs");
				}
				report.AddDiagnosticObject("StoreMap", StoreMap);
			}
		}

		public StoreState()
		{
			StoreBsn = 0uL;
			_blobs = new DictionaryDupeTracking<BlobStore.BlobId, AggregatorBlobInfo>();
		}

		public bool ContainsBlob(BlobStore.BlobId blobId)
		{
			return _blobs.ContainsKey(blobId);
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("BSN", StoreBsn);
			diagnosticDumpTable.AddRow("GlobalGuidTable", GlobalGuidTable);
			diagnosticDumpTable.AddRow("IdCompressionInfo", IdCompressionInfo);
			diagnosticDumpTable.AddRow("SupplementalStoreObjects", SupplementalStoreObjects);
			diagnosticDumpTable.AddRow("BlackBox", BlackBox);
			diagnosticDumpTable.AddRow("StoreMap", StoreMap);
			diagnosticDumpTable.AddRow("Blobs", _blobs.Values);
			return diagnosticDumpTable;
		}

		private static DictionaryDupeTracking<BlobStore.BlobId, AggregatorBlobInfo> ReadAggregatorBlobs(IdCompressionInfo idCompressionInfo, IEnumerable<HostBlobStoreDump.HostBlobStoreBlob> hostBlobs, Values<long, ValuesUnits.Count> aggregatorBlobsPerHostBlobCounts)
		{
			DictionaryDupeTracking<BlobStore.BlobId, AggregatorBlobInfo> dictionaryDupeTracking = new DictionaryDupeTracking<BlobStore.BlobId, AggregatorBlobInfo>();
			BlobCommitType? blobCommitType = null;
			foreach (HostBlobStoreDump.HostBlobStoreBlob hostBlob in hostBlobs)
			{
				if (hostBlob.HostBlobId >= 51 && hostBlob.HostBlobId <= 99)
				{
					continue;
				}
				if (blobCommitType.HasValue && blobCommitType.Value != hostBlob.CommitType)
				{
					throw new ShipAssertFailedException();
				}
				blobCommitType = hostBlob.CommitType;
				HostBlobDiagnosticObject hostBlobDiagnosticObject = (HostBlobDiagnosticObject)(hostBlob.DiagnosticObject = new HostBlobDiagnosticObject(hostBlob, AggregatorHostBlob.LoadExisting(hostBlob, idCompressionInfo)));
				foreach (DumpAggregatorBlob blob in hostBlobDiagnosticObject.Blobs)
				{
					dictionaryDupeTracking.Add(blob.BlobId, new AggregatorBlobInfo(blob, hostBlob));
				}
				aggregatorBlobsPerHostBlobCounts.Add(hostBlobDiagnosticObject.Blobs.Count);
			}
			return dictionaryDupeTracking;
		}

		private void CheckAggregatorBlobs(DumpReport report)
		{
			bool flag = _blobs.Count == 1;
			foreach (AggregatorBlobInfo duplicateValue in _blobs.DuplicateValues)
			{
				report.AddIssue("Aggregator blob {0} has a duplicate BlobId with another aggregator blob", duplicateValue.Blob.BlobId);
			}
			foreach (AggregatorBlobInfo valuesIncludingDuplicate in _blobs.ValuesIncludingDuplicates)
			{
				if (valuesIncludingDuplicate.Blob.BlobId.BinaryId.IsNil)
				{
					report.AddIssue("BlobStore.Blob has a suspicious/invalid ID of {0}", valuesIncludingDuplicate.Blob.BlobId);
				}
				if (valuesIncludingDuplicate.Blob.Bsn >= valuesIncludingDuplicate.ContainingHostBlob.Bsn)
				{
					report.AddIssue("BlobStore.Blob {0} has an invalid BSN {1} which is >= the containing HostBlob's BSN of {2}", valuesIncludingDuplicate.Blob.BlobId, valuesIncludingDuplicate.Blob.Bsn, valuesIncludingDuplicate.ContainingHostBlob.Bsn);
				}
				if (valuesIncludingDuplicate.ContainingHostBlob.ChangeFrequency != BlobChangeFrequency.Unknown && valuesIncludingDuplicate.Blob.Properties.ChangeFrequency != valuesIncludingDuplicate.ContainingHostBlob.ChangeFrequency)
				{
					report.AddIssue("BlobStore.Blob {0} has differing ChangeFrequency to containing HostBlob", valuesIncludingDuplicate.Blob.BlobId);
				}
				if (valuesIncludingDuplicate.Blob.Properties.Tag != valuesIncludingDuplicate.ContainingHostBlob.Tag)
				{
				}
				if (valuesIncludingDuplicate.Blob.Properties.Type > 4)
				{
					report.AddIssue("BlobStore.Blob {0} has invalid type (should be 0 or 1)", valuesIncludingDuplicate.Blob.BlobId);
				}
			}
		}

		private static IdCompressionInfo GetIdCompressionInfoFromRootBlob(HostBlobStoreDump dump, DumpReport report, ulong rootHostBlobId, bool reportIssueIfRootNotFound)
		{
			IdCompressionInfo idCompressionInfo = null;
			if (dump.TryGetBlob(rootHostBlobId, out var blob, includeMultiSession: true))
			{
				idCompressionInfo = AggregatorRootHostBlob.LoadIdCompressionInfo(blob);
				if (idCompressionInfo == null)
				{
					report.AddIssue("Root host blob ({0}) does not contain ID compression info", blob);
				}
			}
			else if (reportIssueIfRootNotFound && dump.HostBlobs.Count > 1)
			{
				report.AddIssue("The root host blob was not found. If additional blobs are found it is unlikely that they will be found healthy or decodable due to missing ID compression info");
			}
			return idCompressionInfo;
		}
	}

	internal class HostBlobDiagnosticObject : IDiagnosticDumpable
	{
		public ulong Frequency { get; set; }

		public ulong Tag { get; set; }

		public ulong TargetSize { get; set; }

		public ulong HostBlobId { get; set; }

		public ulong WriteCorrelationId { get; set; }

		public bool FromMultiSessionUpdate { get; set; }

		public IList<DumpAggregatorBlob> Blobs { get; set; }

		public IdCompressionInfo IdCompressionInfo { get; set; }

		public ImmutableList<SupplementalStoreObject> SupplementalStoreObjects { get; set; }

		public BlackBox BlackBox { get; set; }

		public StoreMap StoreMap { get; set; }

		public FormattedString DiagnosticDumpName => "Blobs";

		public HostBlobDiagnosticObject(HostBlobStoreDump.HostBlobStoreBlob hostBlob, AggregatorHostBlob aggregatorHostBlob)
		{
			Frequency = (ulong)aggregatorHostBlob.ChangeFrequency;
			Tag = (ulong)aggregatorHostBlob.Tag;
			TargetSize = aggregatorHostBlob.TargetSize;
			HostBlobId = aggregatorHostBlob.HostBlobId;
			WriteCorrelationId = aggregatorHostBlob.WriteCorrelationId;
			FromMultiSessionUpdate = aggregatorHostBlob.FromMultiSessionUpdate;
			AggregatorRootHostBlob aggregatorRootHostBlob = aggregatorHostBlob as AggregatorRootHostBlob;
			if (aggregatorRootHostBlob != null)
			{
				IdCompressionInfo = aggregatorRootHostBlob.IdCompressionInfo;
				SupplementalStoreObjects = aggregatorRootHostBlob.SupplementalStoreObjects;
				BlackBox = aggregatorRootHostBlob.BlackBox;
				StoreMap = aggregatorRootHostBlob.StoreMap;
			}
			if (hostBlob.CommitType == BlobCommitType.MultiSessionUpdateBlob)
			{
				Blobs = new List<DumpAggregatorBlob>(aggregatorHostBlob.Blobs.Select((AggregatorBlob x) => new DumpAggregatorBlob(x, hostBlob)));
				if (aggregatorRootHostBlob != null)
				{
					Blobs.AddRange(from x in ((IEnumerable<AggregatorHostBlob>)aggregatorRootHostBlob.Embedded).SelectMany((AggregatorHostBlob x) => x.Blobs)
						select new DumpAggregatorBlob(x, hostBlob));
				}
				return;
			}
			Blobs = new List<DumpAggregatorBlob>(aggregatorHostBlob.Blobs.Select((AggregatorBlob x) => new DumpAggregatorBlob(x, hostBlob)));
			if (aggregatorRootHostBlob != null)
			{
				Blobs.AddRange(from x in ((IEnumerable<AggregatorHostBlob>)aggregatorRootHostBlob.Embedded).SelectMany((AggregatorHostBlob x) => x.Blobs)
					select new DumpAggregatorBlob(x, hostBlob));
			}
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
			diagnosticDumpTable2.AddRow("Frequency", Frequency);
			diagnosticDumpTable2.AddRow("Tag", Tag);
			diagnosticDumpTable2.AddRow("TargetSize", TargetSize);
			diagnosticDumpTable2.AddRow("HostBlobId", HostBlobId);
			diagnosticDumpTable2.AddRow("WriteCorrelationId", WriteCorrelationId);
			diagnosticDumpTable2.AddRow("FromMultiSessionUpdate", FromMultiSessionUpdate);
			diagnosticDumpTable.AddRow("Blob Properties", diagnosticDumpTable2);
			diagnosticDumpTable.AddRow("Id Compression Info", IdCompressionInfo);
			diagnosticDumpTable.AddRow("Supplemental Store Objects", SupplementalStoreObjects);
			diagnosticDumpTable.AddRow("Black Box", BlackBox);
			diagnosticDumpTable.AddRow("Store Map", StoreMap);
			diagnosticDumpTable.AddRow("# Aggregator Blobs", Blobs.Count);
			List<BlobStore.Blob> list = new List<BlobStore.Blob>(Blobs);
			list.Sort((BlobStore.Blob blob1, BlobStore.Blob blob2) => blob1.BlobId.CompareTo(blob2.BlobId));
			diagnosticDumpTable.AddRow("Aggregator Blobs", list);
			return diagnosticDumpTable;
		}
	}

	private class AggregatorBlobInfo : IDiagnosticDumpable
	{
		public DumpAggregatorBlob Blob { get; private set; }

		public HostBlobStoreDump.HostBlobStoreBlob ContainingHostBlob { get; private set; }

		public FormattedString DiagnosticDumpName => "Blob";

		public AggregatorBlobInfo(DumpAggregatorBlob blob, HostBlobStoreDump.HostBlobStoreBlob containingHostBlob)
		{
			Blob = blob;
			ContainingHostBlob = containingHostBlob;
		}

		public object ToDiagnosticDump()
		{
			return Blob.ToDiagnosticDump();
		}
	}

	private readonly StoreState _normal;

	private readonly StoreState _multiSession;

	private readonly DumpReport _report;

	public FormattedString DiagnosticDumpName => "Blob Aggregator";

	public bool HasMultiSessionState => _multiSession != null;

	public BlobAggregatorDump(HostBlobStoreDump dump)
	{
		_report = new DumpReport("BlobAggregator");
		_report.AddDiagnosticObject("Metrics", new BlobAggregatorReportMetrics());
		_report.MarkChecked();
		try
		{
			_normal = new StoreState(dump, _report, isMultiSession: false);
			_report.GetObject<BlobAggregatorReportMetrics>().AggregatorBlobCount = _normal.CountOfBlobs;
			_report.GetObject<BlobAggregatorReportMetrics>().AggregatorBlobSizes = Values<long, ValuesUnits.Bytes>.Create(_normal.AggregatorBlobs, (DumpAggregatorBlob x) => x.Data.Length);
			_report.GetObject<BlobAggregatorReportMetrics>().GuidTableSize = ((_normal.GlobalGuidTable != null) ? _normal.GlobalGuidTable.Count : 0);
		}
		catch (Exception exception)
		{
			_report.AddIssue("Analyzing normal state failed", exception);
			_normal = null;
		}
		if (!dump.HasMultiSessionState)
		{
			return;
		}
		try
		{
			_multiSession = new StoreState(dump, _report, isMultiSession: true);
			if (_normal != null && _normal.GlobalGuidTable != null && _multiSession.GlobalGuidTable != null && !_multiSession.GlobalGuidTable.IsSuperSetOf(_normal.GlobalGuidTable))
			{
				_report.AddIssue("Multi-session GuidTable is not a superset of the committed GuidTable. It is unlikely that compressed ids will decompress correctly");
			}
			_report.GetObject<BlobAggregatorReportMetrics>().AggregatorMultiSessionBlobCount = _multiSession.CountOfBlobs;
			_report.GetObject<BlobAggregatorReportMetrics>().AggregatorMultiSessionBlobSizes = Values<long, ValuesUnits.Bytes>.Create(_multiSession.AggregatorBlobs, (DumpAggregatorBlob x) => x.Data.Length);
			_report.GetObject<BlobAggregatorReportMetrics>().MultiSessionGuidTableSize = ((_multiSession.GlobalGuidTable != null) ? _multiSession.GlobalGuidTable.Count : 0);
		}
		catch (Exception exception2)
		{
			_report.AddIssue("Analyzing multi-session state failed.", exception2);
			_multiSession = new StoreState();
		}
	}

	public object ToDiagnosticDump()
	{
		if (_multiSession == null)
		{
			return _normal.ToDiagnosticDump();
		}
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Normal", _normal);
		diagnosticDumpTable.AddRow("Multi-session", _multiSession);
		return diagnosticDumpTable;
	}

	public override DumpReport GetReport(Progress progress)
	{
		return _report;
	}

	public IEnumerable<DumpAggregatorBlob> GetBlobs(TransactionContext transactionContext)
	{
		return transactionContext switch
		{
			TransactionContext.Normal => _normal.AggregatorBlobs, 
			TransactionContext.MultiSession => _multiSession.AggregatorBlobs.Concat(_normal.AggregatorBlobs.Where((DumpAggregatorBlob x) => !_multiSession.ContainsBlob(x.BlobId))), 
			_ => throw new ArgumentException(), 
		};
	}

	public GuidTable GetGlobalGuidTable(TransactionContext transactionContext)
	{
		return transactionContext switch
		{
			TransactionContext.Normal => _normal.GlobalGuidTable, 
			TransactionContext.MultiSession => _multiSession.GlobalGuidTable ?? _normal.GlobalGuidTable, 
			_ => throw new ArgumentException(), 
		};
	}

	public IdCompressionInfo GetIdCompressionInfo(TransactionContext transactionContext)
	{
		return transactionContext switch
		{
			TransactionContext.Normal => _normal.IdCompressionInfo, 
			TransactionContext.MultiSession => _multiSession.IdCompressionInfo ?? _normal.IdCompressionInfo, 
			_ => throw new ArgumentException(), 
		};
	}

	public ImmutableList<SupplementalStoreObject> GetSupplementalStoreObjects(TransactionContext transactionContext)
	{
		return (ImmutableList<SupplementalStoreObject>)(transactionContext switch
		{
			TransactionContext.Normal => _normal.SupplementalStoreObjects, 
			TransactionContext.MultiSession => _multiSession.SupplementalStoreObjects ?? _normal.SupplementalStoreObjects, 
			_ => throw new ArgumentException(), 
		});
	}

	public ulong GetStoreBsn(TransactionContext transactionContext)
	{
		return transactionContext switch
		{
			TransactionContext.Normal => _normal.StoreBsn, 
			TransactionContext.MultiSession => _multiSession.StoreBsn, 
			_ => throw new ArgumentException(), 
		};
	}
}
