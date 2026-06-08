using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class AppendToFolderFieldType : FolderChangeDescriptionType
{
	private BaseFolderType item1Field;

	[XmlElement("CalendarFolder", typeof(CalendarFolderType), Order = 0)]
	[XmlElement("ContactsFolder", typeof(ContactsFolderType), Order = 0)]
	[XmlElement("Folder", typeof(FolderType), Order = 0)]
	[XmlElement("SearchFolder", typeof(SearchFolderType), Order = 0)]
	[XmlElement("TasksFolder", typeof(TasksFolderType), Order = 0)]
	public BaseFolderType Item1
	{
		get
		{
			return item1Field;
		}
		set
		{
			item1Field = value;
		}
	}
}
