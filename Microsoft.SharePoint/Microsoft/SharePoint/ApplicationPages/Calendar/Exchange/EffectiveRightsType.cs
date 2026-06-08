using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E34 RID: 3636
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class EffectiveRightsType
	{
		// Token: 0x17002EF3 RID: 12019
		// (get) Token: 0x06009AAD RID: 39597 RVA: 0x0040A819 File Offset: 0x00408A19
		// (set) Token: 0x06009AAE RID: 39598 RVA: 0x0040A821 File Offset: 0x00408A21
		[XmlElement(Order = 0)]
		public bool CreateAssociated
		{
			get
			{
				return this.createAssociatedField;
			}
			set
			{
				this.createAssociatedField = value;
			}
		}

		// Token: 0x17002EF4 RID: 12020
		// (get) Token: 0x06009AAF RID: 39599 RVA: 0x0040A82A File Offset: 0x00408A2A
		// (set) Token: 0x06009AB0 RID: 39600 RVA: 0x0040A832 File Offset: 0x00408A32
		[XmlElement(Order = 1)]
		public bool CreateContents
		{
			get
			{
				return this.createContentsField;
			}
			set
			{
				this.createContentsField = value;
			}
		}

		// Token: 0x17002EF5 RID: 12021
		// (get) Token: 0x06009AB1 RID: 39601 RVA: 0x0040A83B File Offset: 0x00408A3B
		// (set) Token: 0x06009AB2 RID: 39602 RVA: 0x0040A843 File Offset: 0x00408A43
		[XmlElement(Order = 2)]
		public bool CreateHierarchy
		{
			get
			{
				return this.createHierarchyField;
			}
			set
			{
				this.createHierarchyField = value;
			}
		}

		// Token: 0x17002EF6 RID: 12022
		// (get) Token: 0x06009AB3 RID: 39603 RVA: 0x0040A84C File Offset: 0x00408A4C
		// (set) Token: 0x06009AB4 RID: 39604 RVA: 0x0040A854 File Offset: 0x00408A54
		[XmlElement(Order = 3)]
		public bool Delete
		{
			get
			{
				return this.deleteField;
			}
			set
			{
				this.deleteField = value;
			}
		}

		// Token: 0x17002EF7 RID: 12023
		// (get) Token: 0x06009AB5 RID: 39605 RVA: 0x0040A85D File Offset: 0x00408A5D
		// (set) Token: 0x06009AB6 RID: 39606 RVA: 0x0040A865 File Offset: 0x00408A65
		[XmlElement(Order = 4)]
		public bool Modify
		{
			get
			{
				return this.modifyField;
			}
			set
			{
				this.modifyField = value;
			}
		}

		// Token: 0x17002EF8 RID: 12024
		// (get) Token: 0x06009AB7 RID: 39607 RVA: 0x0040A86E File Offset: 0x00408A6E
		// (set) Token: 0x06009AB8 RID: 39608 RVA: 0x0040A876 File Offset: 0x00408A76
		[XmlElement(Order = 5)]
		public bool Read
		{
			get
			{
				return this.readField;
			}
			set
			{
				this.readField = value;
			}
		}

		// Token: 0x04005866 RID: 22630
		private bool createAssociatedField;

		// Token: 0x04005867 RID: 22631
		private bool createContentsField;

		// Token: 0x04005868 RID: 22632
		private bool createHierarchyField;

		// Token: 0x04005869 RID: 22633
		private bool deleteField;

		// Token: 0x0400586A RID: 22634
		private bool modifyField;

		// Token: 0x0400586B RID: 22635
		private bool readField;
	}
}
