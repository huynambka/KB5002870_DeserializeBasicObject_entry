using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace Microsoft.OData;

public abstract class ODataParameterReader
{
	public abstract ODataParameterReaderState State { get; }

	public abstract string Name { get; }

	public abstract object Value { get; }

	public abstract ODataReader CreateResourceReader();

	public abstract ODataReader CreateResourceSetReader();

	public abstract ODataCollectionReader CreateCollectionReader();

	public abstract bool Read();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	public abstract Task<bool> ReadAsync();
}
