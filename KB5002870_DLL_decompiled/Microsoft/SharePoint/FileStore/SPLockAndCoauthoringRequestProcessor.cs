using Cobalt;

namespace Microsoft.SharePoint.FileStore;

internal class SPLockAndCoauthoringRequestProcessor : LockAndCoauthoringRequestProcessor
{
	public SPLockAndCoauthoringRequestProcessor(HostFile hostFile)
		: base(hostFile)
	{
	}

	public override bool HandlesRequest(Request request)
	{
		if (request.PartitionId == FilePartitionId.O14EditorsTable && (request is QueryChangesRequest || request is PutChangesRequest))
		{
			return true;
		}
		if (request.RequestCategory == RequestCategory.Coauth || request.RequestCategory == RequestCategory.CoauthExtensions || request.RequestCategory == RequestCategory.EditorsTable)
		{
			return true;
		}
		return false;
	}
}
