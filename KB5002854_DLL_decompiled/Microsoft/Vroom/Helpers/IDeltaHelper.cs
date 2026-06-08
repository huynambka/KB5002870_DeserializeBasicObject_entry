using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal interface IDeltaHelper
{
	SkySyncResult ExecuteSync(ISPList list, string token, int maxItemCount, bool emitPermissions);

	string GetCurrentToken(ISPList list, bool emitPermissions);

	string GetTombstoneToken(ISPList list, int maxItemCount, bool emitPermissions);
}
