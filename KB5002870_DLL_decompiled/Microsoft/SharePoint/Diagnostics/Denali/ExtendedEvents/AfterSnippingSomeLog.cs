using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AfterSnippingSomeLog : SqlDenaliExtendedEvent
{
	public ushort DatabaseId { get; set; }

	public override string EventName => "sqlserver.after_snipping_some_log";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
	}
}
