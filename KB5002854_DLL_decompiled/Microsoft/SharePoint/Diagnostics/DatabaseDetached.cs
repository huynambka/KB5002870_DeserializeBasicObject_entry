using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class DatabaseDetached : SqlExtendedEvent
{
	public ushort DatabaseId { get; set; }

	public override string EventName => "sqlserver.database_detached";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
	}
}
