using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class RulesPostProcessEventArgs : PostEventArgs
{
	private RulesDataSet _ds;

	public RulesDataSet RuleInformation
	{
		get
		{
			return _ds;
		}
		set
		{
			_ds = value;
		}
	}

	protected RulesPostProcessEventArgs()
	{
	}

	public RulesPostProcessEventArgs(RulesDataSet ds)
	{
		_ds = ds;
	}
}
