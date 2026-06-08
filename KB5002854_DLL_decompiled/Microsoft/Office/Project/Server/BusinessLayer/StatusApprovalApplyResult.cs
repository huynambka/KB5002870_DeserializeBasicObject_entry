using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class StatusApprovalApplyResult
{
	private readonly StatusApprovalMessage _message;

	private StatusApprovalApplyInfo[] _accepted;

	private StatusApprovalApplyInfo[] _rejected;

	public StatusApprovalApplyInfo[] Accepted
	{
		get
		{
			return _accepted;
		}
		set
		{
			_accepted = value;
		}
	}

	public StatusApprovalMessage Message => _message;

	public UpdateResult Modifications { get; set; }

	public StatusApprovalApplyInfo[] Rejected
	{
		get
		{
			return _rejected;
		}
		set
		{
			_rejected = value;
		}
	}

	public StatusApprovalApplyResult(StatusApprovalMessage message)
	{
		_message = message;
	}

	public List<Guid>[] GroupByStatus()
	{
		int num = ((_accepted != null) ? _accepted.Length : 0) + ((_rejected != null) ? _rejected.Length : 0);
		List<Guid>[] array = new List<Guid>[12];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new List<Guid>((i == 0) ? num : 0);
		}
		if (_accepted != null)
		{
			for (int j = 0; j < _accepted.Length; j++)
			{
				array[(int)_accepted[j].Status].Add(_accepted[j].TransactionID);
			}
		}
		if (_rejected != null)
		{
			for (int k = 0; k < _rejected.Length; k++)
			{
				array[(int)_rejected[k].Status].Add(_rejected[k].TransactionID);
			}
		}
		return array;
	}
}
