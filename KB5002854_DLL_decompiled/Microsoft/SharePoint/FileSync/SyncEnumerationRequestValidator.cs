namespace Microsoft.SharePoint.FileSync;

internal class SyncEnumerationRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		if (!IsSyncRequest())
		{
			throw new ClientSyncBadRequestException(base.ErrorMessage);
		}
		return true;
	}
}
