using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "GeocodeLocation", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class GeocodeLocation : Location
{
	[OptionalField]
	private string CalculationMethodField;

	[DataMember]
	public string CalculationMethod
	{
		get
		{
			return CalculationMethodField;
		}
		set
		{
			if (!object.ReferenceEquals(CalculationMethodField, value))
			{
				CalculationMethodField = value;
				RaisePropertyChanged("CalculationMethod");
			}
		}
	}
}
