using System;
using Microsoft.Ceres.SearchCore.Services;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal interface INamedCallbackManager
{
	void RefreshReplicationStatus();

	TimeSpan AwaitPrepareGeneration();

	void StartGeneration(GenerationId generation);

	void EndGeneration(GenerationId generation);

	void GenerationPrepared(GenerationId generation, string receiver);

	void GenerationEnded(GenerationId generation, string receiver);

	void RollbackGeneration(GenerationId generation);

	void RecoveryFinished(GenerationId generation);

	void Close();
}
