using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ImageryMetadataOptions", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ImageryMetadataOptions : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Heading HeadingField;

	[OptionalField]
	private Location LocationField;

	[OptionalField]
	private bool ReturnImageryProvidersField;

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
	public Location Location
	{
		get
		{
			return LocationField;
		}
		set
		{
			if (!object.ReferenceEquals(LocationField, value))
			{
				LocationField = value;
				RaisePropertyChanged("Location");
			}
		}
	}

	[DataMember]
	public bool ReturnImageryProviders
	{
		get
		{
			return ReturnImageryProvidersField;
		}
		set
		{
			if (!ReturnImageryProvidersField.Equals(value))
			{
				ReturnImageryProvidersField = value;
				RaisePropertyChanged("ReturnImageryProviders");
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
