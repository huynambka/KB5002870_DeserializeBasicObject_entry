using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QueueCleanupMessage
{
	private int? _hoursHistory;

	private Guid? _correlationUID;

	private QueueConstants.QueueMsgType? _messageType;

	public int? HoursHistory => _hoursHistory;

	public Guid? CorrelationUID => _correlationUID;

	public QueueConstants.QueueMsgType? MessageType => _messageType;

	public QueueCleanupMessage(Guid? correlationUID, QueueConstants.QueueMsgType? messageType, int? hoursHistory)
	{
		_correlationUID = correlationUID;
		_messageType = messageType;
		_hoursHistory = hoursHistory;
	}
}
