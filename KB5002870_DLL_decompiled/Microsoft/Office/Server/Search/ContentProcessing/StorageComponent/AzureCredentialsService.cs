using System.Net;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.ContentPush;

namespace Microsoft.Office.Server.Search.ContentProcessing.StorageComponent;

internal class AzureCredentialsService : IAzureCredentialsService
{
	public ICredentials GetCredentials(string serviceTenant)
	{
		ULS.SendTraceTag(6919301u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Service tenant: {0}", new object[1] { serviceTenant });
		if (string.IsNullOrEmpty(serviceTenant))
		{
			return null;
		}
		return SearchContentServiceClientHelper.GetCredentials(null, serviceTenant);
	}
}
