using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "Rectangle", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class Rectangle : ShapeBase
{
	[OptionalField]
	private Location NortheastField;

	[OptionalField]
	private Location SouthwestField;

	[DataMember]
	public Location Northeast
	{
		get
		{
			return NortheastField;
		}
		set
		{
			if (!object.ReferenceEquals(NortheastField, value))
			{
				NortheastField = value;
				RaisePropertyChanged("Northeast");
			}
		}
	}

	[DataMember]
	public Location Southwest
	{
		get
		{
			return SouthwestField;
		}
		set
		{
			if (!object.ReferenceEquals(SouthwestField, value))
			{
				SouthwestField = value;
				RaisePropertyChanged("Southwest");
			}
		}
	}
}
