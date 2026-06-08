using System.ComponentModel;

namespace Microsoft.ProjectServer.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ProjectEngagementPropertyNames
{
	public const string ApprovedFinish = "ApprovedFinish";

	public const string ApprovedMaxUnits = "ApprovedMaxUnits";

	public const string ApprovedStart = "ApprovedStart";

	public const string ApprovedWork = "ApprovedWork";

	public const string ApprovedWorkTimeSpan = "ApprovedWorkTimeSpan";

	public const string HasUnsubmittedChanges = "HasUnsubmittedChanges";

	public const string RequestedFinish = "RequestedFinish";

	public const string RequestedMaxUnits = "RequestedMaxUnits";

	public const string RequestedStart = "RequestedStart";

	public const string RequestedWork = "RequestedWork";

	public const string RequestedWorkTimeSpan = "RequestedWorkTimeSpan";
}
