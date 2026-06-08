using System;

namespace Cobalt;

public static class ProtocolRequestTypeFactory
{
	public static Request CreateInstance(ProtocolRequestType value)
	{
		return value switch
		{
			ProtocolRequestType.AbortStreamUpdate => new AbortStreamUpdateRequest(), 
			ProtocolRequestType.AllocateExtendedGuidRange => new AllocateExtendedGuidRangeRequest(), 
			ProtocolRequestType.AmIAlone => new AmIAloneRequest(), 
			ProtocolRequestType.CheckCoauthLockAvailability => new CheckCoauthLockAvailabilityRequest(), 
			ProtocolRequestType.CheckExclusiveLockAvailability => new CheckExclusiveLockAvailabilityRequest(), 
			ProtocolRequestType.CheckSchemaLockAvailability => new CheckSchemaLockAvailabilityRequest(), 
			ProtocolRequestType.CommitStreamUpdate => new CommitStreamUpdateRequest(), 
			ProtocolRequestType.ConvertCoauthLockToExclusiveLock => new ConvertCoauthLockToExclusiveLockRequest(), 
			ProtocolRequestType.ConvertExclusiveLockToSchemaLock => new ConvertExclusiveLockToSchemaLockRequest(), 
			ProtocolRequestType.ConvertExclusiveLockWithCoauthTransition => new ConvertExclusiveLockWithCoauthTransitionRequest(), 
			ProtocolRequestType.ConvertSchemaLockToExclusiveLock => new ConvertSchemaLockToExclusiveLockRequest(), 
			ProtocolRequestType.CreateStreamUpdateSession => new CreateStreamUpdateSessionRequest(), 
			ProtocolRequestType.DocMetaInfo => new DocMetaInfoRequest(), 
			ProtocolRequestType.ExitCoauthoring => new ExitCoauthoringRequest(), 
			ProtocolRequestType.GetCoauthoringStatus => new GetCoauthoringStatusRequest(), 
			ProtocolRequestType.GetExclusiveLock => new GetExclusiveLockRequest(), 
			ProtocolRequestType.GetSchemaLock => new GetSchemaLockRequest(), 
			ProtocolRequestType.GetStreamData => new GetStreamDataRequest(), 
			ProtocolRequestType.GetVersionList => new GetVersionListRequest(), 
			ProtocolRequestType.JoinCoauthoring => new JoinCoauthoringRequest(), 
			ProtocolRequestType.JoinEditingSession => new JoinEditingSessionRequest(), 
			ProtocolRequestType.LeaveEditingSession => new LeaveEditingSessionRequest(), 
			ProtocolRequestType.LockStatus => new LockStatusRequest(), 
			ProtocolRequestType.MarkCoauthTransitionComplete => new MarkCoauthTransitionCompleteRequest(), 
			ProtocolRequestType.NoOp => new NoOpRequest(), 
			ProtocolRequestType.PropertyEnumerate => new PropertyEnumerateRequest(), 
			ProtocolRequestType.PropertyGet => new PropertyGetRequest(), 
			ProtocolRequestType.PutChanges => new PutChangesRequest(), 
			ProtocolRequestType.PutDiagnosticStorageDump => new PutDiagnosticStorageDumpRequest(), 
			ProtocolRequestType.QueryChanges => new QueryChangesRequest(), 
			ProtocolRequestType.QueryDiagnosticInfo => new QueryDiagnosticInfoRequest(), 
			ProtocolRequestType.QueryDiagnosticStorageDump => new QueryDiagnosticStorageDumpRequest(), 
			ProtocolRequestType.QueryExpectedAccess => new QueryExpectedAccessRequest(), 
			ProtocolRequestType.QueryTotalDataElementSize => new QueryTotalDataElementSizeRequest(), 
			ProtocolRequestType.RefreshCoauthoringSession => new RefreshCoauthoringSessionRequest(), 
			ProtocolRequestType.RefreshEditingSession => new RefreshEditingSessionRequest(), 
			ProtocolRequestType.RefreshExclusiveLock => new RefreshExclusiveLockRequest(), 
			ProtocolRequestType.RefreshSchemaLock => new RefreshSchemaLockRequest(), 
			ProtocolRequestType.ReleaseExclusiveLock => new ReleaseExclusiveLockRequest(), 
			ProtocolRequestType.ReleaseSchemaLock => new ReleaseSchemaLockRequest(), 
			ProtocolRequestType.RemoveEditorMetadata => new RemoveEditorMetadataRequest(), 
			ProtocolRequestType.RenameFile => new RenameFileRequest(), 
			ProtocolRequestType.RestoreVersion => new RestoreVersionRequest(), 
			ProtocolRequestType.ServerTime => new ServerTimeRequest(), 
			ProtocolRequestType.SetStreamData => new SetStreamDataRequest(), 
			ProtocolRequestType.StreamFragmentUpdate => new StreamFragmentUpdateRequest(), 
			ProtocolRequestType.UnknownCell => new UnknownCellRequest(), 
			ProtocolRequestType.Unsupported => new UnsupportedRequest(), 
			ProtocolRequestType.UpdateEditorMetadata => new UpdateEditorMetadataRequest(), 
			ProtocolRequestType.Versions => new VersionsRequest(), 
			ProtocolRequestType.WhoAmI => new WhoAmIRequest(), 
			ProtocolRequestType.GetStreamUpdateStatus => new GetStreamUpdateStatusRequest(), 
			ProtocolRequestType.GetStoreConfiguration => new GetStoreConfigurationRequest(), 
			ProtocolRequestType.SetStoreConfiguration => new SetStoreConfigurationRequest(), 
			ProtocolRequestType.EnumerateStreams => new EnumerateStreamsRequest(), 
			ProtocolRequestType.GetStreamManifest => new GetStreamManifestRequest(), 
			ProtocolRequestType.GetStreamDiffGram => new GetStreamDiffGramRequest(), 
			ProtocolRequestType.SetMultipleStreamsData => new SetMultipleStreamsDataRequest(), 
			ProtocolRequestType.GetStreamInfoRequest => new GetStreamInfoRequest(), 
			ProtocolRequestType.RemoveStreamsRequest => new RemoveStreamsRequest(), 
			ProtocolRequestType.GetPriorPerformanceTrace => new GetPriorPerformanceTraceRequest(), 
			ProtocolRequestType.GetCollabVectorClock => new GetCollabVectorClockRequest(), 
			ProtocolRequestType.EnumerateEditors => new EnumerateEditorsRequest(), 
			ProtocolRequestType.DeleteFile => new DeleteFileRequest(), 
			_ => throw new ArgumentException(), 
		};
	}

