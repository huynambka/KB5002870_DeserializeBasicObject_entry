using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SyncFolderItemsChangesType
{
	private object[] itemsField;

	private ItemsChoiceType2[] itemsElementNameField;

	[XmlChoiceIdentifier("ItemsElementName")]
	[XmlElement("Create", typeof(SyncFolderItemsCreateOrUpdateType))]
	[XmlElement("Delete", typeof(SyncFolderItemsDeleteType))]
	[XmlElement("ReadFlagChange", typeof(SyncFolderItemsReadFlagType))]
	[XmlElement("Update", typeof(SyncFolderItemsCreateOrUpdateType))]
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
