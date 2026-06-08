using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class RulesPostCopyEventArgs : PostEventArgs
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

	protected RulesPostCopyEventArgs()
	{
	}

	public RulesPostCopyEventArgs(Guid[] ruleUIDs)
	{
		_ruleUIDs = ruleUIDs;
	}
}
