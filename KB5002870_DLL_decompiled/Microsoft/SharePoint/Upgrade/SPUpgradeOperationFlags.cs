namespace Microsoft.SharePoint.Upgrade;

internal enum SPUpgradeOperationFlags
{
	None = 0,
	Recursive = 1,
	ConsoleOutput = 2,
	ForceOverride = 4,
	VisualUpgrade = 8,
	ReghostPages = 0x10,
	MajorVersionUpgrade = 0x20,
	SingleClickInstall = 0x40,
	V2VSiteUpgrade = 0x80,
	UseSnapshot = 0x100
}
