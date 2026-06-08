using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "Flighting", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal class FlightingEvent : ServerEvent
{
	[DataMember(Name = "FeatureId")]
	public string FeatureId { get; set; }

	[DataMember(Name = "FlightId")]
	public string FlightId { get; set; }

	internal override Dictionary<string, object> Schema
	{
		get
		{
			Dictionary<string, object> schema = base.Schema;
			schema.Add("FeatureId", FeatureId);
			schema.Add("FlightId", FlightId);
			return schema;
		}
	}

	public FlightingEvent()
	{
	}

	public FlightingEvent(string featureId, string flightId)
	{
		FeatureId = featureId;
		FlightId = flightId;
	}
}
