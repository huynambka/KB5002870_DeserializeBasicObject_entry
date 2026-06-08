using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class PrefetchExtent : SqlExtendedEvent
{
	public ushort DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public uint ExtentId { get; set; }

	public override string EventName => "sqlserver.prefetch_extent";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ExtentId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
