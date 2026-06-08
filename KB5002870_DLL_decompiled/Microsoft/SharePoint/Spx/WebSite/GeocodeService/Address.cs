using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "Address", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class Address : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string AddressLineField;

	[OptionalField]
	private string AdminDistrictField;

	[OptionalField]
	private string CountryRegionField;

	[OptionalField]
	private string DistrictField;

	[OptionalField]
	private string FormattedAddressField;

	[OptionalField]
	private string LocalityField;

	[OptionalField]
	private string PostalCodeField;

	[OptionalField]
	private string PostalTownField;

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
	public string AddressLine
	{
		get
		{
			return AddressLineField;
		}
		set
		{
			if (!object.ReferenceEquals(AddressLineField, value))
			{
				AddressLineField = value;
				RaisePropertyChanged("AddressLine");
			}
		}
	}

	[DataMember]
	public string AdminDistrict
	{
		get
		{
			return AdminDistrictField;
		}
		set
		{
			if (!object.ReferenceEquals(AdminDistrictField, value))
			{
				AdminDistrictField = value;
				RaisePropertyChanged("AdminDistrict");
			}
		}
	}

	[DataMember]
	public string CountryRegion
	{
		get
		{
			return CountryRegionField;
		}
		set
		{
			if (!object.ReferenceEquals(CountryRegionField, value))
			{
				CountryRegionField = value;
				RaisePropertyChanged("CountryRegion");
			}
		}
	}

	[DataMember]
	public string District
	{
		get
		{
			return DistrictField;
		}
		set
		{
			if (!object.ReferenceEquals(DistrictField, value))
			{
				DistrictField = value;
				RaisePropertyChanged("District");
			}
		}
	}

	[DataMember]
	public string FormattedAddress
	{
		get
		{
			return FormattedAddressField;
		}
		set
		{
			if (!object.ReferenceEquals(FormattedAddressField, value))
			{
				FormattedAddressField = value;
				RaisePropertyChanged("FormattedAddress");
			}
		}
	}

	[DataMember]
	public string Locality
	{
		get
		{
			return LocalityField;
		}
		set
		{
			if (!object.ReferenceEquals(LocalityField, value))
			{
				LocalityField = value;
				RaisePropertyChanged("Locality");
			}
		}
	}

	[DataMember]
	public string PostalCode
	{
		get
		{
			return PostalCodeField;
		}
		set
		{
			if (!object.ReferenceEquals(PostalCodeField, value))
			{
				PostalCodeField = value;
				RaisePropertyChanged("PostalCode");
			}
		}
	}

	[DataMember]
	public string PostalTown
	{
		get
		{
			return PostalTownField;
		}
		set
		{
			if (!object.ReferenceEquals(PostalTownField, value))
			{
				PostalTownField = value;
				RaisePropertyChanged("PostalTown");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
