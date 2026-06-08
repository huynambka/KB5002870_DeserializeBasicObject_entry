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
public class UpdateItemType : BaseRequestType
{
	private TargetFolderIdType savedItemFolderIdField;

	private ItemChangeType[] itemChangesField;

	private ConflictResolutionType conflictResolutionField;

	private MessageDispositionType messageDispositionField;

	private bool messageDispositionFieldSpecified;

	private CalendarItemUpdateOperationType sendMeetingInvitationsOrCancellationsField;

	private bool sendMeetingInvitationsOrCancellationsFieldSpecified;

	[XmlElement(Order = 0)]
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

	[XmlArray(Order = 1)]
	[XmlArrayItem("ItemChange", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public ItemChangeType[] ItemChanges
	{
		get
		{
			return itemChangesField;
		}
		set
		{
			itemChangesField = value;
		}
	}

	[XmlAttribute]
	public ConflictResolutionType ConflictResolution
	{
		get
		{
			return conflictResolutionField;
		}
		set
		{
			conflictResolutionField = value;
		}
	}

	[XmlAttribute]
	public MessageDispositionType MessageDisposition
	{
		get
		{
			return messageDispositionField;
		}
		set
		{
			messageDispositionField = value;
		}
	}

	[XmlIgnore]
	public bool MessageDispositionSpecified
	{
		get
		{
			return messageDispositionFieldSpecified;
		}
		set
		{
			messageDispositionFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public CalendarItemUpdateOperationType SendMeetingInvitationsOrCancellations
	{
		get
		{
			return sendMeetingInvitationsOrCancellationsField;
		}
		set
		{
			sendMeetingInvitationsOrCancellationsField = value;
		}
	}

	[XmlIgnore]
	public bool SendMeetingInvitationsOrCancellationsSpecified
	{
		get
		{
			return sendMeetingInvitationsOrCancellationsFieldSpecified;
		}
		set
		{
			sendMeetingInvitationsOrCancellationsFieldSpecified = value;
		}
	}
}
