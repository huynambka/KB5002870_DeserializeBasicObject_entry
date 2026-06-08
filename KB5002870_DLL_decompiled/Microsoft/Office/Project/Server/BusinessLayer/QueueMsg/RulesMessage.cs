using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RulesMessage
{
	private Guid _resUIDManager;

	private Guid _ruleUID;

	private Guid _transactionUID;

	public Guid Manager
	{
		get
		{
			return _resUIDManager;
		}
		set
		{
			_resUIDManager = value;
		}
	}

	public Guid Rule
	{
		get
		{
			return _ruleUID;
		}
		set
		{
			_ruleUID = value;
		}
	}

	public Guid TransactionUID
	{
		get
		{
			return _transactionUID;
		}
		set
		{
			_transactionUID = value;
		}
	}

	public RulesMessage()
		: this(Guid.Empty, Guid.Empty)
	{
	}

	public RulesMessage(Guid resUIDManager)
		: this(resUIDManager, Guid.Empty)
	{
	}

	public RulesMessage(Guid resUIDManager, Guid ruleUID)
	{
		_resUIDManager = resUIDManager;
		_ruleUID = ruleUID;
		_transactionUID = PSUtility.NewSequentialUid();
	}
}
