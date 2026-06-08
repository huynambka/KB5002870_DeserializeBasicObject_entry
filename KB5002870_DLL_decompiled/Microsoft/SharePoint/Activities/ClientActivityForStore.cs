using System;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities;

internal sealed class ClientActivityForStore : ActivityForStore
{
	internal DateTime InternalTime { get; set; }

	internal ClientActivityForStore(Guid? deliveryId, string serializedProperties, DateTime activityTime)
	{
		base.DeliveryId = deliveryId;
		base.SerializedProperties = serializedProperties;
		InternalTime = activityTime;
	}

	internal void UpdateProperties(DateTime activityTime)
	{
		JObject val = JObject.Parse(base.SerializedProperties);
		if (val["HostTimestamp"] != null)
		{
			val["HostTimestamp"] = JToken.op_Implicit(activityTime.ToString("o"));
			base.SerializedProperties = ((object)val).ToString();
		}
		else
		{
			ULS.SendTraceTag(35726986u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ClientActivityForStore:UpdateProperties Missing field: {0}", "HostTimestamp");
		}
	}
}
