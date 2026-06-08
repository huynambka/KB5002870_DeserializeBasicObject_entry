using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("Start = {Start}, Length = {Length}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Range
{
	public int Start { get; private set; }

	public int Length { get; private set; }

	public IEnumerable<int> Values => Enumerable.Range(Start, Length);

	public Range(int start, int length)
	{
		Start = start;
		Length = length;
	}
}
