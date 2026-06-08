using System;
using System.Web;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.FileSync;

internal class ChunkedFileDirRefAllChildrenQuery : ChunkedWhereBeginsWithQueryBase
{
	private static readonly Guid s_guidSkySyncIgnoreCollation = new Guid("ba16312c-2c8c-41d1-a2dd-f07ef603afa4");

	protected override string OrderBy => "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>";

	public override SPQuery.SPQueryOpt QueryOpt
	{
		get
		{
			if (!SPKillSwitch.IsActivated(s_guidSkySyncIgnoreCollation, "3/13/2017", "SNAP_SkySyncIgnoreCollation"))
			{
				return SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.FileRef;
			}
			return SPQuery.SPQueryOpt.FileRef;
		}
	}

	public ChunkedFileDirRefAllChildrenQuery(string fileDirRef)
		: base("FileDirRef", "Text", fileDirRef)
	{
	}

	protected override string FormatValue(string value)
	{
		string s = value.TrimStart('/');
		return HttpUtility.HtmlEncode(s);
	}
}
