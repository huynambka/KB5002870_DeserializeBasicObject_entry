using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F10 RID: 3856
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class CreateFolderType : BaseRequestType
	{
		// Token: 0x17003094 RID: 12436
		// (get) Token: 0x06009EAA RID: 40618 RVA: 0x0040C9A9 File Offset: 0x0040ABA9
		// (set) Token: 0x06009EAB RID: 40619 RVA: 0x0040C9B1 File Offset: 0x0040ABB1
		[XmlElement(Order = 0)]
		public TargetFolderIdType ParentFolderId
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

		// Token: 0x17003095 RID: 12437
		// (get) Token: 0x06009EAC RID: 40620 RVA: 0x0040C9BA File Offset: 0x0040ABBA
		// (set) Token: 0x06009EAD RID: 40621 RVA: 0x0040C9C2 File Offset: 0x0040ABC2
		[XmlArrayItem("SearchFolder", typeof(SearchFolderType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("CalendarFolder", typeof(CalendarFolderType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("ContactsFolder", typeof(ContactsFolderType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("TasksFolder", typeof(TasksFolderType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 1)]
		[XmlArrayItem("Folder", typeof(FolderType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public BaseFolderType[] Folders
		{
			get
			{
				return this.foldersField;
			}
			set
			{
				this.foldersField = value;
			}
		}

		// Token: 0x04005AC4 RID: 23236
		private TargetFolderIdType parentFolderIdField;

		// Token: 0x04005AC5 RID: 23237
		private BaseFolderType[] foldersField;
	}
}
