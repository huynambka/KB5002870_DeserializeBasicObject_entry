using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "UserProfile", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class UserProfile : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Heading CurrentHeadingField;

	[OptionalField]
	private UserLocation CurrentLocationField;

	[OptionalField]
	private DeviceType DeviceTypeField;

	[OptionalField]
	private DistanceUnit DistanceUnitField;

	[OptionalField]
	private string IPAddressField;

	[OptionalField]
	private ShapeBase MapViewField;

	[OptionalField]
	private SizeOfint ScreenSizeField;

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
	public Heading CurrentHeading
	{
		get
		{
			return CurrentHeadingField;
		}
		set
		{
			if (!object.ReferenceEquals(CurrentHeadingField, value))
			{
				CurrentHeadingField = value;
				RaisePropertyChanged("CurrentHeading");
			}
		}
	}

	[DataMember]
	public UserLocation CurrentLocation
	{
		get
		{
			return CurrentLocationField;
		}
		set
		{
			if (!object.ReferenceEquals(CurrentLocationField, value))
			{
				CurrentLocationField = value;
				RaisePropertyChanged("CurrentLocation");
			}
		}
	}

	[DataMember]
	public DeviceType DeviceType
	{
		get
		{
			return DeviceTypeField;
		}
		set
		{
			if (!DeviceTypeField.Equals(value))
			{
				DeviceTypeField = value;
				RaisePropertyChanged("DeviceType");
			}
		}
	}

	[DataMember]
	public DistanceUnit DistanceUnit
	{
		get
		{
			return DistanceUnitField;
		}
		set
		{
			if (!DistanceUnitField.Equals(value))
			{
				DistanceUnitField = value;
				RaisePropertyChanged("DistanceUnit");
			}
		}
	}

	[DataMember]
	public string IPAddress
	{
		get
		{
			return IPAddressField;
		}
		set
		{
			if (!object.ReferenceEquals(IPAddressField, value))
			{
				IPAddressField = value;
				RaisePropertyChanged("IPAddress");
			}
		}
	}

	[DataMember]
	public ShapeBase MapView
	{
		get
		{
			return MapViewField;
		}
		set
		{
			if (!object.ReferenceEquals(MapViewField, value))
			{
				MapViewField = value;
				RaisePropertyChanged("MapView");
			}
		}
	}

	[DataMember]
	public SizeOfint ScreenSize
	{
		get
		{
			return ScreenSizeField;
		}
		set
		{
			if (!object.ReferenceEquals(ScreenSizeField, value))
			{
				ScreenSizeField = value;
				RaisePropertyChanged("ScreenSize");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
