using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class RulesPostCreateEventArgs : PostEventArgs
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

	protected RulesPostCreateEventArgs()
	{
	}

	public RulesPostCreateEventArgs(RulesDataSet ds)
	{
		_ds = ds;
	}
}
