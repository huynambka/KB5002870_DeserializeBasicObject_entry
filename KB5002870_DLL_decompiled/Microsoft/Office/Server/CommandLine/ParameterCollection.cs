using System.Collections.Generic;

namespace Microsoft.Office.Server.CommandLine;

internal class ParameterCollection : Dictionary<string, Parameter>
{
	public new Parameter this[string key]
	{
		get
		{
			return base[key];
		}
		set
		{
			base[key] = value;
		}
	}
}
