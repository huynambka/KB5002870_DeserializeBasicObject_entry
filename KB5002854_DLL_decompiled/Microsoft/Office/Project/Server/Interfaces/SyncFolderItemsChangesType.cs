using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.2152")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SyncFolderItemsChangesType
{
	private object[] itemsField;

	private ItemsChoiceType2[] itemsElementNameField;

	[XmlChoiceIdentifier("ItemsElementName")]
	[XmlElement("Create", typeof(SyncFolderItemsCreateOrUpdateType), Order = 0)]
	[XmlElement("Delete", typeof(SyncFolderItemsDeleteType), Order = 0)]
	[XmlElement("Update", typeof(SyncFolderItemsCreateOrUpdateType), Order = 0)]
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

	[XmlElement("ItemsElementName", Order = 1)]
	[XmlIgnore]
	public ItemsChoiceType2[] ItemsElementName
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
