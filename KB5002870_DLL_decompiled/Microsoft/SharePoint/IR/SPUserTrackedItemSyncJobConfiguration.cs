using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR;

internal class SPUserTrackedItemSyncJobConfiguration
{
	private const string ConfigurationKey = "_VTI_IR_SyncJobConfiguration";

	private int minTimeInMinutesBetweenRuns = 360;

	private int maxTimeInMinutesBetweenRuns = 5760;

	private int inaccessibleReferenceTTLInMinutes = 43200;

	private int maxRunPerWorkItem = 10;

	internal static readonly SPUserTrackedItemSyncJobConfiguration Default = new SPUserTrackedItemSyncJobConfiguration();

	public int MinTimeInMinutesBetweenRuns
	{
		get
		{
			return minTimeInMinutesBetweenRuns;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("value", "MinTimeInMinutesBetweenRuns cannot be less than 1 minute.");
			}
			minTimeInMinutesBetweenRuns = value;
		}
	}

	public int MaxTimeInMinutesBetweenRuns
	{
		get
		{
			return maxTimeInMinutesBetweenRuns;
		}
		set
		{
			if (value < 1440)
			{
				throw new ArgumentOutOfRangeException("value", "MaxTimeInMinutesBetweenRuns cannot be less than 1440 minutes.");
			}
			maxTimeInMinutesBetweenRuns = value;
		}
	}

	public int MaxRunPerWorkItem
	{
		get
		{
			return maxRunPerWorkItem;
		}
		set
		{
			maxRunPerWorkItem = value;
		}
	}

	public int InaccessibleReferenceTTLInMinutes
	{
		get
		{
			return inaccessibleReferenceTTLInMinutes;
		}
		set
		{
			inaccessibleReferenceTTLInMinutes = value;
		}
	}

	public static SPUserTrackedItemSyncJobConfiguration GetConfiguration()
	{
		return GetConfiguration(SPFarm.Local.InitializationSettings);
	}

	internal static SPUserTrackedItemSyncJobConfiguration GetConfiguration(Dictionary<string, string> initializationSettings)
	{
		try
		{
			if (initializationSettings.TryGetValue("_VTI_IR_SyncJobConfiguration", out var value) && !string.IsNullOrWhiteSpace(value))
			{
				return Deserialize(value);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36284191u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot parse the configuration for tracked item sync job. Error: {0}", ex);
		}
		return new SPUserTrackedItemSyncJobConfiguration();
	}

	internal static SPUserTrackedItemSyncJobConfiguration Deserialize(string text)
	{
		return JsonConvert.DeserializeObject<SPUserTrackedItemSyncJobConfiguration>(text);
	}

	internal string Searilize()
	{
		return JsonConvert.SerializeObject((object)this);
	}
}
