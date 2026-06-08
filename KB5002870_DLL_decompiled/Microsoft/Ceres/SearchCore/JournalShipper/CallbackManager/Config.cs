using System;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Common.Utils.LogFront.Uls;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

public sealed class Config
{
	internal IClock Clock { get; set; }

	internal TimeSpan WaitForReplicationStatusLogTimeout { get; set; }

	internal TimeSpan WaitForPrepareGenerationTimeout { get; set; }

	internal TimeSpan OptimisticLeaveBehindTimeout { get; set; }

	internal TimeSpan ProgressRequirementForCatchupWait { get; set; }

	internal TimeSpan WaitForCatchupReceiversTimeout { get; set; }

	internal string GenericLogPrefix { get; set; }

	internal ILogFactory LogFactory { get; set; }

	internal ISyncStatePusher SyncStatePusher { get; set; }

	internal Config(IClock clock, TimeSpan waitForPrepareGenerationTimeout, TimeSpan optimisticLeaveBehindTimeout)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		if (waitForPrepareGenerationTimeout < optimisticLeaveBehindTimeout)
		{
			optimisticLeaveBehindTimeout = waitForPrepareGenerationTimeout;
		}
		Clock = clock;
		WaitForReplicationStatusLogTimeout = TimeSpan.FromMinutes(1.0);
		WaitForPrepareGenerationTimeout = waitForPrepareGenerationTimeout;
		OptimisticLeaveBehindTimeout = optimisticLeaveBehindTimeout;
		ProgressRequirementForCatchupWait = TimeSpan.FromSeconds(5.0);
		WaitForCatchupReceiversTimeout = TimeSpan.FromSeconds(30.0);
		LogFactory = (ILogFactory)new UlsLogFactory((IClock)null);
	}

	internal ILogFront CreateLogger(LogCategory category)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return LogFactory.CreateLogger(category, GenericLogPrefix);
	}
}
