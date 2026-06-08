using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DEE RID: 3566
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class PhysicalAddressDictionaryEntryType
	{
		// Token: 0x17002E40 RID: 11840
		// (get) Token: 0x06009912 RID: 39186 RVA: 0x00409A8E File Offset: 0x00407C8E
		// (set) Token: 0x06009913 RID: 39187 RVA: 0x00409A96 File Offset: 0x00407C96
		[XmlElement(Order = 0)]
		public string Street
		{
			get
			{
				return this.streetField;
			}
			set
			{
				this.streetField = value;
			}
		}

		// Token: 0x17002E41 RID: 11841
		// (get) Token: 0x06009914 RID: 39188 RVA: 0x00409A9F File Offset: 0x00407C9F
		// (set) Token: 0x06009915 RID: 39189 RVA: 0x00409AA7 File Offset: 0x00407CA7
		[XmlElement(Order = 1)]
		public string City
		{
			get
			{
				return this.cityField;
			}
			set
			{
				this.cityField = value;
			}
		}

		// Token: 0x17002E42 RID: 11842
		// (get) Token: 0x06009916 RID: 39190 RVA: 0x00409AB0 File Offset: 0x00407CB0
		// (set) Token: 0x06009917 RID: 39191 RVA: 0x00409AB8 File Offset: 0x00407CB8
		[XmlElement(Order = 2)]
		public string State
		{
			get
			{
				return this.stateField;
			}
			set
			{
				this.stateField = value;
			}
		}

		// Token: 0x17002E43 RID: 11843
		// (get) Token: 0x06009918 RID: 39192 RVA: 0x00409AC1 File Offset: 0x00407CC1
		// (set) Token: 0x06009919 RID: 39193 RVA: 0x00409AC9 File Offset: 0x00407CC9
		[XmlElement(Order = 3)]
		public string CountryOrRegion
		{
			get
			{
				return this.countryOrRegionField;
			}
			set
			{
				this.countryOrRegionField = value;
			}
		}

		// Token: 0x17002E44 RID: 11844
		// (get) Token: 0x0600991A RID: 39194 RVA: 0x00409AD2 File Offset: 0x00407CD2
		// (set) Token: 0x0600991B RID: 39195 RVA: 0x00409ADA File Offset: 0x00407CDA
		[XmlElement(Order = 4)]
		public string PostalCode
		{
			get
			{
				return this.postalCodeField;
			}
			set
			{
				this.postalCodeField = value;
			}
		}

		// Token: 0x17002E45 RID: 11845
		// (get) Token: 0x0600991C RID: 39196 RVA: 0x00409AE3 File Offset: 0x00407CE3
		// (set) Token: 0x0600991D RID: 39197 RVA: 0x00409AEB File Offset: 0x00407CEB
		[XmlAttribute]
		public PhysicalAddressKeyType Key
		{
			get
			{
				return this.keyField;
			}
			set
			{
				this.keyField = value;
			}
		}

		// Token: 0x0400567B RID: 22139
		private string streetField;

		// Token: 0x0400567C RID: 22140
		private string cityField;

		// Token: 0x0400567D RID: 22141
		private string stateField;

		// Token: 0x0400567E RID: 22142
		private string countryOrRegionField;

		// Token: 0x0400567F RID: 22143
		private string postalCodeField;

		// Token: 0x04005680 RID: 22144
		private PhysicalAddressKeyType keyField;
	}
}
