using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class StatusApprovalApplyInfo
{
	private const string generalErrorType = "Statusing";

	private Guid _assignmentID;

	private readonly Guid _delegateeID;

	private readonly DateTime _delegateStart;

	private Guid _managerID;

	private readonly Guid _submitterID;

	private readonly Guid _transactionID;

	private Guid _taskID;

	private ChangeLog _assignmentChangeLog;

	private StatusApprovalErrorStatus _status;

	private ChangeLog _taskChangeLog;

	private StatusUpdateType _type;

	private Guid _savedTaskID;

	public ChangeLog AssignmentChangeLog
	{
		get
		{
			return _assignmentChangeLog;
		}
		set
		{
			_assignmentChangeLog = value;
		}
	}

	public Guid AssignmentID
	{
		get
		{
			return _assignmentID;
		}
		set
		{
			_assignmentID = value;
		}
	}

	public Guid DelegateeID => _delegateeID;

	public DateTime DelegateStart => _delegateStart;

	public Guid ManagerID
	{
		get
		{
			return _managerID;
		}
		set
		{
			_managerID = value;
		}
	}

	public StatusApprovalErrorStatus Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
		}
	}

	public Guid SubmitterID => _submitterID;

	public ChangeLog TaskChangeLog
	{
		get
		{
			return _taskChangeLog;
		}
		set
		{
			_taskChangeLog = value;
		}
	}

	public Guid TaskID
	{
		get
		{
			return _taskID;
		}
		set
		{
			_taskID = value;
		}
	}

	public Guid TransactionID => _transactionID;

	public StatusUpdateType Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	internal Guid SavedTaskID => _savedTaskID;

	public StatusApprovalApplyInfo(Guid transactionID, StatusUpdateType type, Guid assignmentID, Guid taskID, Guid submitterID, Guid managerID, ChangeLog assignmentChangeLog, ChangeLog taskChangeLog)
		: this(transactionID, type, assignmentID, taskID, submitterID, managerID, Guid.Empty, DateTime.MinValue, assignmentChangeLog, taskChangeLog)
	{
	}

	public StatusApprovalApplyInfo(Guid transactionID, StatusUpdateType type, Guid assignmentID, Guid taskID, Guid submitterID, Guid managerID, Guid delegateeID, DateTime delegateStart, ChangeLog assignmentChangeLog, ChangeLog taskChangeLog)
	{
		AssignmentChangeLog = assignmentChangeLog;
		AssignmentID = assignmentID;
		_delegateeID = delegateeID;
		_delegateStart = delegateStart;
		_managerID = managerID;
		_status = StatusApprovalErrorStatus.Undefined;
		_submitterID = submitterID;
		TaskChangeLog = taskChangeLog;
		_taskID = taskID;
		_transactionID = transactionID;
		Type = type;
		_savedTaskID = _taskID;
	}

	public override string ToString()
	{
		return string.Concat(_type, ", Assn = ", _assignmentID, ", Task = ", _taskID);
	}
}
