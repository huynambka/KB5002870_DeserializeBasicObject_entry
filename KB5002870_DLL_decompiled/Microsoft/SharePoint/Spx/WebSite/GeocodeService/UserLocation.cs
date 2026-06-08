using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "UserLocation", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class UserLocation : Location
{
	[OptionalField]
	private Confidence ConfidenceField;

	[DataMember]
	public Confidence Confidence
	{
		get
		{
			return ConfidenceField;
		}
		set
		{
			if (!ConfidenceField.Equals(value))
			{
				ConfidenceField = value;
				RaisePropertyChanged("Confidence");
			}
		}
	}
}
