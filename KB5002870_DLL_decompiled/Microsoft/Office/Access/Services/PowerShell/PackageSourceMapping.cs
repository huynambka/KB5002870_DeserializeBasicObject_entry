using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services.PowerShell;

public sealed class PackageSourceMapping
{
	public PackageSource PackageSource { get; private set; }

	public AccessServicesDatabaseServerGroup Group { get; private set; }

	internal PackageSourceMapping(PackageSource packageSource, AccessServicesDatabaseServerGroup group)
	{
		PackageSource = packageSource;
		Group = group;
	}
}
