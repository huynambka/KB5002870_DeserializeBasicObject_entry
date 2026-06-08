using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal interface IAadGraphQueryExecutor
{
	Task<AadGraphUser> GetUserProfileAsync(CancellationToken cancellationToken);
}
