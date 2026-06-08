using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlInclude(typeof(PullSubscriptionRequestType))]
[XmlInclude(typeof(PushSubscriptionRequestType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class BaseSubscriptionRequestType
{
	private BaseFolderIdType[] folderIdsField;

	private NotificationEventTypeType[] eventTypesField;

	private string watermarkField;

	private bool subscribeToAllFoldersField;

	private bool subscribeToAllFoldersFieldSpecified;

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

	[XmlAttribute]
	public bool SubscribeToAllFolders
	{
		get
		{
			return subscribeToAllFoldersField;
		}
		set
		{
			subscribeToAllFoldersField = value;
		}
	}

	[XmlIgnore]
	public bool SubscribeToAllFoldersSpecified
	{
		get
		{
			return subscribeToAllFoldersFieldSpecified;
		}
		set
		{
			subscribeToAllFoldersFieldSpecified = value;
		}
	}
}
