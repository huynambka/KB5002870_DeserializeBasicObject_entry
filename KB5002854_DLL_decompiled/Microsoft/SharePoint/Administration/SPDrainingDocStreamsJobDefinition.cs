using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("1F115982-742A-468B-9ACE-046C5E9B3656")]
internal class SPDrainingDocStreamsJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-drain-docstreams-abs";

	private DateTime ExpectedEndTime;

	private SPABSHashChecker AbsHashChecker;

	public override string DisplayName => "DrainInlineStreams";

	public override string Description => "job to move the inline streams to abs";

	public SPDrainingDocStreamsJobDefinition()
	{
	}

	public SPDrainingDocStreamsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		if (!SPRemoteBlobStorageSettings.AbsEnabled)
		{
			ULS.SendTraceTag(5894922u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining job enabled, but we are unable to get an AbsBlobStore.");
			return;
		}
		if (SPFarm.Local.ServerDebugFlags.Contains(6015))
		{
			ULS.SendTraceTag(19994439u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Someone enabled the leave content in during drain debug flag!");
			throw new SPException("Someone enabled the leave content in during drain debug flag!");
		}
		using (AbsHashChecker = new SPABSHashChecker())
		{
			ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			base.Execute(jobState);
		}
		AbsHashChecker = null;
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (!jobState.ShouldStop)
		{
			if (DateTime.Now > ExpectedEndTime)
			{
				jobState?.Pause();
			}
			else
			{
				contentDatabase.DrainStreamsToABSStore(AbsHashChecker, base.FetchLimit, jobState);
			}
		}
	}
}
