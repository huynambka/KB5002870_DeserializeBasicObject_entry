namespace Microsoft.Office.Access.Services.Host;

internal interface ISimplePerfCounterAdapter
{
	void Set(PerfCounter.PerfCounterId id, long value);

	void Add(PerfCounter.PerfCounterId id, long value);
}
