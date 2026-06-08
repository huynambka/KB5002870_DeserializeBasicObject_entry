using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "RouteRequest", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class RouteRequest : RequestBase
{
	[OptionalField]
	private RouteOptions OptionsField;

	[OptionalField]
	private Waypoint[] WaypointsField;

	[DataMember]
	public RouteOptions Options
	{
		get
		{
			return OptionsField;
		}
		set
		{
			if (!object.ReferenceEquals(OptionsField, value))
			{
				OptionsField = value;
				RaisePropertyChanged("Options");
			}
		}
	}

	[DataMember]
	public Waypoint[] Waypoints
	{
		get
		{
			return WaypointsField;
		}
		set
		{
			if (!object.ReferenceEquals(WaypointsField, value))
			{
				WaypointsField = value;
				RaisePropertyChanged("Waypoints");
			}
		}
	}
}
