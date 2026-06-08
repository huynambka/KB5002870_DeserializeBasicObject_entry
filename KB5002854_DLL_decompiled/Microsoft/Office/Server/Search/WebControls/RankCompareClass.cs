using System.Collections;

namespace Microsoft.Office.Server.Search.WebControls;

internal sealed class RankCompareClass : IComparer
{
	int IComparer.Compare(object x, object y)
	{
		return RankCompare.Compare(x, y);
	}
}
