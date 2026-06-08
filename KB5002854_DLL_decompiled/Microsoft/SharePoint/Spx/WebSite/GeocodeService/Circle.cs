using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "Circle", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class Circle : ShapeBase
{
	[OptionalField]
	private Location CenterField;

	[OptionalField]
	private DistanceUnit DistanceUnitField;

	[OptionalField]
	private double RadiusField;

	[DataMember]
	public Location Center
	{
		get
		{
			return CenterField;
		}
		set
		{
			if (!object.ReferenceEquals(CenterField, value))
			{
				CenterField = value;
				RaisePropertyChanged("Center");
			}
		}
	}

	[DataMember]
	public DistanceUnit DistanceUnit
	{
		get
		{
			return DistanceUnitField;
		}
		set
		{
			if (!DistanceUnitField.Equals(value))
			{
				DistanceUnitField = value;
				RaisePropertyChanged("DistanceUnit");
			}
		}
	}

	[DataMember]
	public double Radius
	{
		get
		{
			return RadiusField;
		}
		set
		{
			if (!RadiusField.Equals(value))
			{
				RadiusField = value;
				RaisePropertyChanged("Radius");
			}
		}
	}
}
