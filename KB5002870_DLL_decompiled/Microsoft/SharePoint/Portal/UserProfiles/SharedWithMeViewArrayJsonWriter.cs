using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SharedWithMeViewArrayJsonWriter : SharedWithMeViewJsonWriterBase
{
	protected override string m_start => "[";

	protected override string m_end => "],\n";

	public SharedWithMeViewArrayJsonWriter(string webPartQualifier, TextWriter output)
	{
		Init(webPartQualifier, output);
	}
}
