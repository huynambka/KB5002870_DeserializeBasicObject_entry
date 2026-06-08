using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "MajorRoutesRequest", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class MajorRoutesRequest : RequestBase
{
	[OptionalField]
	private Waypoint DestinationField;

	[OptionalField]
	private MajorRoutesOptions OptionsField;

	[DataMember]
	public Waypoint Destination
	{
		get
		{
			return DestinationField;
		}
		set
		{
			if (!object.ReferenceEquals(DestinationField, value))
			{
				DestinationField = value;
				RaisePropertyChanged("Destination");
			}
		}
	}

	[DataMember]
	public MajorRoutesOptions Options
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
}
