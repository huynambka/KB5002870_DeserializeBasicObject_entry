using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class RulesPreProcessEventArgs : PreEventArgs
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

	protected RulesPreProcessEventArgs()
	{
	}

	public RulesPreProcessEventArgs(RulesDataSet ds)
	{
		_ds = ds;
	}
}
