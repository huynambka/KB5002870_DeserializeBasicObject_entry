using System.Collections.Generic;

namespace Microsoft.Office.Server.Discovery;

public class SourceCollection : List<Source>
{
	internal SourceCollection(IList<Source> sources)
		: base((IEnumerable<Source>)sources)
	{
	}
}
