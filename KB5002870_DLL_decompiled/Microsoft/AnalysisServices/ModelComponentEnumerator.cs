using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.AnalysisServices;

internal class ModelComponentEnumerator : IEnumerator
{
	private StringEnumerator keys;

	private Hashtable values;

	public object Current => values[keys.Current];

	internal ModelComponentEnumerator(StringCollection keys, Hashtable values)
	{
		this.keys = keys.GetEnumerator();
		this.values = values;
	}

	public bool MoveNext()
	{
		return keys.MoveNext();
	}

	public void Reset()
	{
		keys.Reset();
	}
}
