using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class EndpointRecovery
{
	public enum Status
	{
		ReadyForAnalyze,
		Healthy,
		UnableToRepair,
		ReadyForCommit,
		Committed
	}

	private readonly CobaltEndpoint _source;

	private readonly CobaltEndpoint _dest;

	private StoreDoctor.RecoveredState _recovered;

	public Status TheStatus { get; private set; }

	public DoctorSettings Settings { get; private set; }

	public EndpointRecovery(CobaltEndpoint source, CobaltEndpoint dest, DoctorSettings doctorSettings)
	{
		_source = source;
		_dest = dest;
		Settings = doctorSettings ?? new DoctorSettings();
	}

	public void Analyze(Progress progress)
	{
		if (TheStatus != Status.ReadyForAnalyze)
		{
			throw new InvalidOperationException();
		}
		using (progress = Progress.Ensure(progress, "Repairing"))
		{
			CoreDump dump;
			using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(20), "Downloading source store"))
			{
				dump = Download(progress2);
			}
			if (!Settings.ForceRepair)
			{
				using Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(20), "Checking health");
				DumpAnalysis dumpAnalysis = DumpAnalysis.Create(dump, progress3);
				if (dumpAnalysis.IsHealthy)
				{
					TheStatus = Status.Healthy;
					return;
				}
			}
			using (Progress progress4 = progress.CreateChildProgress(new PercentageWorkValue(60), "Repairing"))
			{
				IList<StoreDoctor.RecoveredState> list = StoreDoctor.Recover(dump, Settings, progress4);
				if (list != null)
				{
					_recovered = list.FirstOrDefault();
				}
				if (_recovered == null)
				{
					TheStatus = Status.UnableToRepair;
					return;
				}
			}
			TheStatus = Status.ReadyForCommit;
		}
	}

	public void Commit(Progress progress, ulong roundtripSize = ulong.MaxValue)
	{
		if (TheStatus != Status.ReadyForCommit)
		{
			throw new InvalidOperationException();
		}
		using (progress = Progress.Ensure(progress, "Uploading"))
		{
			_recovered.Dump.StoreAsDataElements.Upload(_dest, progress, roundtripSize);
		}
		TheStatus = Status.Committed;
	}

	private CoreDump Download(Progress progress)
	{
		using (progress = Progress.Ensure(progress, "Downloading dump"))
		{
			CoreDump coreDump;
			using (Progress progress2 = progress.CreateChildProgress("Downloading current version"))
			{
				coreDump = CoreDump.DownloadFromEndpoint(_source, progress2, null, 0uL);
				if (!Settings.UseVersionHistoryData)
				{
					return coreDump;
				}
			}
			List<VersionToken> list;
			using (progress.CreateChildProgress(new PercentageWorkValue(10), "Getting version list"))
			{
				RequestBatch requestBatch = new RequestBatch();
				GetVersionListRequest getVersionListRequest = requestBatch.CreateRequest<GetVersionListRequest>();
				_source.ExecuteRequestBatchWithRetry(requestBatch, progress, 5, new TimeSpan(0, 0, 0, 2));
				list = getVersionListRequest.Output.Versions.Select((FileVersion x) => x.VersionToken).ToList();
			}
			List<HostBlobStoreDump.HostBlobStoreBlob> list2 = new List<HostBlobStoreDump.HostBlobStoreBlob>();
			using (Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(100), "Downloading versions"))
			{
				int num = 100 / list.Count;
				foreach (VersionToken item in list)
				{
					using Progress progress4 = progress3.CreateChildProgress(new PercentageWorkValue(checked((uint)num)), "Downloading dump for version");
					CoreDump coreDump2 = CoreDump.DownloadFromEndpoint(_source, progress4, null, 0uL, item);
					if (coreDump2 is HostBlobStoreDump)
					{
						list2.AddRange(((HostBlobStoreDump)coreDump2).AllHostBlobs);
						continue;
					}
					throw new MissingCodeException();
				}
			}
			if (coreDump is HostBlobStoreDump)
			{
				HostBlobStoreDump hostBlobStoreDump = (HostBlobStoreDump)coreDump;
				return new HostBlobStoreDump(hostBlobStoreDump.AllHostBlobs.Concat(list2), hostBlobStoreDump.HostBlobStoreIds.StoreBsn);
			}
			throw new MissingCodeException();
		}
	}
}
