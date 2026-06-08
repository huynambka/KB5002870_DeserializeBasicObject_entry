using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal abstract class ODataCollectionReaderCoreAsync : ODataCollectionReaderCore
{
	protected ODataCollectionReaderCoreAsync(ODataInputContext inputContext, IEdmTypeReference expectedItemTypeReference, IODataReaderWriterListener listener)
		: base(inputContext, expectedItemTypeReference, listener)
	{
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtStartImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtCollectionStartImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtValueImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtCollectionEndImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAsynchronously()
	{
		switch (State)
		{
		case ODataCollectionReaderState.Start:
			return ReadAtStartImplementationAsync();
		case ODataCollectionReaderState.CollectionStart:
			return ReadAtCollectionStartImplementationAsync();
		case ODataCollectionReaderState.Value:
			return ReadAtValueImplementationAsync();
		case ODataCollectionReaderState.CollectionEnd:
			return ReadAtCollectionEndImplementationAsync();
		case ODataCollectionReaderState.Exception:
		case ODataCollectionReaderState.Completed:
			return TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionReaderCoreAsync_ReadAsynchronously)));
		default:
			return TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionReaderCoreAsync_ReadAsynchronously)));
		}
	}
}
