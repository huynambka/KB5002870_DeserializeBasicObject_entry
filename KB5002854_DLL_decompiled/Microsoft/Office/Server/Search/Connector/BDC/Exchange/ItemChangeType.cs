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
public class ItemChangeType
{
	private BaseItemIdType itemField;

	private ItemChangeDescriptionType[] updatesField;

	[XmlElement("ItemId", typeof(ItemIdType))]
	[XmlElement("OccurrenceItemId", typeof(OccurrenceItemIdType))]
	[XmlElement("RecurringMasterItemId", typeof(RecurringMasterItemIdType))]
	public BaseItemIdType Item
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

	[XmlArrayItem("AppendToItemField", typeof(AppendToItemFieldType), IsNullable = false)]
	[XmlArrayItem("DeleteItemField", typeof(DeleteItemFieldType), IsNullable = false)]
	[XmlArrayItem("SetItemField", typeof(SetItemFieldType), IsNullable = false)]
	public ItemChangeDescriptionType[] Updates
	{
		get
		{
			return updatesField;
		}
		set
		{
			updatesField = value;
		}
	}
}
