using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

internal interface ICircleSearch
{
	string FindClosestCircleNode(List<StringConsistentHasher.ListEntry> circle, ulong hash);
}
