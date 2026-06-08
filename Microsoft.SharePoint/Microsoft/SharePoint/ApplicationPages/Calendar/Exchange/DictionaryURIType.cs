using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E30 RID: 3632
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum DictionaryURIType
	{
		// Token: 0x040057B9 RID: 22457
		[XmlEnum("item:InternetMessageHeader")]
		itemInternetMessageHeader,
		// Token: 0x040057BA RID: 22458
		[XmlEnum("contacts:ImAddress")]
		contactsImAddress,
		// Token: 0x040057BB RID: 22459
		[XmlEnum("contacts:PhysicalAddress:Street")]
		contactsPhysicalAddressStreet,
		// Token: 0x040057BC RID: 22460
		[XmlEnum("contacts:PhysicalAddress:City")]
		contactsPhysicalAddressCity,
		// Token: 0x040057BD RID: 22461
		[XmlEnum("contacts:PhysicalAddress:State")]
		contactsPhysicalAddressState,
		// Token: 0x040057BE RID: 22462
		[XmlEnum("contacts:PhysicalAddress:CountryOrRegion")]
		contactsPhysicalAddressCountryOrRegion,
		// Token: 0x040057BF RID: 22463
		[XmlEnum("contacts:PhysicalAddress:PostalCode")]
		contactsPhysicalAddressPostalCode,
		// Token: 0x040057C0 RID: 22464
		[XmlEnum("contacts:PhoneNumber")]
		contactsPhoneNumber,
		// Token: 0x040057C1 RID: 22465
		[XmlEnum("contacts:EmailAddress")]
		contactsEmailAddress
	}
}
