using System.ComponentModel;

namespace Microsoft.ProjectServer.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class QueueJobPropertyNames
{
	public const string Id = "Id";

	public const string JobState = "JobState";

	public const string MessageType = "MessageType";

	public const string PercentComplete = "PercentComplete";

	public const string WaitTime = "WaitTime";
}
