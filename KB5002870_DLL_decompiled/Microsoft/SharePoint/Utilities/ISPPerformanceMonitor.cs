using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public interface ISPPerformanceMonitor
{
	string Name { get; }

	string Description { get; }

	object Value { get; }

	bool ValueIsExcessive { get; }

	string RenderValueForWeb();
}
