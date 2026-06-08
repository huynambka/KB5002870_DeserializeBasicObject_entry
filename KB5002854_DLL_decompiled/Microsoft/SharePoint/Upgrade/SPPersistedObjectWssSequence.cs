using System;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPPersistedObjectWssSequence : SPPersistedObjectSequence, IBuildVersioned
{
	public Version TargetBuildVersion => SPUtility.CurrentBuildVersion;

	public Version BuildVersion
	{
		get
		{
			return GetVersion(SPConstant.BuildVersionId);
		}
		set
		{
			SetVersion(SPConstant.BuildVersionId, value);
		}
	}

	public Version MinSupportedBuildVersion => SPConstant.MinSupportedBuildVersion;
}
