using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal abstract class ODataReaderCoreAsync : ODataReaderCore
{
	protected ODataReaderCoreAsync(ODataInputContext inputContext, bool readingResourceSet, bool readingDelta, IODataReaderWriterListener listener)
		: base(inputContext, readingResourceSet, readingDelta, listener)
	{
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtStartImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtResourceSetStartImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtResourceSetEndImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtResourceStartImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtResourceEndImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtNestedResourceInfoStartImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtNestedResourceInfoEndImplementationAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected abstract Task<bool> ReadAtEntityReferenceLinkAsync();

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAsynchronously()
	{
		Task<bool> antecedentTask;
		switch (State)
		{
		case ODataReaderState.Start:
			antecedentTask = ReadAtStartImplementationAsync();
			break;
		case ODataReaderState.ResourceSetStart:
			antecedentTask = ReadAtResourceSetStartImplementationAsync();
			break;
		case ODataReaderState.ResourceSetEnd:
			antecedentTask = ReadAtResourceSetEndImplementationAsync();
			break;
		case ODataReaderState.ResourceStart:
			antecedentTask = TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				IncreaseResourceDepth();
			}).FollowOnSuccessWithTask((Task t) => ReadAtResourceStartImplementationAsync());
			break;
		case ODataReaderState.ResourceEnd:
			antecedentTask = TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				DecreaseResourceDepth();
			}).FollowOnSuccessWithTask((Task t) => ReadAtResourceEndImplementationAsync());
			break;
		case ODataReaderState.NestedResourceInfoStart:
			antecedentTask = ReadAtNestedResourceInfoStartImplementationAsync();
			break;
		case ODataReaderState.NestedResourceInfoEnd:
			antecedentTask = ReadAtNestedResourceInfoEndImplementationAsync();
			break;
		case ODataReaderState.EntityReferenceLink:
			antecedentTask = ReadAtEntityReferenceLinkAsync();
			break;
		case ODataReaderState.Exception:
		case ODataReaderState.Completed:
			antecedentTask = TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.ODataReaderCore_NoReadCallsAllowed(State)));
			break;
		default:
			antecedentTask = TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataReaderCoreAsync_ReadAsynchronously)));
			break;
		}
		return antecedentTask.FollowOnSuccessWith((Task<bool> t) => t.Result);
	}
}
