using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "GeocodeResult", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class GeocodeResult : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Address AddressField;

	[OptionalField]
	private Rectangle BestViewField;

	[OptionalField]
	private Confidence ConfidenceField;

	[OptionalField]
	private string DisplayNameField;

	[OptionalField]
	private string EntityTypeField;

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
	public Address Address
	{
		get
		{
			return AddressField;
		}
		set
		{
			if (!object.ReferenceEquals(AddressField, value))
			{
				AddressField = value;
				RaisePropertyChanged("Address");
			}
		}
	}

	[DataMember]
	public Rectangle BestView
	{
		get
		{
			return BestViewField;
		}
		set
		{
			if (!object.ReferenceEquals(BestViewField, value))
			{
				BestViewField = value;
				RaisePropertyChanged("BestView");
			}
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
	public string DisplayName
	{
		get
		{
			return DisplayNameField;
		}
		set
		{
			if (!object.ReferenceEquals(DisplayNameField, value))
			{
				DisplayNameField = value;
				RaisePropertyChanged("DisplayName");
			}
		}
	}

	[DataMember]
	public string EntityType
	{
		get
		{
			return EntityTypeField;
		}
		set
		{
			if (!object.ReferenceEquals(EntityTypeField, value))
			{
				EntityTypeField = value;
				RaisePropertyChanged("EntityType");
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
