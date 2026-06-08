namespace Microsoft.Office.Access.Server;

internal interface ISimplePerfCounterAdapter
{
	void Set(PerfCounter.PerfCounterId id, long value);

	void Add(PerfCounter.PerfCounterId id, long value);
}
