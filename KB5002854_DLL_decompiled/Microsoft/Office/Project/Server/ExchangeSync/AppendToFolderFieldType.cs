using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class AppendToFolderFieldType : FolderChangeDescriptionType
{
	private BaseFolderType item1Field;

	[XmlElement("CalendarFolder", typeof(CalendarFolderType))]
	[XmlElement("ContactsFolder", typeof(ContactsFolderType))]
	[XmlElement("Folder", typeof(FolderType))]
	[XmlElement("SearchFolder", typeof(SearchFolderType))]
	[XmlElement("TasksFolder", typeof(TasksFolderType))]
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
