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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SendItemType : BaseRequestType
{
	private BaseItemIdType[] itemIdsField;

	private TargetFolderIdType savedItemFolderIdField;

	private bool saveItemToFolderField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("ItemId", typeof(ItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("OccurrenceItemId", typeof(OccurrenceItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("RecurringMasterItemId", typeof(RecurringMasterItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public BaseItemIdType[] ItemIds
	{
		get
		{
			return itemIdsField;
		}
		set
		{
			itemIdsField = value;
		}
	}

	[XmlElement(Order = 1)]
	public TargetFolderIdType SavedItemFolderId
	{
		get
		{
			return savedItemFolderIdField;
		}
		set
		{
			savedItemFolderIdField = value;
		}
	}

	[XmlAttribute]
	public bool SaveItemToFolder
	{
		get
		{
			return saveItemToFolderField;
		}
		set
		{
			saveItemToFolderField = value;
		}
	}
}
