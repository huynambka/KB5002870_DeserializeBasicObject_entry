using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E35 RID: 3637
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class DistributionListType : ItemType
	{
		// Token: 0x17002EF9 RID: 12025
		// (get) Token: 0x06009ABA RID: 39610 RVA: 0x0040A887 File Offset: 0x00408A87
		// (set) Token: 0x06009ABB RID: 39611 RVA: 0x0040A88F File Offset: 0x00408A8F
		[XmlElement(Order = 0)]
		public string DisplayName
		{
			get
			{
				return this.displayNameField;
			}
			set
			{
				this.displayNameField = value;
			}
		}

		// Token: 0x17002EFA RID: 12026
		// (get) Token: 0x06009ABC RID: 39612 RVA: 0x0040A898 File Offset: 0x00408A98
		// (set) Token: 0x06009ABD RID: 39613 RVA: 0x0040A8A0 File Offset: 0x00408AA0
		[XmlElement(Order = 1)]
		public string FileAs
		{
			get
			{
				return this.fileAsField;
			}
			set
			{
				this.fileAsField = value;
			}
		}

		// Token: 0x17002EFB RID: 12027
		// (get) Token: 0x06009ABE RID: 39614 RVA: 0x0040A8A9 File Offset: 0x00408AA9
		// (set) Token: 0x06009ABF RID: 39615 RVA: 0x0040A8B1 File Offset: 0x00408AB1
		[XmlElement(Order = 2)]
		public ContactSourceType ContactSource
		{
			get
			{
				return this.contactSourceField;
			}
			set
			{
				this.contactSourceField = value;
			}
		}

		// Token: 0x17002EFC RID: 12028
		// (get) Token: 0x06009AC0 RID: 39616 RVA: 0x0040A8BA File Offset: 0x00408ABA
		// (set) Token: 0x06009AC1 RID: 39617 RVA: 0x0040A8C2 File Offset: 0x00408AC2
		[XmlIgnore]
		public bool ContactSourceSpecified
		{
			get
			{
				return this.contactSourceFieldSpecified;
			}
			set
			{
				this.contactSourceFieldSpecified = value;
			}
		}

		// Token: 0x0400586C RID: 22636
		private string displayNameField;

		// Token: 0x0400586D RID: 22637
		private string fileAsField;

		// Token: 0x0400586E RID: 22638
		private ContactSourceType contactSourceField;

		// Token: 0x0400586F RID: 22639
		private bool contactSourceFieldSpecified;
	}
}
