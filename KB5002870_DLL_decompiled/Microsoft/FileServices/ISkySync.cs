using Microsoft.FileServices.StsomWrappers;

namespace Microsoft.FileServices;

internal interface ISkySync
{
	SkySyncResult ExecuteSync(ISPListWrapper listWrapper, string token, int maxItemCount, bool emitPermissions);

	string GetCurrentToken(ISPListWrapper listWrapper, bool emitPermissions);

	string GetTombstoneToken(ISPListWrapper listWrapper, int maxItemCount, bool emitPermissions);
}
