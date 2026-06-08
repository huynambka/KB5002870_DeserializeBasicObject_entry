using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class SyndicationResult
{
	private List<SyndicationMessage> messageList;

	private SyndicationStatus status;

	private string objectName;

	private string packageId;

	private SyndicationMessage lastMessage;

	internal SyndicationStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	internal string ObjectName
	{
		get
		{
			return objectName;
		}
		set
		{
			objectName = value;
		}
	}

	internal string PackageId
	{
		get
		{
			return packageId;
		}
		set
		{
			packageId = value;
		}
	}

	internal List<SyndicationMessage> MessageList
	{
		get
		{
			if (messageList == null)
			{
				messageList = new List<SyndicationMessage>();
			}
			return messageList;
		}
	}

	internal SyndicationMessage LastMessage => lastMessage;

	internal SyndicationResult()
	{
	}

	internal void AddMessage(SyndicationMessage message)
	{
		MessageList.Add(message);
		lastMessage = message;
	}

	internal void AddMessage(SyndicationStatus messageStatus, string messageObjectName, string messagePackageId, SyndicationMessageType syndicationMessageType, string errorMessage)
	{
		SyndicationMessage syndicationMessage = new SyndicationMessage();
		syndicationMessage.MessageType = syndicationMessageType;
		syndicationMessage.ObjectName = messageObjectName;
		syndicationMessage.PackageId = messagePackageId;
		syndicationMessage.Status = messageStatus;
		syndicationMessage.ErrorMessage = errorMessage;
		AddMessage(syndicationMessage);
	}

	internal void AddMessage(SyndicationMessageType messageType, string errorMessage)
	{
		AddMessage(Status, ObjectName, PackageId, messageType, errorMessage);
	}

	internal void Clear()
	{
		MessageList.Clear();
	}
}
