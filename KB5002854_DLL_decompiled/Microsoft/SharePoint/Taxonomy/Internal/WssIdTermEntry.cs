using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class WssIdTermEntry
{
	private List<int> childrenId;

	private List<int> ids;

	internal bool ChildrenLoaded => childrenId != null;

	internal List<int> Ids
	{
		get
		{
			return ids;
		}
		set
		{
			ids = value;
		}
	}

	internal List<int> Children
	{
		get
		{
			return childrenId;
		}
		set
		{
			childrenId = value;
		}
	}

	internal WssIdTermEntry(List<int> wssIds)
	{
		ids = wssIds;
	}
}
