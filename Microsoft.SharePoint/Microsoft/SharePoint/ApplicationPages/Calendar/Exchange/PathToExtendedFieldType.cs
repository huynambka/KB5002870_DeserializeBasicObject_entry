using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E2A RID: 3626
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class PathToExtendedFieldType : BasePathToElementType
	{
		// Token: 0x17002EE6 RID: 12006
		// (get) Token: 0x06009A8E RID: 39566 RVA: 0x0040A714 File Offset: 0x00408914
		// (set) Token: 0x06009A8F RID: 39567 RVA: 0x0040A71C File Offset: 0x0040891C
		[XmlAttribute]
		public DistinguishedPropertySetType DistinguishedPropertySetId
		{
			get
			{
				return this.distinguishedPropertySetIdField;
			}
			set
			{
				this.distinguishedPropertySetIdField = value;
			}
		}

		// Token: 0x17002EE7 RID: 12007
		// (get) Token: 0x06009A90 RID: 39568 RVA: 0x0040A725 File Offset: 0x00408925
		// (set) Token: 0x06009A91 RID: 39569 RVA: 0x0040A72D File Offset: 0x0040892D
		[XmlIgnore]
		public bool DistinguishedPropertySetIdSpecified
		{
			get
			{
				return this.distinguishedPropertySetIdFieldSpecified;
			}
			set
			{
				this.distinguishedPropertySetIdFieldSpecified = value;
			}
		}

		// Token: 0x17002EE8 RID: 12008
		// (get) Token: 0x06009A92 RID: 39570 RVA: 0x0040A736 File Offset: 0x00408936
		// (set) Token: 0x06009A93 RID: 39571 RVA: 0x0040A73E File Offset: 0x0040893E
		[XmlAttribute]
		public string PropertySetId
		{
			get
			{
				return this.propertySetIdField;
			}
			set
			{
				this.propertySetIdField = value;
			}
		}

		// Token: 0x17002EE9 RID: 12009
		// (get) Token: 0x06009A94 RID: 39572 RVA: 0x0040A747 File Offset: 0x00408947
		// (set) Token: 0x06009A95 RID: 39573 RVA: 0x0040A74F File Offset: 0x0040894F
		[XmlAttribute]
		public string PropertyTag
		{
			get
			{
				return this.propertyTagField;
			}
			set
			{
				this.propertyTagField = value;
			}
		}

		// Token: 0x17002EEA RID: 12010
		// (get) Token: 0x06009A96 RID: 39574 RVA: 0x0040A758 File Offset: 0x00408958
		// (set) Token: 0x06009A97 RID: 39575 RVA: 0x0040A760 File Offset: 0x00408960
		[XmlAttribute]
		public string PropertyName
		{
			get
			{
				return this.propertyNameField;
			}
			set
			{
				this.propertyNameField = value;
			}
		}

		// Token: 0x17002EEB RID: 12011
		// (get) Token: 0x06009A98 RID: 39576 RVA: 0x0040A769 File Offset: 0x00408969
		// (set) Token: 0x06009A99 RID: 39577 RVA: 0x0040A771 File Offset: 0x00408971
		[XmlAttribute]
		public int PropertyId
		{
			get
			{
				return this.propertyIdField;
			}
			set
			{
				this.propertyIdField = value;
			}
		}

		// Token: 0x17002EEC RID: 12012
		// (get) Token: 0x06009A9A RID: 39578 RVA: 0x0040A77A File Offset: 0x0040897A
		// (set) Token: 0x06009A9B RID: 39579 RVA: 0x0040A782 File Offset: 0x00408982
		[XmlIgnore]
		public bool PropertyIdSpecified
		{
			get
			{
				return this.propertyIdFieldSpecified;
			}
			set
			{
				this.propertyIdFieldSpecified = value;
			}
		}

		// Token: 0x17002EED RID: 12013
		// (get) Token: 0x06009A9C RID: 39580 RVA: 0x0040A78B File Offset: 0x0040898B
		// (set) Token: 0x06009A9D RID: 39581 RVA: 0x0040A793 File Offset: 0x00408993
		[XmlAttribute]
		public MapiPropertyTypeType PropertyType
		{
			get
			{
				return this.propertyTypeField;
			}
			set
			{
				this.propertyTypeField = value;
			}
		}

		// Token: 0x0400577C RID: 22396
		private DistinguishedPropertySetType distinguishedPropertySetIdField;

		// Token: 0x0400577D RID: 22397
		private bool distinguishedPropertySetIdFieldSpecified;

		// Token: 0x0400577E RID: 22398
		private string propertySetIdField;

		// Token: 0x0400577F RID: 22399
		private string propertyTagField;

		// Token: 0x04005780 RID: 22400
		private string propertyNameField;

		// Token: 0x04005781 RID: 22401
		private int propertyIdField;

		// Token: 0x04005782 RID: 22402
		private bool propertyIdFieldSpecified;

		// Token: 0x04005783 RID: 22403
		private MapiPropertyTypeType propertyTypeField;
	}
}
