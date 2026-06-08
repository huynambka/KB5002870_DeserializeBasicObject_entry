namespace Microsoft.Office.Access.Services;

public sealed class CollaborationResult
{
	public CollaborationState CollaborationState { get; set; }

	public PresenceUserInfo[] Users { get; set; }

	public CollaborationResult()
	{
	}

	public CollaborationResult(CollaborationState collaborationState)
	{
		CollaborationState = collaborationState;
	}
}
