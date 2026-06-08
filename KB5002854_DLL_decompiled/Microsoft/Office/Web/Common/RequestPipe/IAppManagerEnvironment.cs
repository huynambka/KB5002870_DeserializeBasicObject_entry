using System;

namespace Microsoft.Office.Web.Common.RequestPipe;

public interface IAppManagerEnvironment : IEnvironment
{
	bool UseLocalStore { get; }

	string LocalCacheStoreDirectory { get; }

	TimeSpan ExpireDocumentsFromBackendCacheTime { get; }

	TimeSpan ExpireDocumentFromBackendCacheIfNotAccessedTime { get; }

	int BackendCacheStreamingBufferSize { get; }

	int MaxBackendQueuedConversions { get; }

	int MaxBackendWaitingQueuePosition { get; }

	int MaxBackendConcurrentDataCalls { get; }

	int MaxBackendWaitingDataCalls { get; }

	int MaxBackendConcurrentDownloads { get; }

	bool IsStrongNamingNeeded { get; }

	WorkerType WorkerTypesFromCurrentServerRoles { get; }

	uint MaxStarvationCount { get; }
}
