using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ED5 RID: 3797
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class SetFolderFieldType : FolderChangeDescriptionType
	{
		// Token: 0x17003027 RID: 12327
		// (get) Token: 0x06009DA0 RID: 40352 RVA: 0x0040C0E5 File Offset: 0x0040A2E5
		// (set) Token: 0x06009DA1 RID: 40353 RVA: 0x0040C0ED File Offset: 0x0040A2ED
		[XmlElement("Folder", typeof(FolderType), Order = 0)]
		[XmlElement("CalendarFolder", typeof(CalendarFolderType), Order = 0)]
		[XmlElement("SearchFolder", typeof(SearchFolderType), Order = 0)]
		[XmlElement("TasksFolder", typeof(TasksFolderType), Order = 0)]
		[XmlElement("ContactsFolder", typeof(ContactsFolderType), Order = 0)]
		public BaseFolderType Item1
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

		// Token: 0x04005A2B RID: 23083
		private BaseFolderType item1Field;
	}
}
