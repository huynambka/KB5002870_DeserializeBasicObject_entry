using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum DictionaryURIType
{
	[XmlEnum("item:InternetMessageHeader")]
	itemInternetMessageHeader,
	[XmlEnum("contacts:ImAddress")]
	contactsImAddress,
	[XmlEnum("contacts:PhysicalAddress:Street")]
	contactsPhysicalAddressStreet,
	[XmlEnum("contacts:PhysicalAddress:City")]
	contactsPhysicalAddressCity,
	[XmlEnum("contacts:PhysicalAddress:State")]
	contactsPhysicalAddressState,
	[XmlEnum("contacts:PhysicalAddress:Country")]
	contactsPhysicalAddressCountry,
	[XmlEnum("contacts:PhysicalAddress:PostalCode")]
	contactsPhysicalAddressPostalCode,
	[XmlEnum("contacts:PhoneNumber")]
	contactsPhoneNumber,
	[XmlEnum("contacts:EmailAddress")]
	contactsEmailAddress
}
