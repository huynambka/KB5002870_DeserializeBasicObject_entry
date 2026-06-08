using System;

namespace Microsoft.SharePoint.Utilities;

internal class VersionUtility
{
	public static bool Satisfies(Version v1, Version v2)
	{
		if (v1 == null)
		{
			return true;
		}
		if (v2 == null)
		{
			return false;
		}
		if (v1.Major != v2.Major)
		{
			return false;
		}
		return v2.CompareTo(v1) >= 0;
	}
}
