using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{BC64B0DB-1450-44BE-9ADD-F15B09E8CFCA}", ValueObject = true, Name = "CopyJobProgress")]
[SubsetCallableType]
public class SPCopyJobProgress
{
	[ClientCallable]
	public SPSite.SPMigrationJobState JobState { get; set; }

	[ClientCallable]
	public List<string> Logs { get; set; }
}
