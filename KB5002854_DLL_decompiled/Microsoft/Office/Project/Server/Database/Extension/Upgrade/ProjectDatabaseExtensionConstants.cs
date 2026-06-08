using System;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

internal static class ProjectDatabaseExtensionConstants
{
	internal static readonly Version MininumSupportedBuildVersion = new Version("15.0.4420.1017");

	internal static readonly Guid BuildVersionGuid = Guid.Empty;
}
