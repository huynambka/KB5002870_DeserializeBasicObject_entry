using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ImageryMetadataResult", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[KnownType(typeof(ImageryMetadataBirdseyeResult))]
[Serializable]
public class ImageryMetadataResult : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private SizeOfint ImageSizeField;

	[OptionalField]
	private string ImageUriField;

	[OptionalField]
	private string[] ImageUriSubdomainsField;

	[OptionalField]
	private ImageryProvider[] ImageryProvidersField;

	[OptionalField]
	private RangeOfdateTime VintageField;

	[OptionalField]
	private RangeOfint ZoomRangeField;

	[Browsable(false)]
	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public SizeOfint ImageSize
	{
		get
		{
			return ImageSizeField;
		}
		set
		{
			if (!object.ReferenceEquals(ImageSizeField, value))
			{
				ImageSizeField = value;
				RaisePropertyChanged("ImageSize");
			}
		}
	}

	[DataMember]
	public string ImageUri
	{
		get
		{
			return ImageUriField;
		}
		set
		{
			if (!object.ReferenceEquals(ImageUriField, value))
			{
				ImageUriField = value;
				RaisePropertyChanged("ImageUri");
			}
		}
	}

	[DataMember]
	public string[] ImageUriSubdomains
	{
		get
		{
			return ImageUriSubdomainsField;
		}
		set
		{
			if (!object.ReferenceEquals(ImageUriSubdomainsField, value))
			{
				ImageUriSubdomainsField = value;
				RaisePropertyChanged("ImageUriSubdomains");
			}
		}
	}

	[DataMember]
	public ImageryProvider[] ImageryProviders
	{
		get
		{
			return ImageryProvidersField;
		}
		set
		{
			if (!object.ReferenceEquals(ImageryProvidersField, value))
			{
				ImageryProvidersField = value;
				RaisePropertyChanged("ImageryProviders");
			}
		}
	}

	[DataMember]
	public RangeOfdateTime Vintage
	{
		get
		{
			return VintageField;
		}
		set
		{
			if (!object.ReferenceEquals(VintageField, value))
			{
				VintageField = value;
				RaisePropertyChanged("Vintage");
			}
		}
	}

	[DataMember]
	public RangeOfint ZoomRange
	{
		get
		{
			return ZoomRangeField;
		}
		set
		{
			if (!object.ReferenceEquals(ZoomRangeField, value))
			{
				ZoomRangeField = value;
				RaisePropertyChanged("ZoomRange");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
