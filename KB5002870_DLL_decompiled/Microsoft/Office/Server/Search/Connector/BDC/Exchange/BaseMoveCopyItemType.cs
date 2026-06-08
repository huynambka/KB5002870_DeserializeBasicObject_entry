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
[XmlInclude(typeof(CopyItemType))]
[XmlInclude(typeof(MoveItemType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class BaseMoveCopyItemType : BaseRequestType
{
	private TargetFolderIdType toFolderIdField;

	private BaseItemIdType[] itemIdsField;

	public TargetFolderIdType ToFolderId
	{
		get
		{
			return toFolderIdField;
		}
		set
		{
			toFolderIdField = value;
		}
	}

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
}
