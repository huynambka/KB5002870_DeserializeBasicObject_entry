namespace Microsoft.Office.Server.Search.Query.Throttling;

internal interface IQueryThrottlingMonitor
{
	double GetValue();

	int NumValues();

	void Cleanup();
}
