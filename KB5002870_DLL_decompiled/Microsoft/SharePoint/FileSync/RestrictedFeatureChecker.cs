using System;

namespace Microsoft.SharePoint.FileSync;

internal interface RestrictedFeatureChecker
{
	SyncRestrictedFeatureCheckType Type { get; }

	Exception Exception { get; }

	Exception MacBetaClientException { get; }

	bool IsFeatureActive(SPList list, SyncClientInfo clientInfo);
}
