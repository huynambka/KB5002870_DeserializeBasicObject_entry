namespace Microsoft.BusinessData.Runtime;

public interface IBatchingTerminationFilter : IOutputFilter, IFilter
{
	bool IsTerminated { get; }
}