	public static ProtocolRequestType GetTypeId(Type type)
	{
		if (type == typeof(AbortStreamUpdateRequest))
		{
			return ProtocolRequestType.AbortStreamUpdate;
		}
		if (type == typeof(AllocateExtendedGuidRangeRequest))
		{
			return ProtocolRequestType.AllocateExtendedGuidRange;
		}
		if (type == typeof(AmIAloneRequest))
		{
			return ProtocolRequestType.AmIAlone;
		}
		if (type == typeof(CheckCoauthLockAvailabilityRequest))
		{
			return ProtocolRequestType.CheckCoauthLockAvailability;
		}
		if (type == typeof(CheckExclusiveLockAvailabilityRequest))
		{
			return ProtocolRequestType.CheckExclusiveLockAvailability;
		}
		if (type == typeof(CheckSchemaLockAvailabilityRequest))
		{
			return ProtocolRequestType.CheckSchemaLockAvailability;
		}
		if (type == typeof(CommitStreamUpdateRequest))
		{
			return ProtocolRequestType.CommitStreamUpdate;
		}
		if (type == typeof(ConvertCoauthLockToExclusiveLockRequest))
		{
			return ProtocolRequestType.ConvertCoauthLockToExclusiveLock;
		}
		if (type == typeof(ConvertExclusiveLockToSchemaLockRequest))
		{
			return ProtocolRequestType.ConvertExclusiveLockToSchemaLock;
		}
		if (type == typeof(ConvertExclusiveLockWithCoauthTransitionRequest))
		{
			return ProtocolRequestType.ConvertExclusiveLockWithCoauthTransition;
		}
		if (type == typeof(ConvertSchemaLockToExclusiveLockRequest))
		{
			return ProtocolRequestType.ConvertSchemaLockToExclusiveLock;
		}
		if (type == typeof(CreateStreamUpdateSessionRequest))
		{
			return ProtocolRequestType.CreateStreamUpdateSession;
		}
		if (type == typeof(DocMetaInfoRequest))
		{
			return ProtocolRequestType.DocMetaInfo;
		}
		if (type == typeof(ExitCoauthoringRequest))
		{
			return ProtocolRequestType.ExitCoauthoring;
		}
		if (type == typeof(GetCoauthoringStatusRequest))
		{
			return ProtocolRequestType.GetCoauthoringStatus;
		}
		if (type == typeof(GetExclusiveLockRequest))
		{
			return ProtocolRequestType.GetExclusiveLock;
		}
		if (type == typeof(GetSchemaLockRequest))
		{
			return ProtocolRequestType.GetSchemaLock;
		}
		if (type == typeof(GetStreamDataRequest))
		{
			return ProtocolRequestType.GetStreamData;
		}
		if (type == typeof(GetVersionListRequest))
		{
			return ProtocolRequestType.GetVersionList;
		}
		if (type == typeof(JoinCoauthoringRequest))
		{
			return ProtocolRequestType.JoinCoauthoring;
		}
		if (type == typeof(JoinEditingSessionRequest))
		{
			return ProtocolRequestType.JoinEditingSession;
		}
		if (type == typeof(LeaveEditingSessionRequest))
		{
			return ProtocolRequestType.LeaveEditingSession;
		}
		if (type == typeof(LockStatusRequest))
		{
			return ProtocolRequestType.LockStatus;
		}
		if (type == typeof(MarkCoauthTransitionCompleteRequest))
		{
			return ProtocolRequestType.MarkCoauthTransitionComplete;
		}
		if (type == typeof(NoOpRequest))
		{
			return ProtocolRequestType.NoOp;
		}
		if (type == typeof(PropertyEnumerateRequest))
		{
			return ProtocolRequestType.PropertyEnumerate;
		}
		if (type == typeof(PropertyGetRequest))
		{
			return ProtocolRequestType.PropertyGet;
		}
		if (type == typeof(PutChangesRequest))
		{
			return ProtocolRequestType.PutChanges;
		}
		if (type == typeof(PutDiagnosticStorageDumpRequest))
		{
			return ProtocolRequestType.PutDiagnosticStorageDump;
		}
		if (type == typeof(QueryChangesRequest))
		{
			return ProtocolRequestType.QueryChanges;
		}
		if (type == typeof(QueryDiagnosticInfoRequest))
		{
			return ProtocolRequestType.QueryDiagnosticInfo;
		}
		if (type == typeof(QueryDiagnosticStorageDumpRequest))
		{
			return ProtocolRequestType.QueryDiagnosticStorageDump;
		}
		if (type == typeof(QueryExpectedAccessRequest))
		{
			return ProtocolRequestType.QueryExpectedAccess;
		}
		if (type == typeof(QueryTotalDataElementSizeRequest))
		{
			return ProtocolRequestType.QueryTotalDataElementSize;
		}
		if (type == typeof(RefreshCoauthoringSessionRequest))
		{
			return ProtocolRequestType.RefreshCoauthoringSession;
		}
		if (type == typeof(RefreshEditingSessionRequest))
		{
			return ProtocolRequestType.RefreshEditingSession;
		}
		if (type == typeof(RefreshExclusiveLockRequest))
		{
			return ProtocolRequestType.RefreshExclusiveLock;
		}
		if (type == typeof(RefreshSchemaLockRequest))
		{
			return ProtocolRequestType.RefreshSchemaLock;
		}
		if (type == typeof(ReleaseExclusiveLockRequest))
		{
			return ProtocolRequestType.ReleaseExclusiveLock;
		}
		if (type == typeof(ReleaseSchemaLockRequest))
		{
			return ProtocolRequestType.ReleaseSchemaLock;
		}
		if (type == typeof(RemoveEditorMetadataRequest))
		{
			return ProtocolRequestType.RemoveEditorMetadata;
		}
		if (type == typeof(RenameFileRequest))
		{
			return ProtocolRequestType.RenameFile;
		}
		if (type == typeof(RestoreVersionRequest))
		{
			return ProtocolRequestType.RestoreVersion;
		}
		if (type == typeof(ServerTimeRequest))
		{
			return ProtocolRequestType.ServerTime;
		}
		if (type == typeof(SetStreamDataRequest))
		{
			return ProtocolRequestType.SetStreamData;
		}
		if (type == typeof(StreamFragmentUpdateRequest))
		{
			return ProtocolRequestType.StreamFragmentUpdate;
		}
		if (type == typeof(UnknownCellRequest))
		{
			return ProtocolRequestType.UnknownCell;
		}
		if (type == typeof(UnsupportedRequest))
		{
			return ProtocolRequestType.Unsupported;
		}
		if (type == typeof(UpdateEditorMetadataRequest))
		{
			return ProtocolRequestType.UpdateEditorMetadata;
		}
		if (type == typeof(VersionsRequest))
		{
			return ProtocolRequestType.Versions;
		}
		if (type == typeof(WhoAmIRequest))
		{
			return ProtocolRequestType.WhoAmI;
		}
		if (type == typeof(GetStreamUpdateStatusRequest))
		{
			return ProtocolRequestType.GetStreamUpdateStatus;
		}
		if (type == typeof(GetStoreConfigurationRequest))
		{
			return ProtocolRequestType.GetStoreConfiguration;
		}
		if (type == typeof(SetStoreConfigurationRequest))
		{
			return ProtocolRequestType.SetStoreConfiguration;
		}
		if (type == typeof(EnumerateStreamsRequest))
		{
			return ProtocolRequestType.EnumerateStreams;
		}
		if (type == typeof(GetStreamManifestRequest))
		{
			return ProtocolRequestType.GetStreamManifest;
		}
		if (type == typeof(GetStreamDiffGramRequest))
		{
			return ProtocolRequestType.GetStreamDiffGram;
		}
		if (type == typeof(SetMultipleStreamsDataRequest))
		{
			return ProtocolRequestType.SetMultipleStreamsData;
		}
		if (type == typeof(GetStreamInfoRequest))
		{
			return ProtocolRequestType.GetStreamInfoRequest;
		}
		if (type == typeof(RemoveStreamsRequest))
		{
			return ProtocolRequestType.RemoveStreamsRequest;
		}
		if (type == typeof(GetPriorPerformanceTraceRequest))
		{
			return ProtocolRequestType.GetPriorPerformanceTrace;
		}
		if (type == typeof(GetCollabVectorClockRequest))
		{
			return ProtocolRequestType.GetCollabVectorClock;
		}
		if (type == typeof(EnumerateEditorsRequest))
		{
			return ProtocolRequestType.EnumerateEditors;
		}
		if (type == typeof(DeleteFileRequest))
		{
			return ProtocolRequestType.DeleteFile;
		}
		throw new ArgumentException();
	}

