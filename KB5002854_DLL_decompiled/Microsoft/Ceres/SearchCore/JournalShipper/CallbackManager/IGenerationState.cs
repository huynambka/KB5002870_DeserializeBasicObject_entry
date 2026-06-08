using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal interface IGenerationState
{
	IEnumerable<string> MissingCallbacks { get; }

	GenerationId CurrentGeneration { get; }

	DateTime LastOutofSyncCallbackUtc { get; }

	bool HasAllRequiredCallbacks();

	void StartGeneration(GenerationId generationId);

	void RecoveryFinished(GenerationId generationId);

	void GenerationPrepared(GenerationId generationId, string member);

	void GenerationEnded(GenerationId generationId, string member);

	bool HasRecentProgress();

	void Update(ClusterReplicationStatus newReplicationState);
}
