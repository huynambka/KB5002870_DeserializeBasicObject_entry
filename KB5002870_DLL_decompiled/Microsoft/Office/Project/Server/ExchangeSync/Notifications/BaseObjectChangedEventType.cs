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
[XmlInclude(typeof(ModifiedEventType))]
[XmlInclude(typeof(MovedCopiedEventType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class BaseObjectChangedEventType : BaseNotificationEventType
{
	private DateTime timeStampField;

	private object itemField;

	private FolderIdType parentFolderIdField;

	public DateTime TimeStamp
	{
		get
		{
			return timeStampField;
		}
		set
		{
			timeStampField = value;
		}
	}

	[XmlElement("FolderId", typeof(FolderIdType))]
	[XmlElement("ItemId", typeof(ItemIdType))]
	public object Item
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

	public FolderIdType ParentFolderId
	{
		get
		{
			return parentFolderIdField;
		}
		set
		{
			parentFolderIdField = value;
		}
	}
}
