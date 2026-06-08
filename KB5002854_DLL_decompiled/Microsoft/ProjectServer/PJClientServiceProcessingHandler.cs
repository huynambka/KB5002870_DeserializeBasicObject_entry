using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientServiceProcessingHandler]
internal class PJClientServiceProcessingHandler : ClientServiceProcessingHandler
{
	protected override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		errorInformation = null;
		if (ex is PJClientCallableException ex2)
		{
			errorInformation = ex2.SharePointErrorInfo;
		}
		return errorInformation != null;
	}
}
