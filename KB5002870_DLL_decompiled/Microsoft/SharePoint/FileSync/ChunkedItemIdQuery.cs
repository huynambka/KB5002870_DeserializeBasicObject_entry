using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class ChunkedItemIdQuery : ChunkedWhereInQueryBase
{
	protected override string OrderBy => "<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";

	public override SPQuery.SPQueryOpt QueryOpt => SPQuery.SPQueryOpt.ManyItemIds;

	public ChunkedItemIdQuery(IEnumerable<int> values)
		: base("ID", "Counter", values)
	{
	}
}
