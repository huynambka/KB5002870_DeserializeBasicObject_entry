using System;
using Microsoft.Ceres.SearchCore.Services;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal interface ICallbackManager
{
	void RegisteredReceiver(string receiver, int receiverId);

	void UnRegisteredReceiver(string receiver, int receiverId);

	void RefreshReplicationStatus();

	TimeSpan AwaitPrepareGeneration();

	void StartGeneration(GenerationId generation);

	void EndGeneration(GenerationId generation);

	void GenerationPrepared(GenerationId generation, int receiverId);

	void GenerationEnded(GenerationId generation, int receiverId);

	void RollbackGeneration(GenerationId generation);

	void RecoveryFinished(GenerationId generation);

	void Close();
}
