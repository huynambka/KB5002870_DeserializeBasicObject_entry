using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class CheckpointEnd : SqlExtendedEvent
{
	public ushort DatabaseId { get; set; }

	public override string EventName => "sqlserver.checkpoint_end";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
	}
}
