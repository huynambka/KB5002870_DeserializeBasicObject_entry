using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E3B RID: 3643
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class SyncFolderHierarchyCreateOrUpdateType
	{
		// Token: 0x17002F06 RID: 12038
		// (get) Token: 0x06009AD9 RID: 39641 RVA: 0x0040A98C File Offset: 0x00408B8C
		// (set) Token: 0x06009ADA RID: 39642 RVA: 0x0040A994 File Offset: 0x00408B94
		[XmlElement("CalendarFolder", typeof(CalendarFolderType), Order = 0)]
		[XmlElement("ContactsFolder", typeof(ContactsFolderType), Order = 0)]
		[XmlElement("Folder", typeof(FolderType), Order = 0)]
		[XmlElement("SearchFolder", typeof(SearchFolderType), Order = 0)]
		[XmlElement("TasksFolder", typeof(TasksFolderType), Order = 0)]
		public BaseFolderType Item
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

		// Token: 0x0400587E RID: 22654
		private BaseFolderType itemField;
	}
}
