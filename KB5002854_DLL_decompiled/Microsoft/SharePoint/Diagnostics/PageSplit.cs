using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class PageSplit : SqlExtendedEvent
{
	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public override string EventName => "sqlserver.page_split";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
