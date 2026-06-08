using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ImageryMetadataRequest", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ImageryMetadataRequest : RequestBase
{
	[OptionalField]
	private ImageryMetadataOptions OptionsField;

	[OptionalField]
	private MapStyle StyleField;

	[DataMember]
	public ImageryMetadataOptions Options
	{
		get
		{
			return OptionsField;
		}
		set
		{
			if (!object.ReferenceEquals(OptionsField, value))
			{
				OptionsField = value;
				RaisePropertyChanged("Options");
			}
		}
	}

	[DataMember]
	public MapStyle Style
	{
		get
		{
			return StyleField;
		}
		set
		{
			if (!StyleField.Equals(value))
			{
				StyleField = value;
				RaisePropertyChanged("Style");
			}
		}
	}
}
