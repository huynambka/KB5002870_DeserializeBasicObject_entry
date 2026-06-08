using System;

namespace Microsoft.Office.Server.UserProfiles;

internal class FeatureCompatibilityStatus
{
	public int CompatibilityLevel;

	public DateTime Expiration;

	public bool FeatureActivationStatus;

	public bool IsConfident;

	public static Microsoft.Office.Server.UserProfiles.FeatureCompatibilityStatus GetDefaultWithTTL(TimeSpan timeToLive)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.UserProfiles.FeatureCompatibilityStatus CreateForResultWithTTL(bool featureActivated, int compatibilityLevel, TimeSpan timeToLive)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
