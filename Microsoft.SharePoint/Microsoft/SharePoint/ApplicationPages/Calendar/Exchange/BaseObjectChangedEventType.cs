using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E69 RID: 3689
	[XmlInclude(typeof(MovedCopiedEventType))]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(ModifiedEventType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[Serializable]
	public class BaseObjectChangedEventType : BaseNotificationEventType
	{
		// Token: 0x17002F5F RID: 12127
		// (get) Token: 0x06009BB0 RID: 39856 RVA: 0x0040B09D File Offset: 0x0040929D
		// (set) Token: 0x06009BB1 RID: 39857 RVA: 0x0040B0A5 File Offset: 0x004092A5
		[XmlElement(Order = 0)]
		public DateTime TimeStamp
		{
			get
			{
				return this.timeStampField;
			}
			set
			{
				this.timeStampField = value;
			}
		}

		// Token: 0x17002F60 RID: 12128
		// (get) Token: 0x06009BB2 RID: 39858 RVA: 0x0040B0AE File Offset: 0x004092AE
		// (set) Token: 0x06009BB3 RID: 39859 RVA: 0x0040B0B6 File Offset: 0x004092B6
		[XmlElement("ItemId", typeof(ItemIdType), Order = 1)]
		[XmlElement("FolderId", typeof(FolderIdType), Order = 1)]
		public object Item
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

		// Token: 0x17002F61 RID: 12129
		// (get) Token: 0x06009BB4 RID: 39860 RVA: 0x0040B0BF File Offset: 0x004092BF
		// (set) Token: 0x06009BB5 RID: 39861 RVA: 0x0040B0C7 File Offset: 0x004092C7
		[XmlElement(Order = 2)]
		public FolderIdType ParentFolderId
		{
			get
			{
				return this.parentFolderIdField;
			}
			set
			{
				this.parentFolderIdField = value;
			}
		}

		// Token: 0x04005911 RID: 22801
		private DateTime timeStampField;

		// Token: 0x04005912 RID: 22802
		private object itemField;

		// Token: 0x04005913 RID: 22803
		private FolderIdType parentFolderIdField;
	}
}
