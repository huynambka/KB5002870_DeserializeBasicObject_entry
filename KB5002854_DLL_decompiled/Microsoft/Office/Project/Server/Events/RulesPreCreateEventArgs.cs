using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class RulesPreCreateEventArgs : PreEventArgs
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

	protected RulesPreCreateEventArgs()
	{
	}

	public RulesPreCreateEventArgs(RulesDataSet ds)
	{
		_ds = ds;
	}
}
