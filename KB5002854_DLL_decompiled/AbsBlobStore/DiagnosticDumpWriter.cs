namespace AbsBlobStore;

public abstract class DiagnosticDumpWriter
{
	public abstract void WriteObject(string name, object obj);
}
