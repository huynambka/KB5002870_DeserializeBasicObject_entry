using System.Collections;

namespace Microsoft.AnalysisServices;

internal sealed class NameTable
{
	private Hashtable table = new Hashtable();

	public object this[string name, string ns]
	{
		get
		{
			return table[new NameKey(name, ns)];
		}
		set
		{
			table[new NameKey(name, ns)] = value;
		}
	}
}
