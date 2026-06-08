using System;

namespace Microsoft.SharePoint.Activities;

internal abstract class ActivityForStore
{
	public Guid? DeliveryId { get; set; }

	public string SerializedProperties { get; set; }
}
