using System.ComponentModel;

namespace Microsoft.ProjectServer.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class PublishedTaskLinkPropertyNames
{
	public const string DependencyType = "DependencyType";

	public const string LinkLag = "LinkLag";

	public const string LinkLagDuration = "LinkLagDuration";

	public const string LinkLagFmt = "LinkLagFmt";

	public const string PredecessorTaskId = "PredecessorTaskId";

	public const string ProjUid = "ProjUid";

	public const string SuccessorTaskId = "SuccessorTaskId";
}
