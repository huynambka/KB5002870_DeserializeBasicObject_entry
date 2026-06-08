using System;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent.Reactor;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class SeedSender
{
	private class SeedOperation : AbstractSeedingWork
	{
		public int SourceFragIndex;

		public int TargetFragIndex;

		public string Source { get; set; }

		public ISeedTarget Target { get; set; }

		public FailureCode Reason { get; set; }

		public override bool IsBackupRestore()
		{
			return false;
		}
	}

	private readonly LogContext log;

	private readonly IComponentManagerSelf manager;

	private readonly ISeedSource seedSource;

	private readonly ISnapshotSender snapshotSender;

	private readonly IReactor<SeedOperation> reactor;

	public SeedSender(IComponentManagerSelf manager, ISeedSource source, ISnapshotSender snapshotSender, string indexSystemName)
	{
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		this.manager = manager;
		seedSource = source;
		this.snapshotSender = snapshotSender;
		reactor = (IReactor<SeedOperation>)(object)new Reactor<SeedOperation>((Action<SeedOperation>)Process, (Action<SeedOperation, Exception>)ErrorHandler, (IReactorQueue<SeedOperation>)(object)new FifoReactorQueue<SeedOperation>(), (IReactorPolicy<SeedOperation>)(object)new SingleWorkerReactorPolicy<SeedOperation>());
	}

	private void Process(SeedOperation operation)
	{
		string source = operation.Source;
		ISeedTarget target = operation.Target;
		operation.OnStarted();
		try
		{
			if (target.IsRepartitioning())
			{
				if (!snapshotSender.SinglePhaseTransfer(source, seedSource, target, operation.OnUpdateProgress, () => operation.ShouldAbort, isRepartitioning: true, operation.SourceFragIndex, operation.TargetFragIndex, operation.Reason))
				{
					operation.OnAborted();
					return;
				}
			}
			else if (!snapshotSender.SinglePhaseTransfer(source, seedSource, target, operation.OnUpdateProgress, () => operation.ShouldAbort, operation.Reason))
			{
				operation.OnAborted();
				return;
			}
		}
		catch (SnapshotTransferException failure)
		{
			operation.OnFailure(failure);
			return;
		}
		operation.OnSuccess();
	}

	public ISeedingWork BeginSeed(string source, ISeedTarget target, int sourceFragIndex, int targetFragIndex, FailureCode reason)
	{
		SeedOperation seedOperation = new SeedOperation();
		seedOperation.Source = source;
		seedOperation.Target = target;
		seedOperation.SourceFragIndex = sourceFragIndex;
		seedOperation.TargetFragIndex = targetFragIndex;
		seedOperation.Reason = reason;
		SeedOperation seedOperation2 = seedOperation;
		reactor.RunAsync(seedOperation2);
		return (ISeedingWork)(object)seedOperation2;
	}

	public ISeedingWork BeginSeed(string source, ISeedTarget target, FailureCode reason)
	{
		return BeginSeed(source, target, -1, -1, reason);
	}

	private void ErrorHandler(SeedOperation operation, Exception e)
	{
		ULS.SendTraceTag(2401564u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Got error while processing seed connection (failing component)", e));
		((IComponentManagerCommon)manager).Fail("Error while processing seed connection", e);
	}

	internal bool Abort(TimeSpan timeout)
	{
		return reactor.CloseAbortAndWait(timeout);
	}

	internal bool Wait(TimeSpan timeout)
	{
		return reactor.CloseAndWait(timeout);
	}
}
