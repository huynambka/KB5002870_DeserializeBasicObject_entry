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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class SyncFolderItemsType : BaseRequestType
{
	private ItemResponseShapeType itemShapeField;

	private TargetFolderIdType syncFolderIdField;

	private string syncStateField;

	private ItemIdType[] ignoreField;

	private int maxChangesReturnedField;

	public ItemResponseShapeType ItemShape
	{
		get
		{
			return itemShapeField;
		}
		set
		{
			itemShapeField = value;
		}
	}

	public TargetFolderIdType SyncFolderId
	{
		get
		{
			return syncFolderIdField;
		}
		set
		{
			syncFolderIdField = value;
		}
	}

	public string SyncState
	{
		get
		{
			return syncStateField;
		}
		set
		{
			syncStateField = value;
		}
	}

	[XmlArrayItem("ItemId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public ItemIdType[] Ignore
	{
		get
		{
			return ignoreField;
		}
		set
		{
			ignoreField = value;
		}
	}

	public int MaxChangesReturned
	{
		get
		{
			return maxChangesReturnedField;
		}
		set
		{
			maxChangesReturnedField = value;
		}
	}
}
