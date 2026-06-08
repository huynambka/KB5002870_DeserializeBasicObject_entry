using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal enum PrepareForBackupAction
{
	Default,
	SetNoOverwrite,
	RemoveNoOverwrite
}
