using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[GeneratedCode("svcutil", "3.0.4506.648")]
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
	[XmlEnum("contacts:PhysicalAddress:CountryOrRegion")]
	contactsPhysicalAddressCountryOrRegion,
	[XmlEnum("contacts:PhysicalAddress:PostalCode")]
	contactsPhysicalAddressPostalCode,
	[XmlEnum("contacts:PhoneNumber")]
	contactsPhoneNumber,
	[XmlEnum("contacts:EmailAddress")]
	contactsEmailAddress
}
