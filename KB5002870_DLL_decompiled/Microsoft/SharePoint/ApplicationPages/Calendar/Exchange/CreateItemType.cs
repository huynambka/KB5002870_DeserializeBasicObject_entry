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
public class CreateItemType : BaseRequestType
{
	private TargetFolderIdType savedItemFolderIdField;

	private NonEmptyArrayOfAllItemsType itemsField;

	private MessageDispositionType messageDispositionField;

	private bool messageDispositionFieldSpecified;

	private CalendarItemCreateOrDeleteOperationType sendMeetingInvitationsField;

	private bool sendMeetingInvitationsFieldSpecified;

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

	[XmlElement(Order = 1)]
	public NonEmptyArrayOfAllItemsType Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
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
	public CalendarItemCreateOrDeleteOperationType SendMeetingInvitations
	{
		get
		{
			return sendMeetingInvitationsField;
		}
		set
		{
			sendMeetingInvitationsField = value;
		}
	}

	[XmlIgnore]
	public bool SendMeetingInvitationsSpecified
	{
		get
		{
			return sendMeetingInvitationsFieldSpecified;
		}
		set
		{
			sendMeetingInvitationsFieldSpecified = value;
		}
	}
}
