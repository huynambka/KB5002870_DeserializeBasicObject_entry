using System.Collections.Generic;

namespace Microsoft.Office.Server.Discovery;

public class ExportCollection : List<Export>
{
	internal ExportCollection(IList<Export> exports)
		: base((IEnumerable<Export>)exports)
	{
	}
}
