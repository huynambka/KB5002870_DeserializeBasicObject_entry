using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SecurityCacheDatabaseTimestampIncrement : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public override string EventName => "sqlserver.security_cache_database_timestamp_increment";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
