using System.ComponentModel;

namespace Microsoft.ProjectServer.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class DraftTaskLinkPropertyNames
{
	public const string DependencyType = "DependencyType";

	public const string LinkLagDuration = "LinkLagDuration";

	public const string PredecessorTaskId = "PredecessorTaskId";

	public const string SuccessorTaskId = "SuccessorTaskId";
}
