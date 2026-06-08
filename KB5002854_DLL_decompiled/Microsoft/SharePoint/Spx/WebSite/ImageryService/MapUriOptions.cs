using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "MapUriOptions", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class MapUriOptions : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string[] DisplayLayersField;

	[OptionalField]
	private SizeOfint ImageSizeField;

	[OptionalField]
	private ImageType ImageTypeField;

	[OptionalField]
	private bool PreventIconCollisionField;

	[OptionalField]
	private MapStyle StyleField;

	[OptionalField]
	private UriScheme UriSchemeField;

	[OptionalField]
	private int? ZoomLevelField;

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
	public string[] DisplayLayers
	{
		get
		{
			return DisplayLayersField;
		}
		set
		{
			if (!object.ReferenceEquals(DisplayLayersField, value))
			{
				DisplayLayersField = value;
				RaisePropertyChanged("DisplayLayers");
			}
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
	public ImageType ImageType
	{
		get
		{
			return ImageTypeField;
		}
		set
		{
			if (!ImageTypeField.Equals(value))
			{
				ImageTypeField = value;
				RaisePropertyChanged("ImageType");
			}
		}
	}

	[DataMember]
	public bool PreventIconCollision
	{
		get
		{
			return PreventIconCollisionField;
		}
		set
		{
			if (!PreventIconCollisionField.Equals(value))
			{
				PreventIconCollisionField = value;
				RaisePropertyChanged("PreventIconCollision");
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

	[DataMember]
	public UriScheme UriScheme
	{
		get
		{
			return UriSchemeField;
		}
		set
		{
			if (!UriSchemeField.Equals(value))
			{
				UriSchemeField = value;
				RaisePropertyChanged("UriScheme");
			}
		}
	}

	[DataMember]
	public int? ZoomLevel
	{
		get
		{
			return ZoomLevelField;
		}
		set
		{
			if (!ZoomLevelField.Equals(value))
			{
				ZoomLevelField = value;
				RaisePropertyChanged("ZoomLevel");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
