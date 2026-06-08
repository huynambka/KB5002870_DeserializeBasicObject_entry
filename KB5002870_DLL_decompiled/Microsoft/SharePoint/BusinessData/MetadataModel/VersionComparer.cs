using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal class VersionComparer : IComparer<Version>
{
	public static VersionComparer Instance = new VersionComparer();

	public int Compare(Version x, Version y)
	{
		return x.CompareTo(y) * -1;
	}
}
