using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CatalogMetadataCacheEntryUnpinned : SqlDenaliExtendedEvent
{
	public ulong Count { get; set; }

	public uint DatabaseId { get; set; }

	public override string EventName => "sqlserver.catalog_metadata_cache_entry_unpinned";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
