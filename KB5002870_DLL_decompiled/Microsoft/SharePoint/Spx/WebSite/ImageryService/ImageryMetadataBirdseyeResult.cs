using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ImageryMetadataBirdseyeResult", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ImageryMetadataBirdseyeResult : ImageryMetadataResult
{
	[OptionalField]
	private Heading HeadingField;

	[OptionalField]
	private int TilesXField;

	[OptionalField]
	private int TilesYField;

	[DataMember]
	public Heading Heading
	{
		get
		{
			return HeadingField;
		}
		set
		{
			if (!object.ReferenceEquals(HeadingField, value))
			{
				HeadingField = value;
				RaisePropertyChanged("Heading");
			}
		}
	}

	[DataMember]
	public int TilesX
	{
		get
		{
			return TilesXField;
		}
		set
		{
			if (!TilesXField.Equals(value))
			{
				TilesXField = value;
				RaisePropertyChanged("TilesX");
			}
		}
	}

	[DataMember]
	public int TilesY
	{
		get
		{
			return TilesYField;
		}
		set
		{
			if (!TilesYField.Equals(value))
			{
				TilesYField = value;
				RaisePropertyChanged("TilesY");
			}
		}
	}
}
