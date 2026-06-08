namespace Cobalt;

public abstract class HostLockingStore
{
	public abstract WhoAmIRequest.OutputType HandleWhoAmI(WhoAmIRequest.InputType input);

	public abstract ServerTimeRequest.OutputType HandleServerTime(ServerTimeRequest.InputType input);

	public abstract LockStatusRequest.OutputType HandleLockStatus(LockStatusRequest.InputType input);

	public abstract GetExclusiveLockRequest.OutputType HandleGetExclusiveLock(GetExclusiveLockRequest.InputType input);

	public abstract RefreshExclusiveLockRequest.OutputType HandleRefreshExclusiveLock(RefreshExclusiveLockRequest.InputType input);

	public abstract ReleaseExclusiveLockRequest.OutputType HandleReleaseExclusiveLock(ReleaseExclusiveLockRequest.InputType input);

	public abstract CheckExclusiveLockAvailabilityRequest.OutputType HandleCheckExclusiveLockAvailability(CheckExclusiveLockAvailabilityRequest.InputType input);

	public abstract ConvertExclusiveLockToSchemaLockRequest.OutputType HandleConvertExclusiveLockToSchemaLock(ConvertExclusiveLockToSchemaLockRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion);

	public abstract ConvertExclusiveLockWithCoauthTransitionRequest.OutputType HandleConvertExclusiveLockWithCoauthTransition(ConvertExclusiveLockWithCoauthTransitionRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion);

	public abstract GetSchemaLockRequest.OutputType HandleGetSchemaLock(GetSchemaLockRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion);

	public abstract ReleaseSchemaLockRequest.OutputType HandleReleaseSchemaLock(ReleaseSchemaLockRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion);

	public abstract RefreshSchemaLockRequest.OutputType HandleRefreshSchemaLock(RefreshSchemaLockRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion);

	public abstract ConvertSchemaLockToExclusiveLockRequest.OutputType HandleConvertSchemaLockToExclusiveLock(ConvertSchemaLockToExclusiveLockRequest.InputType input);

	public abstract CheckSchemaLockAvailabilityRequest.OutputType HandleCheckSchemaLockAvailability(CheckSchemaLockAvailabilityRequest.InputType input);

	public abstract JoinCoauthoringRequest.OutputType HandleJoinCoauthoring(JoinCoauthoringRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion);

	public abstract ExitCoauthoringRequest.OutputType HandleExitCoauthoring(ExitCoauthoringRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion);

	public abstract RefreshCoauthoringSessionRequest.OutputType HandleRefreshCoauthoring(RefreshCoauthoringSessionRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion);

	public abstract ConvertCoauthLockToExclusiveLockRequest.OutputType HandleConvertCoauthLockToExclusiveLock(ConvertCoauthLockToExclusiveLockRequest.InputType input);

	public abstract CheckCoauthLockAvailabilityRequest.OutputType HandleCheckCoauthLockAvailability(CheckCoauthLockAvailabilityRequest.InputType input);

	public abstract MarkCoauthTransitionCompleteRequest.OutputType HandleMarkCoauthTransitionComplete(MarkCoauthTransitionCompleteRequest.InputType input);

	public abstract GetCoauthoringStatusRequest.OutputType HandleGetCoauthoringStatus(GetCoauthoringStatusRequest.InputType input);

	public abstract EditorsTable QueryEditorsTable();

	public abstract EnumerateEditorsRequest.OutputType HandleEnumerateEditors(EnumerateEditorsRequest.InputType input);

	public abstract JoinEditingSessionRequest.OutputType HandleJoinEditingSession(JoinEditingSessionRequest.InputType input);

	public abstract RefreshEditingSessionRequest.OutputType HandleRefreshEditingSession(RefreshEditingSessionRequest.InputType input);

	public abstract LeaveEditingSessionRequest.OutputType HandleLeaveEditingSession(LeaveEditingSessionRequest.InputType input);

	public abstract UpdateEditorMetadataRequest.OutputType HandleUpdateEditorMetadata(UpdateEditorMetadataRequest.InputType input);

	public abstract RemoveEditorMetadataRequest.OutputType HandleRemoveEditorMetadata(RemoveEditorMetadataRequest.InputType input);

	public abstract EditorsPropertyCheckRequest.OutputType HandleEditorsPropertyCheck(EditorsPropertyCheckRequest.InputType input);

	public abstract ulong GetEditorsTableWaterline();

	public abstract AmIAloneRequest.OutputType HandleAmIAlone(AmIAloneRequest.InputType input);

	public abstract DocMetaInfoRequest.OutputType HandleDocMetaInfo(DocMetaInfoRequest.InputType input);

	public abstract VersionsRequest.OutputType HandleVersions(VersionsRequest.InputType input);

	public abstract RenameFileRequest.OutputType HandleRename(RenameFileRequest.InputType input);

	public abstract DeleteFileRequest.OutputType HandleDelete(DeleteFileRequest.InputType input);

	public abstract GetVersionListRequest.OutputType HandleGetVersionList(GetVersionListRequest.InputType input);

	public abstract RestoreVersionRequest.OutputType HandleRestoreVersion(RestoreVersionRequest.InputType input);

	public abstract bool FileExists();
}
