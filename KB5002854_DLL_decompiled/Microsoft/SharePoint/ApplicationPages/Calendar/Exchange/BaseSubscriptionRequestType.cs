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
[XmlInclude(typeof(PullSubscriptionRequestType))]
[XmlInclude(typeof(PushSubscriptionRequestType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class BaseSubscriptionRequestType
{
	private BaseFolderIdType[] folderIdsField;

	private NotificationEventTypeType[] eventTypesField;

	private string watermarkField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), IsNullable = false)]
	[XmlArrayItem("FolderId", typeof(FolderIdType), IsNullable = false)]
	public BaseFolderIdType[] FolderIds
	{
		get
		{
			return folderIdsField;
		}
		set
		{
			folderIdsField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem("EventType", IsNullable = false)]
	public NotificationEventTypeType[] EventTypes
	{
		get
		{
			return eventTypesField;
		}
		set
		{
			eventTypesField = value;
		}
	}

	[XmlElement(Order = 2)]
	public string Watermark
	{
		get
		{
			return watermarkField;
		}
		set
		{
			watermarkField = value;
		}
	}
}
