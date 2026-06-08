using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.Base.Collections;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class DumpAnalysis
{
	public class AnalysisForTransactionContext : IDiagnosticDumpable
	{
		private readonly List<DumpReport> _dumpReports;

		public TransactionContext TransactionContext { get; private set; }

		public bool IsHealthy => _dumpReports.All((DumpReport x) => x.Health != DumpHealth.NotHealthy);

		public HostBlobStoreDump HostBlobStoreDump { get; private set; }

		public BlobAggregatorDump BlobAggregatorDump { get; private set; }

		public BxStoreDump BxStoreDump { get; private set; }

		public CellDataElementGraphStoreDump CellDataElementGraphStoreDump { get; private set; }

		public StreamGraphStoreDump StreamGraphStoreDump { get; private set; }

		public DataElementGraphDump DataElementGraphDump { get; private set; }

		public CellDataElementGraphDump CellDataElementGraphDump { get; private set; }

		public CellGraphDump CellGraphDump { get; private set; }

		public GenericFdaDump GenericFdaDump { get; private set; }

		public StreamGraphDump StreamGraphDump { get; private set; }

		public StreamDump StreamDump { get; private set; }

		public DataElementGraphStore DataElementGraphStore { get; private set; }

		public StoreAsDataElements StoreAsDataElements
		{
			get
			{
				if (DataElementGraphDump == null)
				{
					return null;
				}
				return DataElementGraphDump.StoreAsDataElements;
			}
		}

		public IList<DumpReport> DumpReports => _dumpReports.AsReadOnly();

		public FormattedString DiagnosticDumpName => "Analysis";

		public AnalysisForTransactionContext(TransactionContext transactionContext, HostBlobStoreDump hostBlobStoreDump, Progress progress, DumpAnalysisConfig dumpAnalysisConfig)
		{
			using (progress = Progress.Ensure(progress, "Analyzing dump"))
			{
				TransactionContext = transactionContext;
				HostBlobStoreDump = hostBlobStoreDump;
				_dumpReports = new List<DumpReport>();
				_dumpReports.Add(HostBlobStoreDump.GetReport(Progress.Nil));
				using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(25), "Analyzing blob aggregator"))
				{
					BlobAggregatorDump = new BlobAggregatorDump(HostBlobStoreDump);
					_dumpReports.Add(BlobAggregatorDump.GetReport(progress2));
				}
				using (Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(25), "Analyzing BxStore"))
				{
					BxStoreDump = new BxStoreDump(BlobAggregatorDump, transactionContext);
					_dumpReports.Add(BxStoreDump.GetReport(progress3));
				}
				using (Progress progress4 = progress.CreateChildProgress(new PercentageWorkValue(25), "Analyzing data element graph store"))
				{
					if (CellDataElementGraphStoreDump.IsDataElementGraphStore(BxStoreDump))
					{
						CellDataElementGraphStoreDump = new CellDataElementGraphStoreDump(BxStoreDump);
						DataElementGraphStore = CellDataElementGraphStoreDump.Store;
						_dumpReports.Add(CellDataElementGraphStoreDump.GetReport(progress4));
					}
					else if (StreamGraphStoreDump.IsStreamGraphStore(BxStoreDump))
					{
						StreamGraphStoreDump = new StreamGraphStoreDump(BxStoreDump);
						DataElementGraphStore = StreamGraphStoreDump.DataElementGraphStore;
						_dumpReports.Add(StreamGraphStoreDump.GetReport(progress4));
					}
				}
				using Progress progress5 = progress.CreateChildProgress(new PercentageWorkValue(25), "Analyzing data elements");
				AnalyzeDataElements(progress5, dumpAnalysisConfig);
			}
		}

		public AnalysisForTransactionContext(TransactionContext transactionContext, DataElementsDump dataElementsDump, Progress progress, DumpAnalysisConfig dumpAnalysisConfig)
		{
			TransactionContext = transactionContext;
			_dumpReports = new List<DumpReport>();
			_dumpReports.Add(dataElementsDump.GetReport(Progress.Nil));
			DataElementGraphStore = new DataElementGraphStoreFromDataElements(dataElementsDump.StoreAsDataElements);
			AnalyzeDataElements(progress, dumpAnalysisConfig);
		}

		private void AnalyzeDataElements(Progress progress, DumpAnalysisConfig dumpAnalysisConfig)
		{
			if (DataElementGraphStore == null)
			{
				return;
			}
			using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(25), "Analyzing data element graph"))
			{
				DataElementGraphDump = new DataElementGraphDump(DataElementGraphStore);
				_dumpReports.Add(DataElementGraphDump.GetReport(progress2));
			}
			if (CellDataElementGraphDump.IsCellDataElementGraph(DataElementGraphDump.DataElementGraph))
			{
				using Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(25), "Analyzing cell graph");
				using (Progress progress4 = progress3.CreateChildProgress(new CustomWorkValue(4L, 1L)))
				{
					CellDataElementGraphDump = new CellDataElementGraphDump(DataElementGraphStore);
					_dumpReports.Add(CellDataElementGraphDump.GetReport(progress4));
				}
				using (Progress progress5 = progress3.CreateChildProgress(new CustomWorkValue(4L, 1L)))
				{
					CellGraphDump = new CellGraphDump(CellDataElementGraphDump.CellDataElementGraph);
					_dumpReports.Add(CellGraphDump.GetReport(progress5));
				}
				if (GenericFdaDump.IsGenericFda(CellGraphDump.CellGraph))
				{
					using (Progress progress6 = progress3.CreateChildProgress(new CustomWorkValue(4L, 1L)))
					{
						GenericFdaDump = new GenericFdaDump(CellDataElementGraphDump.CellDataElementGraph);
						_dumpReports.Add(GenericFdaDump.GetReport(progress6));
					}
					using Progress progress7 = progress3.CreateChildProgress(new CustomWorkValue(4L, 1L));
					StreamDump = new StreamDump(GenericFdaDump.GenericFda, dumpAnalysisConfig);
					_dumpReports.Add(StreamDump.GetReport(progress7));
				}
			}
			if (StreamGraphDump.IsStreamGraph(DataElementGraphStore))
			{
				using (Progress progress8 = progress.CreateChildProgress(new PercentageWorkValue(25), "Analyzing stream graph"))
				{
					StreamGraphDump = new StreamGraphDump(DataElementGraphStore);
					_dumpReports.Add(StreamGraphDump.GetReport(progress8));
					StreamDump = new StreamDump(StreamGraphDump.StreamGraph, dumpAnalysisConfig);
					_dumpReports.Add(StreamDump.GetReport(progress8));
				}
			}
		}

		public IList<Dump> GetDumps()
		{
			return new Dump[11]
			{
				HostBlobStoreDump, BlobAggregatorDump, BxStoreDump, CellDataElementGraphStoreDump, StreamGraphStoreDump, DataElementGraphDump, CellDataElementGraphDump, CellGraphDump, GenericFdaDump, StreamGraphDump,
				StreamDump
			}.WhereNotNull().ToArray();
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("IsHealthy?", IsHealthy);
			diagnosticDumpTable.AddRow("Store Type", (StreamGraphStoreDump != null) ? "Antler" : "Legacy CellStorage");
			foreach (DumpReport dumpReport in _dumpReports)
			{
				diagnosticDumpTable.AddRow(dumpReport.DiagnosticDumpName, dumpReport);
			}
			return diagnosticDumpTable;
		}
	}

	public string Description { get; set; }

	public bool IsHealthy
	{
		get
		{
			if (Normal == null || Normal.IsHealthy)
			{
				if (MultiSession != null)
				{
					return MultiSession.IsHealthy;
				}
				return true;
			}
			return false;
		}
	}

	public HostBlobStoreDump HostBlobStoreDump { get; private set; }

	public DataElementsDump DataElementsDump { get; private set; }

	public DataElementGraphDump DataElementGraphDump { get; private set; }

	public AnalysisForTransactionContext Normal { get; private set; }

	public AnalysisForTransactionContext MultiSession { get; private set; }

	public CoreDump MostDetailedDump
	{
		get
		{
			if (HostBlobStoreDump != null)
			{
				return HostBlobStoreDump;
			}
			if (DataElementsDump != null)
			{
				return DataElementsDump;
			}
			return null;
		}
	}

	public static DumpAnalysis Create(CoreDump dump, Progress progress = null, DumpAnalysisConfig dumpAnalysisConfig = DumpAnalysisConfig.AnalyzeZip)
	{
		if (dump is HostBlobStoreDump hostBlobStoreDump)
		{
			return Create(hostBlobStoreDump, progress, dumpAnalysisConfig);
		}
		if (dump is DataElementsDump dataElementsDump)
		{
			return Create(dataElementsDump, progress, dumpAnalysisConfig);
		}
		throw new NotSupportedException("Dump type is not supported for analysis");
	}

	public static Task<DumpAnalysis> CreateAsync(CoreDump dump, Progress progress = null, DumpAnalysisConfig dumpAnalysisConfig = DumpAnalysisConfig.AnalyzeZip)
	{
		return Task.Run(() => Create(dump, progress, dumpAnalysisConfig));
	}

	public static DumpAnalysis Create(HostBlobStoreDump hostBlobStoreDump, Progress progress = null, DumpAnalysisConfig dumpAnalysisConfig = DumpAnalysisConfig.AnalyzeZip)
	{
		using (progress = Progress.Ensure(progress, "Analyzing dump"))
		{
			DumpAnalysis dumpAnalysis = new DumpAnalysis();
			dumpAnalysis.HostBlobStoreDump = hostBlobStoreDump;
			using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(hostBlobStoreDump.HasMultiSessionState ? 50 : 100), "Analyzing normal state"))
			{
				dumpAnalysis.Normal = new AnalysisForTransactionContext(TransactionContext.Normal, hostBlobStoreDump, progress2, dumpAnalysisConfig);
			}
			if (hostBlobStoreDump.HasMultiSessionState)
			{
				using Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(50), "Analyzing multi-session state");
				dumpAnalysis.MultiSession = new AnalysisForTransactionContext(TransactionContext.MultiSession, hostBlobStoreDump, progress3, dumpAnalysisConfig);
			}
			return dumpAnalysis;
		}
	}

	public static DumpAnalysis Create(DataElementsDump dataElementsDump, Progress progress = null, DumpAnalysisConfig dumpAnalysisConfig = DumpAnalysisConfig.AnalyzeZip)
	{
		using (progress = Progress.Ensure(progress, "Analyzing dump"))
		{
			DumpAnalysis dumpAnalysis = new DumpAnalysis();
			dumpAnalysis.DataElementsDump = dataElementsDump;
			using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(100), "Analyzing normal state"))
			{
				dumpAnalysis.Normal = new AnalysisForTransactionContext(TransactionContext.Normal, dataElementsDump, progress2, dumpAnalysisConfig);
			}
			return dumpAnalysis;
		}
	}

	public static DumpAnalysis Create(HostBlobStore hostBlobStore, Progress progress = null, DumpAnalysisConfig dumpAnalysisConfig = DumpAnalysisConfig.AnalyzeZip)
	{
		HostBlobStoreDump hostBlobStoreDump = new HostBlobStoreDump(hostBlobStore);
		return Create(hostBlobStoreDump, progress, dumpAnalysisConfig);
	}

	public static bool IsStoreHealthy(HostBlobStore hostBlobStore, Progress progress = null, DumpAnalysisConfig dumpAnalysisConfig = DumpAnalysisConfig.AnalyzeZip)
	{
		return Create(hostBlobStore, progress, dumpAnalysisConfig).IsHealthy;
	}
}
