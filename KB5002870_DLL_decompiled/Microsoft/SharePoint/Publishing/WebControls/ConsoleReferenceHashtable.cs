using System.Collections;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class ConsoleReferenceHashtable : Hashtable
{
	public ConsoleReference this[string tagPrefix] => (ConsoleReference)base[tagPrefix];

	public void Add(string tagPrefix, ConsoleReference reference)
	{
		base.Add(tagPrefix, reference);
	}
}
