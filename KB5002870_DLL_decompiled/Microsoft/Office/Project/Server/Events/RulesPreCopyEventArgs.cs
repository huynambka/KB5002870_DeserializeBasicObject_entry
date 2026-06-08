using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class RulesPreCopyEventArgs : PreEventArgs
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

	protected RulesPreCopyEventArgs()
	{
	}

	public RulesPreCopyEventArgs(Guid[] ruleUIDs)
	{
		_ruleUIDs = ruleUIDs;
	}
}
