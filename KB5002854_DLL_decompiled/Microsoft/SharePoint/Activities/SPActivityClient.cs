using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities;

internal sealed class SPActivityClient : ActivityForStore
{
	internal string ContentId { get; set; }

	internal string NavigationId { get; set; }

	internal string ContentOrigin { get; set; }

	internal string SubType => "None";

	internal DateTime? ExternalTime { get; set; }

	internal bool StoreFlag { get; set; }

	internal bool IsExternal { get; set; }

	internal SPActivityType ActivityType { get; set; }

	internal List<SPActivityType> ActivityTypes { get; set; }

	internal object ActivityValue { get; set; }

	internal int Int0 { get; set; }

	internal string Text0 { get; set; }

	internal string People { get; set; }

	internal List<SPActivityUser> Audience { get; set; }

	internal int? CommentId { get; set; }

	internal SPActivityClient(bool storeFlag)
	{
		StoreFlag = storeFlag;
	}

	internal SPActivityClient(object activityValue, SPActivityType activityType)
		: this(storeFlag: true)
	{
		ActivityValue = activityValue;
		ActivityType = activityType;
		IsExternal = false;
	}

	internal void SetExternalActivityProps(Guid deliveryId, string contentId, string externalTime, string navigationId)
	{
		base.DeliveryId = deliveryId;
		ContentId = contentId;
		NavigationId = navigationId;
		DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(externalTime);
		if (dateTimeOffset.Offset.Equals(TimeSpan.Zero))
		{
			ExternalTime = dateTimeOffset.UtcDateTime;
		}
		else if (dateTimeOffset.Offset.Equals(TimeZoneInfo.Local.GetUtcOffset(dateTimeOffset.DateTime)))
		{
			ExternalTime = DateTime.SpecifyKind(dateTimeOffset.DateTime, DateTimeKind.Local);
		}
		else
		{
			ExternalTime = dateTimeOffset.DateTime;
		}
		IsExternal = true;
	}

	internal void SetExternalActivityProps(Guid deliveryId, string contentId, string navigationId, DateTime? externalTime)
	{
		base.DeliveryId = deliveryId;
		ContentId = contentId;
		NavigationId = navigationId;
		ExternalTime = externalTime;
		IsExternal = true;
	}
}
