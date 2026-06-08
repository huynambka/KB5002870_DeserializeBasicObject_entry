using System;

namespace AbsBlobStore;

public abstract class Metrics : ICloneable
{
	public abstract string DisplayName { get; }

	public abstract string ShortDisplayName { get; }

	public string DiagnosticDumpName => "Metrics";

	public abstract void MergeFrom(Metrics metrics);

	public abstract void Subtract(Metrics metrics);

	public abstract Metrics CloneMetrics();

	public void WriteToLog(Log.Tag tag, Log.Level level)
	{
		if (Log.IsEnabled(tag, level))
		{
			Log.WriteTag(9193440u, tag, level, ToString());
		}
	}

	public override string ToString()
	{
		SingleLineStringDiagnosticDumpWriter singleLineStringDiagnosticDumpWriter = new SingleLineStringDiagnosticDumpWriter();
		singleLineStringDiagnosticDumpWriter.WriteObject(DiagnosticDumpName, ToDiagnosticDump());
		return singleLineStringDiagnosticDumpWriter.ToString();
	}

	public object Clone()
	{
		return CloneMetrics();
	}

	public abstract object ToDiagnosticDump();
}
