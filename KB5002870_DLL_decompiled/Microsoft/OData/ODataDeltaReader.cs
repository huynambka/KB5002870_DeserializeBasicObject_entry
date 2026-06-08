using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace Microsoft.OData;

public abstract class ODataDeltaReader
{
	public abstract ODataDeltaReaderState State { get; }

	public abstract ODataReaderState SubState { get; }

	public abstract ODataItem Item { get; }

	public abstract bool Read();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	public abstract Task<bool> ReadAsync();
}
