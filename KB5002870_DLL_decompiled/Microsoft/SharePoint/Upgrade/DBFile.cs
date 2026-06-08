namespace Microsoft.SharePoint.Upgrade;

internal class DBFile
{
	internal string logicalName;

	internal string physicalName;

	internal string newPhysicalName;

	internal DBFile(string logicalFileName, string physicalFileName, BackupPhysicalNameMatcher matcher)
	{
		logicalName = logicalFileName;
		physicalName = physicalFileName;
		newPhysicalName = matcher.Match(physicalFileName);
	}
}
