using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDiagnosticDataProvider
{
	public abstract string Name { get; }

	public abstract string Description { get; }

	public abstract string DiagnosticData { get; }
}
