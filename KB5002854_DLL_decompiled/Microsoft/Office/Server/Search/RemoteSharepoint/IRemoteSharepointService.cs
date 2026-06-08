using System.ServiceModel;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.RemoteSharepoint;

[ServiceContract]
public interface IRemoteSharepointService
{
	IQueryPipelineService QueryPipelineService { get; }
}