	public static ProtocolRequestType GetTypeId(Request obj)
	{
		if (obj is AbortStreamUpdateRequest)
		{
			return ProtocolRequestType.AbortStreamUpdate;
		}
		if (obj is AllocateExtendedGuidRangeRequest)
		{
			return ProtocolRequestType.AllocateExtendedGuidRange;
		}
		if (obj is AmIAloneRequest)
		{
			return ProtocolRequestType.AmIAlone;
		}
		if (obj is CheckCoauthLockAvailabilityRequest)
		{
			return ProtocolRequestType.CheckCoauthLockAvailability;
		}
		if (obj is CheckExclusiveLockAvailabilityRequest)
		{
			return ProtocolRequestType.CheckExclusiveLockAvailability;
		}
		if (obj is CheckSchemaLockAvailabilityRequest)
		{
			return ProtocolRequestType.CheckSchemaLockAvailability;
		}
		if (obj is CommitStreamUpdateRequest)
		{
			return ProtocolRequestType.CommitStreamUpdate;
		}
		if (obj is ConvertCoauthLockToExclusiveLockRequest)
		{
			return ProtocolRequestType.ConvertCoauthLockToExclusiveLock;
		}
		if (obj is ConvertExclusiveLockToSchemaLockRequest)
		{
			return ProtocolRequestType.ConvertExclusiveLockToSchemaLock;
		}
		if (obj is ConvertExclusiveLockWithCoauthTransitionRequest)
		{
			return ProtocolRequestType.ConvertExclusiveLockWithCoauthTransition;
		}
		if (obj is ConvertSchemaLockToExclusiveLockRequest)
		{
			return ProtocolRequestType.ConvertSchemaLockToExclusiveLock;
		}
		if (obj is CreateStreamUpdateSessionRequest)
		{
			return ProtocolRequestType.CreateStreamUpdateSession;
		}
		if (obj is DocMetaInfoRequest)
		{
			return ProtocolRequestType.DocMetaInfo;
		}
		if (obj is ExitCoauthoringRequest)
		{
			return ProtocolRequestType.ExitCoauthoring;
		}
		if (obj is GetCoauthoringStatusRequest)
		{
			return ProtocolRequestType.GetCoauthoringStatus;
		}
		if (obj is GetExclusiveLockRequest)
		{
			return ProtocolRequestType.GetExclusiveLock;
		}
		if (obj is GetSchemaLockRequest)
		{
			return ProtocolRequestType.GetSchemaLock;
		}
		if (obj is GetStreamDataRequest)
		{
			return ProtocolRequestType.GetStreamData;
		}
		if (obj is GetVersionListRequest)
		{
			return ProtocolRequestType.GetVersionList;
		}
		if (obj is JoinCoauthoringRequest)
		{
			return ProtocolRequestType.JoinCoauthoring;
		}
		if (obj is JoinEditingSessionRequest)
		{
			return ProtocolRequestType.JoinEditingSession;
		}
		if (obj is LeaveEditingSessionRequest)
		{
			return ProtocolRequestType.LeaveEditingSession;
		}
		if (obj is LockStatusRequest)
		{
			return ProtocolRequestType.LockStatus;
		}
		if (obj is MarkCoauthTransitionCompleteRequest)
		{
			return ProtocolRequestType.MarkCoauthTransitionComplete;
		}
		if (obj is NoOpRequest)
		{
			return ProtocolRequestType.NoOp;
		}
		if (obj is PropertyEnumerateRequest)
		{
			return ProtocolRequestType.PropertyEnumerate;
		}
		if (obj is PropertyGetRequest)
		{
			return ProtocolRequestType.PropertyGet;
		}
		if (obj is PutChangesRequest)
		{
			return ProtocolRequestType.PutChanges;
		}
		if (obj is PutDiagnosticStorageDumpRequest)
		{
			return ProtocolRequestType.PutDiagnosticStorageDump;
		}
		if (obj is QueryChangesRequest)
		{
			return ProtocolRequestType.QueryChanges;
		}
		if (obj is QueryDiagnosticInfoRequest)
		{
			return ProtocolRequestType.QueryDiagnosticInfo;
		}
		if (obj is QueryDiagnosticStorageDumpRequest)
		{
			return ProtocolRequestType.QueryDiagnosticStorageDump;
		}
		if (obj is QueryExpectedAccessRequest)
		{
			return ProtocolRequestType.QueryExpectedAccess;
		}
		if (obj is QueryTotalDataElementSizeRequest)
		{
			return ProtocolRequestType.QueryTotalDataElementSize;
		}
		if (obj is RefreshCoauthoringSessionRequest)
		{
			return ProtocolRequestType.RefreshCoauthoringSession;
		}
		if (obj is RefreshEditingSessionRequest)
		{
			return ProtocolRequestType.RefreshEditingSession;
		}
		if (obj is RefreshExclusiveLockRequest)
		{
			return ProtocolRequestType.RefreshExclusiveLock;
		}
		if (obj is RefreshSchemaLockRequest)
		{
			return ProtocolRequestType.RefreshSchemaLock;
		}
		if (obj is ReleaseExclusiveLockRequest)
		{
			return ProtocolRequestType.ReleaseExclusiveLock;
		}
		if (obj is ReleaseSchemaLockRequest)
		{
			return ProtocolRequestType.ReleaseSchemaLock;
		}
		if (obj is RemoveEditorMetadataRequest)
		{
			return ProtocolRequestType.RemoveEditorMetadata;
		}
		if (obj is RenameFileRequest)
		{
			return ProtocolRequestType.RenameFile;
		}
		if (obj is RestoreVersionRequest)
		{
			return ProtocolRequestType.RestoreVersion;
		}
		if (obj is ServerTimeRequest)
		{
			return ProtocolRequestType.ServerTime;
		}
		if (obj is SetStreamDataRequest)
		{
			return ProtocolRequestType.SetStreamData;
		}
		if (obj is StreamFragmentUpdateRequest)
		{
			return ProtocolRequestType.StreamFragmentUpdate;
		}
		if (obj is UnknownCellRequest)
		{
			return ProtocolRequestType.UnknownCell;
		}
		if (obj is UnsupportedRequest)
		{
			return ProtocolRequestType.Unsupported;
		}
		if (obj is UpdateEditorMetadataRequest)
		{
			return ProtocolRequestType.UpdateEditorMetadata;
		}
		if (obj is VersionsRequest)
		{
			return ProtocolRequestType.Versions;
		}
		if (obj is WhoAmIRequest)
		{
			return ProtocolRequestType.WhoAmI;
		}
		if (obj is GetStreamUpdateStatusRequest)
		{
			return ProtocolRequestType.GetStreamUpdateStatus;
		}
		if (obj is GetStoreConfigurationRequest)
		{
			return ProtocolRequestType.GetStoreConfiguration;
		}
		if (obj is SetStoreConfigurationRequest)
		{
			return ProtocolRequestType.SetStoreConfiguration;
		}
		if (obj is EnumerateStreamsRequest)
		{
			return ProtocolRequestType.EnumerateStreams;
		}
		if (obj is GetStreamManifestRequest)
		{
			return ProtocolRequestType.GetStreamManifest;
		}
		if (obj is GetStreamDiffGramRequest)
		{
			return ProtocolRequestType.GetStreamDiffGram;
		}
		if (obj is SetMultipleStreamsDataRequest)
		{
			return ProtocolRequestType.SetMultipleStreamsData;
		}
		if (obj is GetStreamInfoRequest)
		{
			return ProtocolRequestType.GetStreamInfoRequest;
		}
		if (obj is RemoveStreamsRequest)
		{
			return ProtocolRequestType.RemoveStreamsRequest;
		}
		if (obj is GetPriorPerformanceTraceRequest)
		{
			return ProtocolRequestType.GetPriorPerformanceTrace;
		}
		if (obj is GetCollabVectorClockRequest)
		{
			return ProtocolRequestType.GetCollabVectorClock;
		}
		if (obj is EnumerateEditorsRequest)
		{
			return ProtocolRequestType.EnumerateEditors;
		}
		if (obj is DeleteFileRequest)
		{
			return ProtocolRequestType.DeleteFile;
		}
		throw new ArgumentException();
	}

