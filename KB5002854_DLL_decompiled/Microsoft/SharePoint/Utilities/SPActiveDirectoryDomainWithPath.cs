using System.DirectoryServices;

namespace Microsoft.SharePoint.Utilities;

internal class SPActiveDirectoryDomainWithPath : SPActiveDirectoryDomain
{
	private string m_path;

	private ReferralChasingOption m_referralChasingOption;

	public override string Name => m_path;

	public SPActiveDirectoryDomainWithPath(string path, ReferralChasingOption referralChasingOption)
	{
		m_path = path;
		m_referralChasingOption = referralChasingOption;
	}

	public override DirectorySearcher GetDirectorySearcher()
	{
		string path = "LDAP://" + m_path;
		DirectoryEntry searchRoot = new DirectoryEntry(path);
		DirectorySearcher directorySearcher = new DirectorySearcher(searchRoot);
		directorySearcher.ReferralChasing = m_referralChasingOption;
		return directorySearcher;
	}
}
