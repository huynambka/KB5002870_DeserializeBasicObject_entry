namespace Microsoft.Office.CompliancePolicy.Monitor;

public abstract class PerfCounterProvider
{
	protected string CategoryName { get; private set; }

	public PerfCounterProvider(string categoryName)
	{
		ArgumentValidator.ThrowIfNullOrEmpty("categoryName", categoryName);
		CategoryName = categoryName;
	}

	public PerfCounterProvider()
	{
	}

	public abstract long GetValue(string counterName);

	public abstract void Increment(string counterName);

	public abstract void Increment(string counterName, string baseCounterName);

	public abstract void IncrementBy(string counterName, long incrementValue);

	public abstract void IncrementBy(string counterName, long incrementValue, string baseCounterName);
}
