using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.FileSync;

internal class ChunkedFileDirRefQuery : ChunkedWhereInQueryBase
{
	protected override string OrderBy => "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>";

	public override SPQuery.SPQueryOpt QueryOpt => SPQuery.SPQueryOpt.FileRef;

	public ChunkedFileDirRefQuery(string fileDirRef)
		: this(new string[1] { fileDirRef })
	{
	}

	public ChunkedFileDirRefQuery(IEnumerable<string> fileDirRefs)
		: base("FileDirRef", "Text", fileDirRefs)
	{
	}

	protected override string FormatValue(object value)
	{
		string s = ((string)value).TrimStart('/');
		return HttpUtility.HtmlEncode(s);
	}
}
