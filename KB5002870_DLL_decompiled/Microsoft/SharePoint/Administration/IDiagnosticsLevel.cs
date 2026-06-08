using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Use SPDiagnosticsCategory")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IDiagnosticsLevel
{
	string Name { get; }

	string Id { get; }

	TraceSeverity TraceSeverity { get; set; }

	EventSeverity EventSeverity { get; set; }

	bool Hidden { get; }
}
