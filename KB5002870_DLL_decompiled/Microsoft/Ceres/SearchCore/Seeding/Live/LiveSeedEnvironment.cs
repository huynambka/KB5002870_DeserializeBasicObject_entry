using System;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Common.Utils.LogFront.Uls;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Live;

internal sealed class LiveSeedEnvironment
{
	internal string IndexSystemName { get; private set; }

	internal IPath Directory { get; private set; }

	internal ISeedIo SeedIo { get; set; }

	internal IWorkerMonitor WorkerMonitor { get; set; }

	internal IClock Clock { get; set; }

	internal TimeSpan PollCompletePeriod { get; set; }

	internal TimeSpan WaitForAbortTimeout { get; set; }

	internal TimeSpan WaitForCompletionTimeout { get; set; }

	internal ISeedTarget BackupTarget { get; set; }

	internal ILogFront Log { get; set; }

	internal LiveSeedEnvironment(string indexSystemName, IPath basePath, ISeedIo io)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		IndexSystemName = Verify.NotNull<string>(indexSystemName);
		Directory = Verify.NotNull<IPath>(basePath).Combine("liveseed");
		SeedIo = Verify.NotNull<ISeedIo>(io);
		WorkerMonitor = (IWorkerMonitor)new DefaultWorkerMonitor();
		Clock = (IClock)new SystemClock();
		PollCompletePeriod = TimeSpan.FromMilliseconds(100.0);
		WaitForAbortTimeout = TimeSpan.FromMinutes(5.0);
		WaitForCompletionTimeout = TimeSpan.FromHours(1.0);
		Log = new UlsLogFactory((IClock)null).CreateLogger((LogCategory)0, IndexSystemName);
	}

	internal ISeedTarget CreateBackupTarget()
	{
		return (ISeedTarget)(((object)BackupTarget) ?? ((object)new BackupDirectoryTarget(Directory, IndexSystemName, validateTransfers: false, SeedIo)));
	}
}
