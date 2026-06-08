using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace Microsoft.OData;

public abstract class ODataCollectionReader
{
	public abstract ODataCollectionReaderState State { get; }

	public abstract object Item { get; }

	public abstract bool Read();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	public abstract Task<bool> ReadAsync();
}
