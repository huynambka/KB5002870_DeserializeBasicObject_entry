using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Utils.Azure;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;

internal interface IAzurePushApiClient
{
	IEnumerable<Request> Read(int maxRequests);

	IEnumerable<Request> Read(int maxRequests, IDictionary<string, object> parameters);

	void Write(IAzureRequest reply);

	void Write(IList<IAzureRequest> replies);
}
