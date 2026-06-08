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
public class ItemChangeType
{
	private BaseItemIdType itemField;

	private ItemChangeDescriptionType[] updatesField;

	[XmlElement("ItemId", typeof(ItemIdType), Order = 0)]
	[XmlElement("OccurrenceItemId", typeof(OccurrenceItemIdType), Order = 0)]
	[XmlElement("RecurringMasterItemId", typeof(RecurringMasterItemIdType), Order = 0)]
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

	[XmlArray(Order = 1)]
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
