using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "GeocodeResponse", Namespace = "http://dev.virtualearth.net/webservices/v1/geocode")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class GeocodeResponse : ResponseBase
{
	[OptionalField]
	private GeocodeResult[] ResultsField;

	[DataMember]
	public GeocodeResult[] Results
	{
		get
		{
			return ResultsField;
		}
		set
		{
			if (!object.ReferenceEquals(ResultsField, value))
			{
				ResultsField = value;
				RaisePropertyChanged("Results");
			}
		}
	}
}
