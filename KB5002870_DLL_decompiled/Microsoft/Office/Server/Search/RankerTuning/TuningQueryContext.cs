using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
public sealed class TuningQueryContext
{
	public string Name;

	public string Value;

	public TuningQueryContext()
	{
		Name = string.Empty;
		Value = string.Empty;
	}

	public TuningQueryContext(string name, string val)
	{
		Name = name;
		Value = val;
	}
}
