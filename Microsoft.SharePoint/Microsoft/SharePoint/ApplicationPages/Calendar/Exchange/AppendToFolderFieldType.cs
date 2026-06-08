using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000ED3 RID: 3795
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class AppendToFolderFieldType : FolderChangeDescriptionType
	{
		// Token: 0x17003026 RID: 12326
		// (get) Token: 0x06009D9C RID: 40348 RVA: 0x0040C0C4 File Offset: 0x0040A2C4
		// (set) Token: 0x06009D9D RID: 40349 RVA: 0x0040C0CC File Offset: 0x0040A2CC
		[XmlElement("CalendarFolder", typeof(CalendarFolderType), Order = 0)]
		[XmlElement("TasksFolder", typeof(TasksFolderType), Order = 0)]
		[XmlElement("SearchFolder", typeof(SearchFolderType), Order = 0)]
		[XmlElement("ContactsFolder", typeof(ContactsFolderType), Order = 0)]
		[XmlElement("Folder", typeof(FolderType), Order = 0)]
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

		// Token: 0x04005A2A RID: 23082
		private BaseFolderType item1Field;
	}
}
