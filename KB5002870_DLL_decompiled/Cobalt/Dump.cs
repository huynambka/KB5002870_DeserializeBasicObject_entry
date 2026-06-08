using Cobalt.ProgressReporting;

namespace Cobalt;

public abstract class Dump
{
	public string Description { get; set; }

	public abstract DumpReport GetReport(Progress progress);
}
