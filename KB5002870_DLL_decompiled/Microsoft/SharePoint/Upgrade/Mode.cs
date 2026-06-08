using System;

namespace Microsoft.SharePoint.Upgrade;

public enum Mode
{
	InPlace = 0,
	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	SideBySide = 1,
	None = int.MaxValue
}
