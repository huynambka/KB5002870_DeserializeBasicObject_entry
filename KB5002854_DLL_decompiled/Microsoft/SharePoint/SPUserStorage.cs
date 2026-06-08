using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPUserStorage
{
	private long m_length;

	private string m_userName;

	private int m_userId;

	public long Length => m_length;

	public string UserName => m_userName;

	public int UserId => m_userId;

	internal SPUserStorage(long length, string userName, int userId)
	{
		m_length = length;
		m_userName = userName;
		m_userId = userId;
	}
}
