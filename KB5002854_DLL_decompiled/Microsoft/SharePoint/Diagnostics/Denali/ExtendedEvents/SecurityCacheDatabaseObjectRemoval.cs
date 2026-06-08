using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SecurityCacheDatabaseObjectRemoval : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint SecurableClass { get; set; }

	public uint SecurableId { get; set; }

	public override string EventName => "sqlserver.security_cache_database_object_removal";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			SecurableClass = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			SecurableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
