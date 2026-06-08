using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class LookupTablePostEventArgs : PostEventArgs
{
	private LookupTableMultiLangDataSet _ltds;

	public LookupTableMultiLangDataSet LookupTableInformation
	{
		get
		{
			return _ltds;
		}
		set
		{
			_ltds = value;
		}
	}

	protected LookupTablePostEventArgs()
	{
	}

	public LookupTablePostEventArgs(LookupTableMultiLangDataSet ds)
	{
		_ltds = ds;
	}
}
