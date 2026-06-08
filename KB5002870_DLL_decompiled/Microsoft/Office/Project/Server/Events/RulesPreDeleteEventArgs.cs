using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class RulesPreDeleteEventArgs : PreEventArgs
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

	protected RulesPreDeleteEventArgs()
	{
	}

	public RulesPreDeleteEventArgs(Guid[] ruleUIDs)
	{
		_ruleUIDs = ruleUIDs;
	}
}
