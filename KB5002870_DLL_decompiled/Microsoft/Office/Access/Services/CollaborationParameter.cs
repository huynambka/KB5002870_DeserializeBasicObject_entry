namespace Microsoft.Office.Access.Services;

public sealed class CollaborationParameter
{
	public CollaborationState CollaborationState { get; set; }

	public CollaborationParameter()
	{
		CollaborationState = new CollaborationState();
	}

	public CollaborationParameter(CollaborationState collaborationState)
	{
		CollaborationState = collaborationState;
	}
}
