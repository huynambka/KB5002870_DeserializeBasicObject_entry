using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E39 RID: 3641
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class SyncFolderHierarchyResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F00 RID: 12032
		// (get) Token: 0x06009ACB RID: 39627 RVA: 0x0040A916 File Offset: 0x00408B16
		// (set) Token: 0x06009ACC RID: 39628 RVA: 0x0040A91E File Offset: 0x00408B1E
		[XmlElement(Order = 0)]
		public string SyncState
		{
			get
			{
				return this.syncStateField;
			}
			set
			{
				this.syncStateField = value;
			}
		}

		// Token: 0x17002F01 RID: 12033
		// (get) Token: 0x06009ACD RID: 39629 RVA: 0x0040A927 File Offset: 0x00408B27
		// (set) Token: 0x06009ACE RID: 39630 RVA: 0x0040A92F File Offset: 0x00408B2F
		[XmlElement(Order = 1)]
		public bool IncludesLastFolderInRange
		{
			get
			{
				return this.includesLastFolderInRangeField;
			}
			set
			{
				this.includesLastFolderInRangeField = value;
			}
		}

		// Token: 0x17002F02 RID: 12034
		// (get) Token: 0x06009ACF RID: 39631 RVA: 0x0040A938 File Offset: 0x00408B38
		// (set) Token: 0x06009AD0 RID: 39632 RVA: 0x0040A940 File Offset: 0x00408B40
		[XmlIgnore]
		public bool IncludesLastFolderInRangeSpecified
		{
			get
			{
				return this.includesLastFolderInRangeFieldSpecified;
			}
			set
			{
				this.includesLastFolderInRangeFieldSpecified = value;
			}
		}

		// Token: 0x17002F03 RID: 12035
		// (get) Token: 0x06009AD1 RID: 39633 RVA: 0x0040A949 File Offset: 0x00408B49
		// (set) Token: 0x06009AD2 RID: 39634 RVA: 0x0040A951 File Offset: 0x00408B51
		[XmlElement(Order = 2)]
		public SyncFolderHierarchyChangesType Changes
		{
			get
			{
				return this.changesField;
			}
			set
			{
				this.changesField = value;
			}
		}

		// Token: 0x04005878 RID: 22648
		private string syncStateField;

		// Token: 0x04005879 RID: 22649
		private bool includesLastFolderInRangeField;

		// Token: 0x0400587A RID: 22650
		private bool includesLastFolderInRangeFieldSpecified;

		// Token: 0x0400587B RID: 22651
		private SyncFolderHierarchyChangesType changesField;
	}
}
