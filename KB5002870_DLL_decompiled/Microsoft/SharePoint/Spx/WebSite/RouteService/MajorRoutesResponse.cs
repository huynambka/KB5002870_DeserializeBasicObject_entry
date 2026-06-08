using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "MajorRoutesResponse", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class MajorRoutesResponse : ResponseBase
{
	[OptionalField]
	private RouteResult[] RoutesField;

	[OptionalField]
	private Waypoint[] StartingPointsField;

	[DataMember]
	public RouteResult[] Routes
	{
		get
		{
			return RoutesField;
		}
		set
		{
			if (!object.ReferenceEquals(RoutesField, value))
			{
				RoutesField = value;
				RaisePropertyChanged("Routes");
			}
		}
	}

	[DataMember]
	public Waypoint[] StartingPoints
	{
		get
		{
			return StartingPointsField;
		}
		set
		{
			if (!object.ReferenceEquals(StartingPointsField, value))
			{
				StartingPointsField = value;
				RaisePropertyChanged("StartingPoints");
			}
		}
	}
}
