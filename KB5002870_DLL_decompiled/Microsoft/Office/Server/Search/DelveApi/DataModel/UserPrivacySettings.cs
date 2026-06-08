using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

public sealed class UserPrivacySettings : IVersionable<UserPrivacySettings>
{
	public bool ActivitySharingDisabledForTenant { get; set; }

	public bool ActivitySharingDisabledForUser { get; set; }

	public UserPrivacySettings ToVersion(int version)
	{
		if (version >= 1 && version <= 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
