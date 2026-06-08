using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BadMemoryFixed : SqlDenaliExtendedEvent
{
	public ulong DatabaseId { get; set; }

	public string PageAddress { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public bool DirtyPage { get; set; }

	public string DatabaseName { get; set; }

	public string FilePath { get; set; }

	public override string EventName => "sqlserver.bad_memory_fixed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PageAddress = value;
			break;
		case 2:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DirtyPage = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DatabaseName = value;
			break;
		case 6:
			FilePath = value;
			break;
		}
	}
}
