using System;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.Seeding;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal interface ISnapshotSender
{
	bool SinglePhaseTransfer(string sourceId, ISeedSource source, ISeedTarget target, Action<int> updateProgress, Func<bool> shouldAbort, FailureCode reason);

	bool SinglePhaseTransfer(string sourceId, ISeedSource source, ISeedTarget target, Action<int> updateProgress, Func<bool> shouldAbort, bool isRepartitioning, int sourceFragIndex, int targetFragIndex, FailureCode reason);

	ISnapshot FirstPhaseTransfer(ISeedSource source, ISeedTarget target, Action<int> updateProgress, Func<bool> shouldAbort);

	bool SecondPhaseTransfer(ISnapshot firstPhaseSnapshot, ISeedSource source, ISeedTarget backupTarget, Action<int> updateProgress, Func<bool> shouldAbort);
}
