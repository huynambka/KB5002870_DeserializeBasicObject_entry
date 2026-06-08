using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "LocationData", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class LocationData : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Confidence ConfidenceField;

	[OptionalField]
	private GeocodeLocation[] LocationsField;

	[OptionalField]
	private string[] MatchCodesField;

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
	public Confidence Confidence
	{
		get
		{
			return ConfidenceField;
		}
		set
		{
			if (!ConfidenceField.Equals(value))
			{
				ConfidenceField = value;
				RaisePropertyChanged("Confidence");
			}
		}
	}

	[DataMember]
	public GeocodeLocation[] Locations
	{
		get
		{
			return LocationsField;
		}
		set
		{
			if (!object.ReferenceEquals(LocationsField, value))
			{
				LocationsField = value;
				RaisePropertyChanged("Locations");
			}
		}
	}

	[DataMember]
	public string[] MatchCodes
	{
		get
		{
			return MatchCodesField;
		}
		set
		{
			if (!object.ReferenceEquals(MatchCodesField, value))
			{
				MatchCodesField = value;
				RaisePropertyChanged("MatchCodes");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
