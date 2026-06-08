using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "SearchResultBase", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[KnownType(typeof(BusinessSearchResult))]
[KnownType(typeof(CommunityContentSearchResult))]
[KnownType(typeof(PersonSearchResult))]
[Serializable]
public class SearchResultBase : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private double DistanceField;

	[OptionalField]
	private string IdField;

	[OptionalField]
	private LocationData LocationDataField;

	[OptionalField]
	private string NameField;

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
	public double Distance
	{
		get
		{
			return DistanceField;
		}
		set
		{
			if (!DistanceField.Equals(value))
			{
				DistanceField = value;
				RaisePropertyChanged("Distance");
			}
		}
	}

	[DataMember]
	public string Id
	{
		get
		{
			return IdField;
		}
		set
		{
			if (!object.ReferenceEquals(IdField, value))
			{
				IdField = value;
				RaisePropertyChanged("Id");
			}
		}
	}

	[DataMember]
	public LocationData LocationData
	{
		get
		{
			return LocationDataField;
		}
		set
		{
			if (!object.ReferenceEquals(LocationDataField, value))
			{
				LocationDataField = value;
				RaisePropertyChanged("LocationData");
			}
		}
	}

	[DataMember]
	public string Name
	{
		get
		{
			return NameField;
		}
		set
		{
			if (!object.ReferenceEquals(NameField, value))
			{
				NameField = value;
				RaisePropertyChanged("Name");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
