namespace Cobalt;

public enum StreamStorageOperationKind
{
	EnumerateStreams,
	GetStreamInfo,
	GetStreamData,
	SetStreamData,
	RemoveStreams,
	CreateStreamUpdateSession,
	StreamFragmentUpdate,
	CommitUpdateSession,
	AbortUpdateSession,
	GetUpdateSessionStatus,
	GetStreamManifest,
	GetStreamDiffGram
}
