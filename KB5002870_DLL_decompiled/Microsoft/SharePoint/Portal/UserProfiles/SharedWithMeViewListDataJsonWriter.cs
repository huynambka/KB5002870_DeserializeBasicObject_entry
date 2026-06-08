using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SharedWithMeViewListDataJsonWriter : SharedWithMeViewJsonWriterBase
{
	protected override string m_start => "\nvar sharedWithMeViewCtx = null;\nfor (var ctxName in g_ctxDict) {if (g_ctxDict[ctxName].wpq == '" + base.m_webPartQualifier + "') {sharedWithMeViewCtx = g_ctxDict[ctxName]; break; }}\nsharedWithMeViewCtx.ListData = { \"Row\" : \n";

	protected override string m_end => "};\n";

	public SharedWithMeViewListDataJsonWriter(string webPartQualifier, TextWriter output)
	{
		Init(webPartQualifier, output);
	}
}
