using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "SearchPoint", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class SearchPoint : ShapeBase
{
	[OptionalField]
	private Location PointField;

	[DataMember]
	public Location Point
	{
		get
		{
			return PointField;
		}
		set
		{
			if (!object.ReferenceEquals(PointField, value))
			{
				PointField = value;
				RaisePropertyChanged("Point");
			}
		}
	}
}