	public static Type EnumToType(ProtocolRequestType value)
	{
		return value switch
		{
			ProtocolRequestType.AbortStreamUpdate => typeof(AbortStreamUpdateRequest), 
			ProtocolRequestType.AllocateExtendedGuidRange => typeof(AllocateExtendedGuidRangeRequest), 
			ProtocolRequestType.AmIAlone => typeof(AmIAloneRequest), 
			ProtocolRequestType.CheckCoauthLockAvailability => typeof(CheckCoauthLockAvailabilityRequest), 
			ProtocolRequestType.CheckExclusiveLockAvailability => typeof(CheckExclusiveLockAvailabilityRequest), 
			ProtocolRequestType.CheckSchemaLockAvailability => typeof(CheckSchemaLockAvailabilityRequest), 
			ProtocolRequestType.CommitStreamUpdate => typeof(CommitStreamUpdateRequest), 
			ProtocolRequestType.ConvertCoauthLockToExclusiveLock => typeof(ConvertCoauthLockToExclusiveLockRequest), 
			ProtocolRequestType.ConvertExclusiveLockToSchemaLock => typeof(ConvertExclusiveLockToSchemaLockRequest), 
			ProtocolRequestType.ConvertExclusiveLockWithCoauthTransition => typeof(ConvertExclusiveLockWithCoauthTransitionRequest), 
			ProtocolRequestType.ConvertSchemaLockToExclusiveLock => typeof(ConvertSchemaLockToExclusiveLockRequest), 
			ProtocolRequestType.CreateStreamUpdateSession => typeof(CreateStreamUpdateSessionRequest), 
			ProtocolRequestType.DocMetaInfo => typeof(DocMetaInfoRequest), 
			ProtocolRequestType.ExitCoauthoring => typeof(ExitCoauthoringRequest), 
			ProtocolRequestType.GetCoauthoringStatus => typeof(GetCoauthoringStatusRequest), 
			ProtocolRequestType.GetExclusiveLock => typeof(GetExclusiveLockRequest), 
			ProtocolRequestType.GetSchemaLock => typeof(GetSchemaLockRequest), 
			ProtocolRequestType.GetStreamData => typeof(GetStreamDataRequest), 
			ProtocolRequestType.GetVersionList => typeof(GetVersionListRequest), 
			ProtocolRequestType.JoinCoauthoring => typeof(JoinCoauthoringRequest), 
			ProtocolRequestType.JoinEditingSession => typeof(JoinEditingSessionRequest), 
			ProtocolRequestType.LeaveEditingSession => typeof(LeaveEditingSessionRequest), 
			ProtocolRequestType.LockStatus => typeof(LockStatusRequest), 
			ProtocolRequestType.MarkCoauthTransitionComplete => typeof(MarkCoauthTransitionCompleteRequest), 
			ProtocolRequestType.NoOp => typeof(NoOpRequest), 
			ProtocolRequestType.PropertyEnumerate => typeof(PropertyEnumerateRequest), 
			ProtocolRequestType.PropertyGet => typeof(PropertyGetRequest), 
			ProtocolRequestType.PutChanges => typeof(PutChangesRequest), 
			ProtocolRequestType.PutDiagnosticStorageDump => typeof(PutDiagnosticStorageDumpRequest), 
			ProtocolRequestType.QueryChanges => typeof(QueryChangesRequest), 
			ProtocolRequestType.QueryDiagnosticInfo => typeof(QueryDiagnosticInfoRequest), 
			ProtocolRequestType.QueryDiagnosticStorageDump => typeof(QueryDiagnosticStorageDumpRequest), 
			ProtocolRequestType.QueryExpectedAccess => typeof(QueryExpectedAccessRequest), 
			ProtocolRequestType.QueryTotalDataElementSize => typeof(QueryTotalDataElementSizeRequest), 
			ProtocolRequestType.RefreshCoauthoringSession => typeof(RefreshCoauthoringSessionRequest), 
			ProtocolRequestType.RefreshEditingSession => typeof(RefreshEditingSessionRequest), 
			ProtocolRequestType.RefreshExclusiveLock => typeof(RefreshExclusiveLockRequest), 
			ProtocolRequestType.RefreshSchemaLock => typeof(RefreshSchemaLockRequest), 
			ProtocolRequestType.ReleaseExclusiveLock => typeof(ReleaseExclusiveLockRequest), 
			ProtocolRequestType.ReleaseSchemaLock => typeof(ReleaseSchemaLockRequest), 
			ProtocolRequestType.RemoveEditorMetadata => typeof(RemoveEditorMetadataRequest), 
			ProtocolRequestType.RenameFile => typeof(RenameFileRequest), 
			ProtocolRequestType.RestoreVersion => typeof(RestoreVersionRequest), 
			ProtocolRequestType.ServerTime => typeof(ServerTimeRequest), 
			ProtocolRequestType.SetStreamData => typeof(SetStreamDataRequest), 
			ProtocolRequestType.StreamFragmentUpdate => typeof(StreamFragmentUpdateRequest), 
			ProtocolRequestType.UnknownCell => typeof(UnknownCellRequest), 
			ProtocolRequestType.Unsupported => typeof(UnsupportedRequest), 
			ProtocolRequestType.UpdateEditorMetadata => typeof(UpdateEditorMetadataRequest), 
			ProtocolRequestType.Versions => typeof(VersionsRequest), 
			ProtocolRequestType.WhoAmI => typeof(WhoAmIRequest), 
			ProtocolRequestType.GetStreamUpdateStatus => typeof(GetStreamUpdateStatusRequest), 
			ProtocolRequestType.GetStoreConfiguration => typeof(GetStoreConfigurationRequest), 
			ProtocolRequestType.SetStoreConfiguration => typeof(SetStoreConfigurationRequest), 
			ProtocolRequestType.EnumerateStreams => typeof(EnumerateStreamsRequest), 
			ProtocolRequestType.GetStreamManifest => typeof(GetStreamManifestRequest), 
			ProtocolRequestType.GetStreamDiffGram => typeof(GetStreamDiffGramRequest), 
			ProtocolRequestType.SetMultipleStreamsData => typeof(SetMultipleStreamsDataRequest), 
			ProtocolRequestType.GetStreamInfoRequest => typeof(GetStreamInfoRequest), 
			ProtocolRequestType.RemoveStreamsRequest => typeof(RemoveStreamsRequest), 
			ProtocolRequestType.GetPriorPerformanceTrace => typeof(GetPriorPerformanceTraceRequest), 
			ProtocolRequestType.GetCollabVectorClock => typeof(GetCollabVectorClockRequest), 
			ProtocolRequestType.EnumerateEditors => typeof(EnumerateEditorsRequest), 
			ProtocolRequestType.DeleteFile => typeof(DeleteFileRequest), 
			_ => throw new ArgumentException(), 
		};
	}
}
