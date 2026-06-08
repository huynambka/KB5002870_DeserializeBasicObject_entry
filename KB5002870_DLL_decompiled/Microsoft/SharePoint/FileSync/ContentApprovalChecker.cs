using System;

namespace Microsoft.SharePoint.FileSync;

internal class ContentApprovalChecker : BaseFeatureChecker
{
	public override Exception Exception => new SyncNotConfiguredException(3032, "Sync on moderated library is not supported.");

	public override Exception MacBetaClientException => new SyncNotConfiguredException(3019, "Sync on moderated library is not supported.");

	public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
	{
		return list.EnableModeration;
	}
}
