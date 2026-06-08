using System;

namespace Microsoft.SharePoint.Activities;

internal abstract class ActivityToken
{
	public abstract DateTime ActivityTimeStart { get; }

	public abstract object ActivityIdStart { get; }

	public string ToStringUrlSafe()
	{
		return ActivityUtils.ToUrlSafe(ToString());
	}
}
