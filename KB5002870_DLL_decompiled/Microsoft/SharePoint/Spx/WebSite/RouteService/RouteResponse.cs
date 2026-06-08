using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "RouteResponse", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class RouteResponse : ResponseBase
{
	[OptionalField]
	private RouteResult ResultField;

	[DataMember]
	public RouteResult Result
	{
		get
		{
			return ResultField;
		}
		set
		{
			if (!object.ReferenceEquals(ResultField, value))
			{
				ResultField = value;
				RaisePropertyChanged("Result");
			}
		}
	}
}
