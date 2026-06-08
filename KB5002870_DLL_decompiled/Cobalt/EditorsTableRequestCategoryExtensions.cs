namespace Cobalt;

public static class EditorsTableRequestCategoryExtensions
{
	public static JoinEditingSessionRequest JoinEditingSession(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<JoinEditingSessionRequest>();
	}

	public static RefreshEditingSessionRequest RefreshEditingSession(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<RefreshEditingSessionRequest>();
	}

	public static LeaveEditingSessionRequest LeaveEditingSession(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<LeaveEditingSessionRequest>();
	}

	public static UpdateEditorMetadataRequest UpdateEditorMetadata(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<UpdateEditorMetadataRequest>();
	}

	public static RemoveEditorMetadataRequest RemoveEditorMetadata(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<RemoveEditorMetadataRequest>();
	}
}
