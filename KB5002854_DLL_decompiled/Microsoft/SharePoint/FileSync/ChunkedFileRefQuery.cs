using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.FileSync;

internal class ChunkedFileRefQuery : ChunkedWhereInQueryBase
{
	protected override string OrderBy => "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>";

	public override SPQuery.SPQueryOpt QueryOpt => SPQuery.SPQueryOpt.FileRef | SPQuery.SPQueryOpt.OptimizeSyncFolders;

	public ChunkedFileRefQuery(IEnumerable<string> fileRefs)
		: base("FileRef", "Text", fileRefs)
	{
	}

	protected override string FormatValue(object value)
	{
		string s = value.ToString();
		return HttpUtility.HtmlEncode(s);
	}
}
