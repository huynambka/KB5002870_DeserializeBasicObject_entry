using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ITimelineDataProvider
{
	string JSDataSourceId { get; }

	string DependantJSFileName { get; }

	string DependantJSType { get; }

	string TimelineType { get; }

	string TimelineDataProviderStartupScript { get; }

	int TimelineMinHeight { get; }
}
