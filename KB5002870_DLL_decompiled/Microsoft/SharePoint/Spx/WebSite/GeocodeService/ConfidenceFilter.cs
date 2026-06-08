using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "ConfidenceFilter", Namespace = "http://dev.virtualearth.net/webservices/v1/geocode")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ConfidenceFilter : FilterBase
{
	[OptionalField]
	private Confidence MinimumConfidenceField;

	[DataMember]
	public Confidence MinimumConfidence
	{
		get
		{
			return MinimumConfidenceField;
		}
		set
		{
			if (!MinimumConfidenceField.Equals(value))
			{
				MinimumConfidenceField = value;
				RaisePropertyChanged("MinimumConfidence");
			}
		}
	}
}
