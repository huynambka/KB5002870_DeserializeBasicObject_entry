using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ApproveTimesheetLinesMessage
{
	private Guid _tsUID;

	private bool _needExceptions;

	public Guid TsUID
	{
		get
		{
			return _tsUID;
		}
		set
		{
			_tsUID = value;
		}
	}

	public bool NeedExceptions
	{
		get
		{
			return _needExceptions;
		}
		set
		{
			_needExceptions = value;
		}
	}

	public ApproveTimesheetLinesMessage(Guid tsUID, bool needExceptions)
	{
		TsUID = tsUID;
		_needExceptions = needExceptions;
	}
}
