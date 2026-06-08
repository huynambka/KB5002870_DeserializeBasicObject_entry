using System.Collections.Generic;

namespace Microsoft.Office.Server.Discovery;

public class SourceGroupCollection : List<SourceGroup>
{
	internal SourceGroupCollection(IList<SourceGroup> sourceGroups)
		: base((IEnumerable<SourceGroup>)sourceGroups)
	{
	}
}
