using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class PhysicalAddressDictionaryEntryType
{
	private string streetField;

	private string cityField;

	private string stateField;

	private string countryField;

	private string postalCodeField;

	private PhysicalAddressKeyType keyField;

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

	public string Country
	{
		get
		{
			return countryField;
		}
		set
		{
			countryField = value;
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
