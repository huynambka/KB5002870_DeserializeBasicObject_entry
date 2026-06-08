using System;

namespace Microsoft.SharePoint.Client;

public class SocialRESTExceptionProcessingHandler : ClientServiceProcessingHandler
{
	protected override void Initialize(ClientServiceHost serviceHost)
	{
	}

	protected override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		return false;
	}
}
