using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal abstract class ODataParameterReaderCoreAsync : ODataParameterReaderCore
{
	protected ODataParameterReaderCoreAsync(ODataInputContext inputContext, IEdmOperation operation)
		: base(inputContext, operation)
	{
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtStartImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadNextParameterImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<ODataReader> CreateResourceReaderAsync(IEdmStructuredType expectedResourceType);

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<ODataReader> CreateResourceSetReaderAsync(IEdmStructuredType expectedResourceType);

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference);

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAsynchronously()
	{
		switch (State)
		{
		case ODataParameterReaderState.Start:
			return ReadAtStartImplementationAsync();
		case ODataParameterReaderState.Value:
		case ODataParameterReaderState.Collection:
		case ODataParameterReaderState.Resource:
		case ODataParameterReaderState.ResourceSet:
			OnParameterCompleted();
			return ReadNextParameterImplementationAsync();
		case ODataParameterReaderState.Exception:
		case ODataParameterReaderState.Completed:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCoreAsync_ReadAsynchronously));
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCoreAsync_ReadAsynchronously));
		}
	}
}
