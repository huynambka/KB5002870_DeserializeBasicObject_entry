using System;

namespace Microsoft.SharePoint.FileSync;

internal abstract class BaseFeatureChecker : RestrictedFeatureChecker
{
	public virtual SyncRestrictedFeatureCheckType Type => SyncRestrictedFeatureCheckType.RealTime;

	public abstract Exception Exception { get; }

	public virtual Exception MacBetaClientException => Exception;

	public abstract bool IsFeatureActive(SPList list, SyncClientInfo clientInfo);
}
