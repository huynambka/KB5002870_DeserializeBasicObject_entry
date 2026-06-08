using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC0 RID: 3776
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[XmlInclude(typeof(PullSubscriptionRequestType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlInclude(typeof(PushSubscriptionRequestType))]
	[Serializable]
	public abstract class BaseSubscriptionRequestType
	{
		// Token: 0x1700300F RID: 12303
		// (get) Token: 0x06009D60 RID: 40288 RVA: 0x0040BECD File Offset: 0x0040A0CD
		// (set) Token: 0x06009D61 RID: 40289 RVA: 0x0040BED5 File Offset: 0x0040A0D5
		[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), IsNullable = false)]
		[XmlArrayItem("FolderId", typeof(FolderIdType), IsNullable = false)]
		[XmlArray(Order = 0)]
		public BaseFolderIdType[] FolderIds
		{
			get
			{
				return this.folderIdsField;
			}
			set
			{
				this.folderIdsField = value;
			}
		}

		// Token: 0x17003010 RID: 12304
		// (get) Token: 0x06009D62 RID: 40290 RVA: 0x0040BEDE File Offset: 0x0040A0DE
		// (set) Token: 0x06009D63 RID: 40291 RVA: 0x0040BEE6 File Offset: 0x0040A0E6
		[XmlArray(Order = 1)]
		[XmlArrayItem("EventType", IsNullable = false)]
		public NotificationEventTypeType[] EventTypes
		{
			get
			{
				return this.eventTypesField;
			}
			set
			{
				this.eventTypesField = value;
			}
		}

		// Token: 0x17003011 RID: 12305
		// (get) Token: 0x06009D64 RID: 40292 RVA: 0x0040BEEF File Offset: 0x0040A0EF
		// (set) Token: 0x06009D65 RID: 40293 RVA: 0x0040BEF7 File Offset: 0x0040A0F7
		[XmlElement(Order = 2)]
		public string Watermark
		{
			get
			{
				return this.watermarkField;
			}
			set
			{
				this.watermarkField = value;
			}
		}

		// Token: 0x04005A00 RID: 23040
		private BaseFolderIdType[] folderIdsField;

		// Token: 0x04005A01 RID: 23041
		private NotificationEventTypeType[] eventTypesField;

		// Token: 0x04005A02 RID: 23042
		private string watermarkField;
	}
}
