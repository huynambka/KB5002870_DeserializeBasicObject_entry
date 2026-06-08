using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class Address
{
	private string addressLineField;

	private string primaryCityField;

	private string secondaryCityField;

	private string subdivisionField;

	private string postalCodeField;

	private string countryRegionField;

	private string formattedAddressField;

	public string AddressLine
	{
		get
		{
			return addressLineField;
		}
		set
		{
			addressLineField = value;
		}
	}

	public string PrimaryCity
	{
		get
		{
			return primaryCityField;
		}
		set
		{
			primaryCityField = value;
		}
	}

	public string SecondaryCity
	{
		get
		{
			return secondaryCityField;
		}
		set
		{
			secondaryCityField = value;
		}
	}

	public string Subdivision
	{
		get
		{
			return subdivisionField;
		}
		set
		{
			subdivisionField = value;
		}
	}

	public string PostalCode
	{
		get
		{
			return postalCodeField;
		}
		set
		{
			postalCodeField = value;
		}
	}

	public string CountryRegion
	{
		get
		{
			return countryRegionField;
		}
		set
		{
			countryRegionField = value;
		}
	}

	public string FormattedAddress
	{
		get
		{
			return formattedAddressField;
		}
		set
		{
			formattedAddressField = value;
		}
	}
}
