using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "MapUriResponse", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class MapUriResponse : ResponseBase
{
	[OptionalField]
	private string UriField;

	[DataMember]
	public string Uri
	{
		get
		{
			return UriField;
		}
		set
		{
			if (!object.ReferenceEquals(UriField, value))
			{
				UriField = value;
				RaisePropertyChanged("Uri");
			}
		}
	}
}
