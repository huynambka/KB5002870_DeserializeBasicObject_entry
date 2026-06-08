using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class TimerRzMessage : TimerMessage
{
	private bool _ownGroup;

	private QueueConstants.QueueID[] _queueIds;

	private QueueConstants.QueueMsgType[] _rzMsgs;

	public bool OwnGroup => _ownGroup;

	public QueueConstants.QueueID[] QueueIds => _queueIds;

	public QueueConstants.QueueMsgType[] RzMsgs => _rzMsgs;

	public TimerRzMessage(Guid rendezvousUID, QueueConstants.QueueID[] queueIds, QueueConstants.QueueMsgType[] rzMsgs, bool ownGroup)
	{
		_queueIds = queueIds;
		_rzMsgs = rzMsgs;
		_ownGroup = ownGroup;
	}
}
