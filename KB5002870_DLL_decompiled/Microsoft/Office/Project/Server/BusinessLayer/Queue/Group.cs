using System;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class Group
{
	private Guid _groupId;

	private Guid _correlationId;

	private Guid _resId;

	private Guid? _rendezvousId;

	private QueueConstants.QueueMsgType _messageType;

	private QueueConstants.QueueMsgPriority _priority;

	private QueueConstants.CorrelationPriority _correlationPriority;

	private int _lastMessageId;

	private bool _duplicatesExist;

	private QueueBlobObject _queueBlobObject;

	private PSContextInfoQStorage _contextInfo;

	private DateTime _createdDate;

	private DateTime _wakeupTime;

	private DateTime _processingDate;

	private DateTime _readyForProcessingDate;

	public Guid GroupId => _groupId;

	public Guid CorrelationId => _correlationId;

	public Guid ResId => _resId;

	public Guid? RendezvousId => _rendezvousId;

	public QueueConstants.QueueMsgType MessageType => _messageType;

	public QueueConstants.QueueMsgPriority Priority => _priority;

	public QueueConstants.CorrelationPriority CorrelationPriority => _correlationPriority;

	public int LastMessageId
	{
		get
		{
			return _lastMessageId;
		}
		set
		{
			_lastMessageId = value;
		}
	}

	public bool DuplicatesExist => _duplicatesExist;

	public byte[] ContextInfoBytes => _queueBlobObject.QueueBlobBytes;

	public PSContextInfoQStorage ContextInfo
	{
		get
		{
			if (_contextInfo == null)
			{
				_contextInfo = _queueBlobObject.QueueBlob as PSContextInfoQStorage;
			}
			return _contextInfo;
		}
	}

	public DateTime CreatedDate => _createdDate;

	public DateTime WakeupTime => _wakeupTime;

	public DateTime ProcessingDate => _processingDate;

	public DateTime ReadyForProcessingDate => _readyForProcessingDate;

	public Group(Guid groupId, Guid correlationId, Guid resId, Guid? rendezvousId, QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, QueueConstants.CorrelationPriority correlationPriority, QueueBlobObject queueBlobObject)
		: this(groupId, correlationId, resId, rendezvousId, messageType, priority, correlationPriority, queueBlobObject, 0, duplicatesExist: false, DateTime.MinValue, DateTime.MinValue, DateTime.MinValue, DateTime.MinValue)
	{
	}

	internal Group(Guid groupId, Guid correlationId, Guid resId, Guid? rendezvousId, QueueConstants.QueueMsgType messageType, QueueConstants.QueueMsgPriority priority, QueueConstants.CorrelationPriority correlationPriority, QueueBlobObject queueBlobObject, int lastMessageId, bool duplicatesExist, DateTime createdDate, DateTime wakeupTime, DateTime readyForProcessingDate, DateTime processingDate)
	{
		_groupId = groupId;
		_correlationId = correlationId;
		_resId = resId;
		_rendezvousId = rendezvousId;
		_messageType = messageType;
		_priority = priority;
		_correlationPriority = correlationPriority;
		_queueBlobObject = queueBlobObject;
		_lastMessageId = lastMessageId;
		_duplicatesExist = duplicatesExist;
		_createdDate = createdDate;
		_wakeupTime = wakeupTime;
		_readyForProcessingDate = readyForProcessingDate;
		_processingDate = processingDate;
	}

	internal bool EnsureValidGroupContext(IPlatformContext context)
	{
		PSContextInfoQStorage pSContextInfoQStorage = null;
		try
		{
			pSContextInfoQStorage = ContextInfo;
		}
		catch (SerializationException ex)
		{
			context.Error.SendEventTag(905548u, ULSCat.msoulscat_PS_ProjectServerQueue, PSUlsEventID.QueueUnexpectedException, "ProjectQ", ex);
			return false;
		}
		if (pSContextInfoQStorage != null && pSContextInfoQStorage.SiteGuid != context.Site.ID)
		{
			pSContextInfoQStorage.SiteGuid = context.Site.ID;
		}
		return true;
	}

	internal static Group CreateEmptyGroup()
	{
		return new Group(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, QueueConstants.QueueMsgType.Unknown, QueueConstants.QueueMsgPriority.Unknown, QueueConstants.CorrelationPriority.Unknown, new QueueBlobObject(null));
	}
}
