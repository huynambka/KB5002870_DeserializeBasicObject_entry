using System;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class WebPartDataSet
{
	public abstract int Count { get; }

	public abstract int Index { get; set; }

	public abstract Guid StorageKey { get; }

	public abstract string ZoneId { get; }

	public abstract int PartOrder { get; }

	public abstract WebPartType WebPartType { get; set; }

	public abstract string ID { get; }

	public abstract string Source { get; }

	public abstract byte[] AllUsersProperties { get; set; }

	public abstract byte[] PerUserProperties { get; set; }

	public abstract WebPartDataOrigin DataOrigin { get; }
}
