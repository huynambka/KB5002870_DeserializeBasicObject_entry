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
public class SyncFolderHierarchyChangesType
{
	private object[] itemsField;

	private ItemsChoiceType1[] itemsElementNameField;

	[XmlChoiceIdentifier("ItemsElementName")]
	[XmlElement("Create", typeof(SyncFolderHierarchyCreateOrUpdateType))]
	[XmlElement("Delete", typeof(SyncFolderHierarchyDeleteType))]
	[XmlElement("Update", typeof(SyncFolderHierarchyCreateOrUpdateType))]
	public object[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
		}
	}

	[XmlElement("ItemsElementName")]
	[XmlIgnore]
	public ItemsChoiceType1[] ItemsElementName
	{
		get
		{
			return itemsElementNameField;
		}
		set
		{
			itemsElementNameField = value;
		}
	}
}
