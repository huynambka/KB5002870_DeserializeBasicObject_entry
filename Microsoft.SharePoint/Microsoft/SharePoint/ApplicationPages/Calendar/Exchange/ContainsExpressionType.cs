using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E52 RID: 3666
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ContainsExpressionType : SearchExpressionType
	{
		// Token: 0x17002F48 RID: 12104
		// (get) Token: 0x06009B6F RID: 39791 RVA: 0x0040AE7E File Offset: 0x0040907E
		// (set) Token: 0x06009B70 RID: 39792 RVA: 0x0040AE86 File Offset: 0x00409086
		[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
		[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
		[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
		public BasePathToElementType Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x17002F49 RID: 12105
		// (get) Token: 0x06009B71 RID: 39793 RVA: 0x0040AE8F File Offset: 0x0040908F
		// (set) Token: 0x06009B72 RID: 39794 RVA: 0x0040AE97 File Offset: 0x00409097
		[XmlElement(Order = 1)]
		public ConstantValueType Constant
		{
			get
			{
				return this.constantField;
			}
			set
			{
				this.constantField = value;
			}
		}

		// Token: 0x17002F4A RID: 12106
		// (get) Token: 0x06009B73 RID: 39795 RVA: 0x0040AEA0 File Offset: 0x004090A0
		// (set) Token: 0x06009B74 RID: 39796 RVA: 0x0040AEA8 File Offset: 0x004090A8
		[XmlAttribute]
		public ContainmentModeType ContainmentMode
		{
			get
			{
				return this.containmentModeField;
			}
			set
			{
				this.containmentModeField = value;
			}
		}

		// Token: 0x17002F4B RID: 12107
		// (get) Token: 0x06009B75 RID: 39797 RVA: 0x0040AEB1 File Offset: 0x004090B1
		// (set) Token: 0x06009B76 RID: 39798 RVA: 0x0040AEB9 File Offset: 0x004090B9
		[XmlIgnore]
		public bool ContainmentModeSpecified
		{
			get
			{
				return this.containmentModeFieldSpecified;
			}
			set
			{
				this.containmentModeFieldSpecified = value;
			}
		}

		// Token: 0x17002F4C RID: 12108
		// (get) Token: 0x06009B77 RID: 39799 RVA: 0x0040AEC2 File Offset: 0x004090C2
		// (set) Token: 0x06009B78 RID: 39800 RVA: 0x0040AECA File Offset: 0x004090CA
		[XmlAttribute]
		public ContainmentComparisonType ContainmentComparison
		{
			get
			{
				return this.containmentComparisonField;
			}
			set
			{
				this.containmentComparisonField = value;
			}
		}

		// Token: 0x17002F4D RID: 12109
		// (get) Token: 0x06009B79 RID: 39801 RVA: 0x0040AED3 File Offset: 0x004090D3
		// (set) Token: 0x06009B7A RID: 39802 RVA: 0x0040AEDB File Offset: 0x004090DB
		[XmlIgnore]
		public bool ContainmentComparisonSpecified
		{
			get
			{
				return this.containmentComparisonFieldSpecified;
			}
			set
			{
				this.containmentComparisonFieldSpecified = value;
			}
		}

		// Token: 0x040058E4 RID: 22756
		private BasePathToElementType itemField;

		// Token: 0x040058E5 RID: 22757
		private ConstantValueType constantField;

		// Token: 0x040058E6 RID: 22758
		private ContainmentModeType containmentModeField;

		// Token: 0x040058E7 RID: 22759
		private bool containmentModeFieldSpecified;

		// Token: 0x040058E8 RID: 22760
		private ContainmentComparisonType containmentComparisonField;

		// Token: 0x040058E9 RID: 22761
		private bool containmentComparisonFieldSpecified;
	}
}
