using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC4 RID: 3524
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class SyncFolderItemsResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002D5C RID: 11612
		// (get) Token: 0x06009729 RID: 38697 RVA: 0x00408A62 File Offset: 0x00406C62
		// (set) Token: 0x0600972A RID: 38698 RVA: 0x00408A6A File Offset: 0x00406C6A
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

		// Token: 0x17002D5D RID: 11613
		// (get) Token: 0x0600972B RID: 38699 RVA: 0x00408A73 File Offset: 0x00406C73
		// (set) Token: 0x0600972C RID: 38700 RVA: 0x00408A7B File Offset: 0x00406C7B
		[XmlElement(Order = 1)]
		public bool IncludesLastItemInRange
		{
			get
			{
				return this.includesLastItemInRangeField;
			}
			set
			{
				this.includesLastItemInRangeField = value;
			}
		}

		// Token: 0x17002D5E RID: 11614
		// (get) Token: 0x0600972D RID: 38701 RVA: 0x00408A84 File Offset: 0x00406C84
		// (set) Token: 0x0600972E RID: 38702 RVA: 0x00408A8C File Offset: 0x00406C8C
		[XmlIgnore]
		public bool IncludesLastItemInRangeSpecified
		{
			get
			{
				return this.includesLastItemInRangeFieldSpecified;
			}
			set
			{
				this.includesLastItemInRangeFieldSpecified = value;
			}
		}

		// Token: 0x17002D5F RID: 11615
		// (get) Token: 0x0600972F RID: 38703 RVA: 0x00408A95 File Offset: 0x00406C95
		// (set) Token: 0x06009730 RID: 38704 RVA: 0x00408A9D File Offset: 0x00406C9D
		[XmlElement(Order = 2)]
		public SyncFolderItemsChangesType Changes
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

		// Token: 0x04005554 RID: 21844
		private string syncStateField;

		// Token: 0x04005555 RID: 21845
		private bool includesLastItemInRangeField;

		// Token: 0x04005556 RID: 21846
		private bool includesLastItemInRangeFieldSpecified;

		// Token: 0x04005557 RID: 21847
		private SyncFolderItemsChangesType changesField;
	}
}
