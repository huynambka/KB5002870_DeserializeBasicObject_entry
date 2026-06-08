using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "ItineraryWarningType", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
public enum ItineraryWarningType
{
	[EnumMember]
	Accident,
	[EnumMember]
	AdminDivisionChange,
	[EnumMember]
	BlockedRoad,
	[EnumMember]
	CheckTimetable,
	[EnumMember]
	Congestion,
	[EnumMember]
	CountryChange,
	[EnumMember]
	DisabledVehicle,
	[EnumMember]
	GateAccess,
	[EnumMember]
	GetOffTransit,
	[EnumMember]
	GetOnTransit,
	[EnumMember]
	IllegalUTurn,
	[EnumMember]
	MassTransit,
	[EnumMember]
	Miscellaneous,
	[EnumMember]
	NoIncident,
	[EnumMember]
	None,
	[EnumMember]
	Other,
	[EnumMember]
	OtherNews,
	[EnumMember]
	OtherTrafficIncidents,
	[EnumMember]
	PlannedEvent,
	[EnumMember]
	PrivateRoad,
	[EnumMember]
	RestrictedTurn,
	[EnumMember]
	RoadClosures,
	[EnumMember]
	RoadHazard,
	[EnumMember]
	ScheduledConstruction,
	[EnumMember]
	SeasonalClosures,
	[EnumMember]
	Tollbooth,
	[EnumMember]
	TollRoad,
	[EnumMember]
	TrafficFlow,
	[EnumMember]
	UnpavedRoad,
	[EnumMember]
	UnscheduledConstruction,
	[EnumMember]
	Weather
}
