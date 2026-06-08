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
public class SyncFolderItemsType : BaseRequestType
{
	private ItemResponseShapeType itemShapeField;

	private TargetFolderIdType syncFolderIdField;

	private string syncStateField;

	private ItemIdType[] ignoreField;

	private int maxChangesReturnedField;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlArray(Order = 3)]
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

	[XmlElement(Order = 4)]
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
