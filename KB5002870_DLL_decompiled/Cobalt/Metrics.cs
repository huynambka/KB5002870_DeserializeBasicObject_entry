using System;

namespace Cobalt;

public abstract class Metrics : ICloneable, IDiagnosticDumpable
{
	public abstract string DisplayName { get; }

	public virtual FormattedString DiagnosticDumpName => DisplayName;

	public void WriteToLog(ComponentId tag, Log.Level level)
	{
		if (Log.IsEnabled(tag, level))
		{
			Log.WriteTag(23621658u, tag, level, ToString());
		}
	}

	public override string ToString()
	{
		SingleLineStringDiagnosticDumpWriter singleLineStringDiagnosticDumpWriter = new SingleLineStringDiagnosticDumpWriter();
		singleLineStringDiagnosticDumpWriter.WriteObject(DiagnosticDumpName, ToDiagnosticDump());
		return singleLineStringDiagnosticDumpWriter.ToString();
	}

	public abstract object Clone();

	public abstract object ToDiagnosticDump();
}
