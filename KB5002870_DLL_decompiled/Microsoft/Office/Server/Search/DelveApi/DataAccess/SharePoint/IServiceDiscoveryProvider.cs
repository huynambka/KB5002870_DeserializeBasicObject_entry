using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal interface IServiceDiscoveryProvider
{
	Task<Dictionary<string, ServiceDiscoveryProvider.ServiceEndpoint>> GetServiceEndpoints();
}
