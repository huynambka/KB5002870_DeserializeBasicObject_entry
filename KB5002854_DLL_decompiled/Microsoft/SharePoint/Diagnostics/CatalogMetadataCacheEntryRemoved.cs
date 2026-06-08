using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class CatalogMetadataCacheEntryRemoved : SqlExtendedEvent
{
	public ulong Count { get; set; }

	public ushort DatabaseId { get; set; }

	public override string EventName => "sqlserver.catalog_metadata_cache_entry_removed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
