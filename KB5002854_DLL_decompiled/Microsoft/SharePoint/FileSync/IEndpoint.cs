using System.IO;

namespace Microsoft.SharePoint.FileSync;

internal interface IEndpoint
{
	EndpointType EndpointType { get; }

	Stream ProcessRequest(SyncRequestContext requestContext);
}
