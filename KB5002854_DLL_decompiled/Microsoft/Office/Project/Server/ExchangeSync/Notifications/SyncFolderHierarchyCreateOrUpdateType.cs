using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SyncFolderHierarchyCreateOrUpdateType
{
	private BaseFolderType itemField;

	[XmlElement("CalendarFolder", typeof(CalendarFolderType))]
	[XmlElement("ContactsFolder", typeof(ContactsFolderType))]
	[XmlElement("Folder", typeof(FolderType))]
	[XmlElement("SearchFolder", typeof(SearchFolderType))]
	[XmlElement("TasksFolder", typeof(TasksFolderType))]
	public BaseFolderType Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}
}
