using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "Parse", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class Parse : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Address AddressField;

	[OptionalField]
	private string KeywordField;

	[OptionalField]
	private string LandmarkField;

	[OptionalField]
	private string LocationSeparatorField;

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
	public string Keyword
	{
		get
		{
			return KeywordField;
		}
		set
		{
			if (!object.ReferenceEquals(KeywordField, value))
			{
				KeywordField = value;
				RaisePropertyChanged("Keyword");
			}
		}
	}

	[DataMember]
	public string Landmark
	{
		get
		{
			return LandmarkField;
		}
		set
		{
			if (!object.ReferenceEquals(LandmarkField, value))
			{
				LandmarkField = value;
				RaisePropertyChanged("Landmark");
			}
		}
	}

	[DataMember]
	public string LocationSeparator
	{
		get
		{
			return LocationSeparatorField;
		}
		set
		{
			if (!object.ReferenceEquals(LocationSeparatorField, value))
			{
				LocationSeparatorField = value;
				RaisePropertyChanged("LocationSeparator");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
