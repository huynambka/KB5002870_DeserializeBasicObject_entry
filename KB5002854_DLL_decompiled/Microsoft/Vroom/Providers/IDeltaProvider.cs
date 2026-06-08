using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal interface IDeltaProvider
{
	SkySyncResult ExecuteSync(ISPList list, string token, int maxItemCount);
}
