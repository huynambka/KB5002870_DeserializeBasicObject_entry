using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "Polygon", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class Polygon : ShapeBase
{
	[OptionalField]
	private Location[] VerticesField;

	[DataMember]
	public Location[] Vertices
	{
		get
		{
			return VerticesField;
		}
		set
		{
			if (!object.ReferenceEquals(VerticesField, value))
			{
				VerticesField = value;
				RaisePropertyChanged("Vertices");
			}
		}
	}
}
