using System;

namespace Microsoft.SharePoint.Administration;

internal class SPExtensionMapCacheLogEntry
{
	public DateTime TimeStamp { get; set; }

	public SPExtensionMapCacheActivity Activity { get; set; }

	public string ProcessName { get; set; }

	public int ProcessId { get; set; }

	public int ThreadId { get; set; }

	public Guid SiteSubscriptionId { get; set; }

	public string Data1 { get; set; }

	public string Data2 { get; set; }

	public static SPExtensionMapCacheLogEntry Parse(string s)
	{
		SPExtensionMapCacheLogEntry sPExtensionMapCacheLogEntry = new SPExtensionMapCacheLogEntry();
		string[] array = s.Split(new char[3] { '\t', '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
		DateTime.TryParse(array[0], out var result);
		sPExtensionMapCacheLogEntry.TimeStamp = result;
		sPExtensionMapCacheLogEntry.ProcessName = array[1].Trim();
		sPExtensionMapCacheLogEntry.ProcessId = int.Parse(array[2]);
		sPExtensionMapCacheLogEntry.ThreadId = int.Parse(array[3]);
		Enum.TryParse<SPExtensionMapCacheActivity>(array[4], out var result2);
		sPExtensionMapCacheLogEntry.Activity = result2;
		Guid.TryParse(array[5], out var result3);
		sPExtensionMapCacheLogEntry.SiteSubscriptionId = result3;
		if (array.Length > 6)
		{
			sPExtensionMapCacheLogEntry.Data1 = array[6];
		}
		if (array.Length > 7)
		{
			sPExtensionMapCacheLogEntry.Data2 = array[7];
		}
		return sPExtensionMapCacheLogEntry;
	}

	public override string ToString()
	{
		return $"[{TimeStamp}][{ProcessName}][{ProcessId}][{ThreadId}][{Activity}][{SiteSubscriptionId}][{((Data1 == null) ? string.Empty : Data1)}][{((Data2 == null) ? string.Empty : Data2)}]";
	}
}
