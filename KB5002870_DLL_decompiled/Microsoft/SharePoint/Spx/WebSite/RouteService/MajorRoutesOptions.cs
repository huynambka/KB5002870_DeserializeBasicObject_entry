using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "MajorRoutesOptions", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class MajorRoutesOptions : RouteOptions
{
	[OptionalField]
	private bool ReturnRoutesField;

	[DataMember]
	public bool ReturnRoutes
	{
		get
		{
			return ReturnRoutesField;
		}
		set
		{
			if (!ReturnRoutesField.Equals(value))
			{
				ReturnRoutesField = value;
				RaisePropertyChanged("ReturnRoutes");
			}
		}
	}
}
