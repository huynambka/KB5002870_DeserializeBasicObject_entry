using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrApplyVlfheader : SqlDenaliExtendedEvent
{
	public ulong LogBlockId { get; set; }

	public ushort FileId { get; set; }

	public Guid HadrDatabaseId { get; set; }

	public override string EventName => "sqlserver.hadr_apply_vlfheader";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			HadrDatabaseId = Guid.Parse(value);
			break;
		}
	}
}
