using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E6A RID: 3690
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class MovedCopiedEventType : BaseObjectChangedEventType
	{
		// Token: 0x17002F62 RID: 12130
		// (get) Token: 0x06009BB7 RID: 39863 RVA: 0x0040B0D8 File Offset: 0x004092D8
		// (set) Token: 0x06009BB8 RID: 39864 RVA: 0x0040B0E0 File Offset: 0x004092E0
		[XmlElement("OldItemId", typeof(ItemIdType), Order = 0)]
		[XmlElement("OldFolderId", typeof(FolderIdType), Order = 0)]
		public object Item1
		{
			get
			{
				return this.item1Field;
			}
			set
			{
				this.item1Field = value;
			}
		}

		// Token: 0x17002F63 RID: 12131
		// (get) Token: 0x06009BB9 RID: 39865 RVA: 0x0040B0E9 File Offset: 0x004092E9
		// (set) Token: 0x06009BBA RID: 39866 RVA: 0x0040B0F1 File Offset: 0x004092F1
		[XmlElement(Order = 1)]
		public FolderIdType OldParentFolderId
		{
			get
			{
				return this.oldParentFolderIdField;
			}
			set
			{
				this.oldParentFolderIdField = value;
			}
		}

		// Token: 0x04005914 RID: 22804
		private object item1Field;

		// Token: 0x04005915 RID: 22805
		private FolderIdType oldParentFolderIdField;
	}
}
