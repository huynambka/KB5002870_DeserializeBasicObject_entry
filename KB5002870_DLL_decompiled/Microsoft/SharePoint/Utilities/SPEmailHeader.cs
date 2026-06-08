using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEmailHeader
{
	private string m_Name;

	private string m_Value;

	public string Name => m_Name;

	public string Value => m_Value;

	internal SPEmailHeader(string name, string val)
	{
		m_Name = name;
		m_Value = val;
	}
}
