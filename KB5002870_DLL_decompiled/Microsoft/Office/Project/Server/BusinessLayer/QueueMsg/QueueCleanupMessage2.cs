using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QueueCleanupMessage2
{
	private int? _hoursHistory;

	private Guid[] _correlationUIDs;

	private QueueConstants.QueueMsgType[] _messageTypes;

	private QueueConstants.GroupState[] _groupStates;

	public int? HoursHistory => _hoursHistory;

	public Guid[] CorrelationUIDs => _correlationUIDs;

	public QueueConstants.QueueMsgType[] MessageTypes => _messageTypes;

	public QueueConstants.GroupState[] GroupStates => _groupStates;

	public QueueCleanupMessage2(Guid[] correlationUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.GroupState[] groupStates, int? hoursHistory)
	{
		_correlationUIDs = correlationUIDs;
		_messageTypes = messageTypes;
		_groupStates = groupStates;
		_hoursHistory = hoursHistory;
	}
}
