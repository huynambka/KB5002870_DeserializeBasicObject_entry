using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR;

internal class SPUserTrackedItemSyncJobPayload
{
	public DateTime TimeInitiallyScheduled { get; set; }

	public int RunCount { get; set; }

	public int WaitTimeBeforeNextRun { get; set; }

	public SPUserTrackedItemSyncJobPayload()
	{
		WaitTimeBeforeNextRun = 360;
	}

	internal static SPUserTrackedItemSyncJobPayload Deserialize(string text)
	{
		return JsonConvert.DeserializeObject<SPUserTrackedItemSyncJobPayload>(text);
	}

	internal string Serialize()
	{
		return JsonConvert.SerializeObject((object)this);
	}
}
