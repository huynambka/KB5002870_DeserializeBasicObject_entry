using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EEE RID: 3822
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class SyncFolderHierarchyType : BaseRequestType
	{
		// Token: 0x17003056 RID: 12374
		// (get) Token: 0x06009E15 RID: 40469 RVA: 0x0040C4BC File Offset: 0x0040A6BC
		// (set) Token: 0x06009E16 RID: 40470 RVA: 0x0040C4C4 File Offset: 0x0040A6C4
		[XmlElement(Order = 0)]
		public FolderResponseShapeType FolderShape
		{
			get
			{
				return this.folderShapeField;
			}
			set
			{
				this.folderShapeField = value;
			}
		}

		// Token: 0x17003057 RID: 12375
		// (get) Token: 0x06009E17 RID: 40471 RVA: 0x0040C4CD File Offset: 0x0040A6CD
		// (set) Token: 0x06009E18 RID: 40472 RVA: 0x0040C4D5 File Offset: 0x0040A6D5
		[XmlElement(Order = 1)]
		public TargetFolderIdType SyncFolderId
		{
			get
			{
				return this.syncFolderIdField;
			}
			set
			{
				this.syncFolderIdField = value;
			}
		}

		// Token: 0x17003058 RID: 12376
		// (get) Token: 0x06009E19 RID: 40473 RVA: 0x0040C4DE File Offset: 0x0040A6DE
		// (set) Token: 0x06009E1A RID: 40474 RVA: 0x0040C4E6 File Offset: 0x0040A6E6
		[XmlElement(Order = 2)]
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

		// Token: 0x04005A61 RID: 23137
		private FolderResponseShapeType folderShapeField;

		// Token: 0x04005A62 RID: 23138
		private TargetFolderIdType syncFolderIdField;

		// Token: 0x04005A63 RID: 23139
		private string syncStateField;
	}
}
