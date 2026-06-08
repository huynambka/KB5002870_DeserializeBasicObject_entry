using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPLocale
{
	private int m_lcid;

	private string m_strName;

	public int LCID => m_lcid;

	public string DisplayName => m_strName;

	internal SPLocale(int lcid, string name)
	{
		m_lcid = lcid;
		m_strName = name;
	}
}
