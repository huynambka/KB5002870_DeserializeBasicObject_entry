using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "Location", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[KnownType(typeof(GeocodeLocation))]
[KnownType(typeof(UserLocation))]
[Serializable]
public class Location : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private double AltitudeField;

	[OptionalField]
	private double LatitudeField;

	[OptionalField]
	private double LongitudeField;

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
	public double Altitude
	{
		get
		{
			return AltitudeField;
		}
		set
		{
			if (!AltitudeField.Equals(value))
			{
				AltitudeField = value;
				RaisePropertyChanged("Altitude");
			}
		}
	}

	[DataMember]
	public double Latitude
	{
		get
		{
			return LatitudeField;
		}
		set
		{
			if (!LatitudeField.Equals(value))
			{
				LatitudeField = value;
				RaisePropertyChanged("Latitude");
			}
		}
	}

	[DataMember]
	public double Longitude
	{
		get
		{
			return LongitudeField;
		}
		set
		{
			if (!LongitudeField.Equals(value))
			{
				LongitudeField = value;
				RaisePropertyChanged("Longitude");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
