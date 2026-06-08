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
[XmlInclude(typeof(ModifiedEventType))]
[XmlInclude(typeof(MovedCopiedEventType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class BaseObjectChangedEventType : BaseNotificationEventType
{
	private DateTime timeStampField;

	private object itemField;

	private FolderIdType parentFolderIdField;

	[XmlElement(Order = 0)]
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

	[XmlElement("FolderId", typeof(FolderIdType), Order = 1)]
	[XmlElement("ItemId", typeof(ItemIdType), Order = 1)]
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

	[XmlElement(Order = 2)]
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
