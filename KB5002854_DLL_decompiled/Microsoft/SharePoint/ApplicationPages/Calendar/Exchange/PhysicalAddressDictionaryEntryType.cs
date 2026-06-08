using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class PhysicalAddressDictionaryEntryType
{
	private string streetField;

	private string cityField;

	private string stateField;

	private string countryOrRegionField;

	private string postalCodeField;

	private PhysicalAddressKeyType keyField;

	[XmlElement(Order = 0)]
	public string Street
	{
		get
		{
			return streetField;
		}
		set
		{
			streetField = value;
		}
	}

	[XmlElement(Order = 1)]
	public string City
	{
		get
		{
			return cityField;
		}
		set
		{
			cityField = value;
		}
	}

	[XmlElement(Order = 2)]
	public string State
	{
		get
		{
			return stateField;
		}
		set
		{
			stateField = value;
		}
	}

	[XmlElement(Order = 3)]
	public string CountryOrRegion
	{
		get
		{
			return countryOrRegionField;
		}
		set
		{
			countryOrRegionField = value;
		}
	}

	[XmlElement(Order = 4)]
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

	[XmlAttribute]
	public PhysicalAddressKeyType Key
	{
		get
		{
			return keyField;
		}
		set
		{
			keyField = value;
		}
	}
}
