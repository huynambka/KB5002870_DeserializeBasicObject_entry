using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class RulesPostDeleteEventArgs : PostEventArgs
{
	private Guid[] _ruleUIDs;

	public Guid[] Rules
	{
		get
		{
			return _ruleUIDs;
		}
		set
		{
			_ruleUIDs = value;
		}
	}

	protected RulesPostDeleteEventArgs()
	{
	}

	public RulesPostDeleteEventArgs(Guid[] ruleUIDs)
	{
		_ruleUIDs = ruleUIDs;
	}
}
