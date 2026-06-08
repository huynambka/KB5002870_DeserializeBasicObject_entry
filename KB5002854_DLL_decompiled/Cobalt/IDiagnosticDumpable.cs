namespace Cobalt;

public interface IDiagnosticDumpable
{
	FormattedString DiagnosticDumpName { get; }

	object ToDiagnosticDump();
}
