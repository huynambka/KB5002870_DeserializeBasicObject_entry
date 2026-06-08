using System.IO;

namespace Microsoft.SharePoint.Upgrade;

internal class BackupPhysicalNameMatcher
{
	private string tempBase;

	internal BackupPhysicalNameMatcher(string tempBaseName)
	{
		tempBase = tempBaseName;
	}

	internal string Match(string oldName)
	{
		return tempBase + oldName.Substring(oldName.LastIndexOf(Path.DirectorySeparatorChar) + 1);
	}
}
