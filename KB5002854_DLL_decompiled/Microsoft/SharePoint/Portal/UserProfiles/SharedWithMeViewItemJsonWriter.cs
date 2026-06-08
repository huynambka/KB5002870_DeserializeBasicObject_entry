using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SharedWithMeViewItemJsonWriter : SharedWithMeViewJsonWriterBase
{
	private bool m_isFinalListItem;

	protected override string m_start => "{\n";

	protected override string m_end
	{
		get
		{
			if (!m_isFinalListItem)
			{
				return "},\n";
			}
			return "}\n";
		}
	}

	public SharedWithMeViewItemJsonWriter(string webPartQualifier, bool isFinalListItem, TextWriter output)
	{
		Init(webPartQualifier, output);
		m_isFinalListItem = isFinalListItem;
	}
}
