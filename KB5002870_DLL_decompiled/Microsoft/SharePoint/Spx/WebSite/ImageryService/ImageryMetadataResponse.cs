using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ImageryMetadataResponse", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ImageryMetadataResponse : ResponseBase
{
	[OptionalField]
	private ImageryMetadataResult[] ResultsField;

	[DataMember]
	public ImageryMetadataResult[] Results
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
