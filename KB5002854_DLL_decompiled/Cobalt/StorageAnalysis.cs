using Cobalt.StreamStorage;

namespace Cobalt;

public class StorageAnalysis : IDiagnosticDumpable
{
	public ScopePath ScopePath { get; private set; }

	public HostBlobStoreDump Dump { get; private set; }

	public DumpAnalysis DumpAnalysis { get; private set; }

	public virtual bool IsHealthy => DumpAnalysis.IsHealthy;

	public FormattedString DiagnosticDumpName => "StorageAnalysis";

	public StorageAnalysis(ScopePath scopePath, HostBlobStoreDump dump, DumpAnalysis dumpAnalysis)
	{
		ScopePath = scopePath;
		Dump = dump;
		DumpAnalysis = dumpAnalysis;
	}

	public override string ToString()
	{
		return this.ToDiagnosticDumpString();
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("ScopePath", ScopePath);
		diagnosticDumpTable.AddRow("Analysis", DumpAnalysis);
		OnAddToDiagnosticDump(diagnosticDumpTable);
		diagnosticDumpTable.AddRow("Dump", Dump);
		return diagnosticDumpTable;
	}

	protected virtual void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
	}
}
