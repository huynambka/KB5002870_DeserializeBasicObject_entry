using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DE6 RID: 3558
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[XmlInclude(typeof(FileAttachmentType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlInclude(typeof(ItemAttachmentType))]
	[Serializable]
	public class AttachmentType
	{
		// Token: 0x17002E0A RID: 11786
		// (get) Token: 0x060098A0 RID: 39072 RVA: 0x004096C8 File Offset: 0x004078C8
		// (set) Token: 0x060098A1 RID: 39073 RVA: 0x004096D0 File Offset: 0x004078D0
		[XmlElement(Order = 0)]
		public AttachmentIdType AttachmentId
		{
			get
			{
				return this.attachmentIdField;
			}
			set
			{
				this.attachmentIdField = value;
			}
		}

		// Token: 0x17002E0B RID: 11787
		// (get) Token: 0x060098A2 RID: 39074 RVA: 0x004096D9 File Offset: 0x004078D9
		// (set) Token: 0x060098A3 RID: 39075 RVA: 0x004096E1 File Offset: 0x004078E1
		[XmlElement(Order = 1)]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17002E0C RID: 11788
		// (get) Token: 0x060098A4 RID: 39076 RVA: 0x004096EA File Offset: 0x004078EA
		// (set) Token: 0x060098A5 RID: 39077 RVA: 0x004096F2 File Offset: 0x004078F2
		[XmlElement(Order = 2)]
		public string ContentType
		{
			get
			{
				return this.contentTypeField;
			}
			set
			{
				this.contentTypeField = value;
			}
		}

		// Token: 0x17002E0D RID: 11789
		// (get) Token: 0x060098A6 RID: 39078 RVA: 0x004096FB File Offset: 0x004078FB
		// (set) Token: 0x060098A7 RID: 39079 RVA: 0x00409703 File Offset: 0x00407903
		[XmlElement(Order = 3)]
		public string ContentId
		{
			get
			{
				return this.contentIdField;
			}
			set
			{
				this.contentIdField = value;
			}
		}

		// Token: 0x17002E0E RID: 11790
		// (get) Token: 0x060098A8 RID: 39080 RVA: 0x0040970C File Offset: 0x0040790C
		// (set) Token: 0x060098A9 RID: 39081 RVA: 0x00409714 File Offset: 0x00407914
		[XmlElement(Order = 4)]
		public string ContentLocation
		{
			get
			{
				return this.contentLocationField;
			}
			set
			{
				this.contentLocationField = value;
			}
		}

		// Token: 0x04005633 RID: 22067
		private AttachmentIdType attachmentIdField;

		// Token: 0x04005634 RID: 22068
		private string nameField;

		// Token: 0x04005635 RID: 22069
		private string contentTypeField;

		// Token: 0x04005636 RID: 22070
		private string contentIdField;

		// Token: 0x04005637 RID: 22071
		private string contentLocationField;
	}
}
