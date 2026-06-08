using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E4D RID: 3661
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class SearchParametersType
	{
		// Token: 0x17002F42 RID: 12098
		// (get) Token: 0x06009B5E RID: 39774 RVA: 0x0040ADF0 File Offset: 0x00408FF0
		// (set) Token: 0x06009B5F RID: 39775 RVA: 0x0040ADF8 File Offset: 0x00408FF8
		[XmlElement(Order = 0)]
		public RestrictionType Restriction
		{
			get
			{
				return this.restrictionField;
			}
			set
			{
				this.restrictionField = value;
			}
		}

		// Token: 0x17002F43 RID: 12099
		// (get) Token: 0x06009B60 RID: 39776 RVA: 0x0040AE01 File Offset: 0x00409001
		// (set) Token: 0x06009B61 RID: 39777 RVA: 0x0040AE09 File Offset: 0x00409009
		[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), IsNullable = false)]
		[XmlArray(Order = 1)]
		[XmlArrayItem("FolderId", typeof(FolderIdType), IsNullable = false)]
		public BaseFolderIdType[] BaseFolderIds
		{
			get
			{
				return this.baseFolderIdsField;
			}
			set
			{
				this.baseFolderIdsField = value;
			}
		}

		// Token: 0x17002F44 RID: 12100
		// (get) Token: 0x06009B62 RID: 39778 RVA: 0x0040AE12 File Offset: 0x00409012
		// (set) Token: 0x06009B63 RID: 39779 RVA: 0x0040AE1A File Offset: 0x0040901A
		[XmlAttribute]
		public SearchFolderTraversalType Traversal
		{
			get
			{
				return this.traversalField;
			}
			set
			{
				this.traversalField = value;
			}
		}

		// Token: 0x17002F45 RID: 12101
		// (get) Token: 0x06009B64 RID: 39780 RVA: 0x0040AE23 File Offset: 0x00409023
		// (set) Token: 0x06009B65 RID: 39781 RVA: 0x0040AE2B File Offset: 0x0040902B
		[XmlIgnore]
		public bool TraversalSpecified
		{
			get
			{
				return this.traversalFieldSpecified;
			}
			set
			{
				this.traversalFieldSpecified = value;
			}
		}

		// Token: 0x040058DE RID: 22750
		private RestrictionType restrictionField;

		// Token: 0x040058DF RID: 22751
		private BaseFolderIdType[] baseFolderIdsField;

		// Token: 0x040058E0 RID: 22752
		private SearchFolderTraversalType traversalField;

		// Token: 0x040058E1 RID: 22753
		private bool traversalFieldSpecified;
	}
}
