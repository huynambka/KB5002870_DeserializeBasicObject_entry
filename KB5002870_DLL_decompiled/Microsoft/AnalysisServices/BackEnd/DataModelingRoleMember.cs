using System;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingRoleMember : ICloneable
{
	public string Name { get; private set; }

	public string Sid { get; private set; }

	protected DataModelingRoleMember(string name, string sid)
	{
		Name = name;
		Sid = sid;
	}

	public abstract object Clone();
}
