using System.Threading.Tasks;

namespace Microsoft.OData;

internal interface IODataBatchOperationListener
{
	void BatchOperationContentStreamRequested();

	Task BatchOperationContentStreamRequestedAsync();

	void BatchOperationContentStreamDisposed();
}
