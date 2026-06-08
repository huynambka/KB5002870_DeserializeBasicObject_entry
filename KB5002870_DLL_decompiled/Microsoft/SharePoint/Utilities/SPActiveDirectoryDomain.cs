using System.Collections;
using System.ComponentModel;
using System.DirectoryServices;
using System.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal class SPActiveDirectoryDomain
{
	private bool m_isForest;

	private string m_name;

	private string m_loginName;

	private SecureString m_password;

	public virtual string Name => m_name;

	public bool IsForest => m_isForest;

	public string LoginName => m_loginName;

	public SecureString Password => m_password;

	public SPActiveDirectoryDomain()
	{
	}

	public SPActiveDirectoryDomain(string name, bool isForest, string loginName, SecureString password)
	{
		m_name = name;
		m_isForest = isForest;
		m_loginName = loginName;
		m_password = password;
	}

	public SPActiveDirectoryDomain(SPPeoplePickerSearchActiveDirectoryDomain peoplePickerDomain)
	{
		m_name = peoplePickerDomain.DomainName;
		m_isForest = peoplePickerDomain.IsForest;
		m_loginName = peoplePickerDomain.LoginName;
		m_password = peoplePickerDomain.Password;
	}

	public virtual DirectorySearcher GetDirectorySearcher()
	{
		DirectoryEntry directoryEntry;
		if (string.IsNullOrEmpty(Name))
		{
			string path = "GC:";
			directoryEntry = new DirectoryEntry(path);
			IEnumerator enumerator = directoryEntry.Children.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				throw new Win32Exception(8217);
			}
			directoryEntry = (DirectoryEntry)enumerator.Current;
		}
		else
		{
			string path = ((!IsForest) ? ("LDAP://" + Name) : ("GC://" + Name));
			directoryEntry = new DirectoryEntry(path);
			if (!string.IsNullOrEmpty(LoginName) && Password != null)
			{
				directoryEntry.Username = LoginName;
				directoryEntry.Password = SPSecureString.ToString(Password);
			}
		}
		DirectorySearcher directorySearcher = new DirectorySearcher(directoryEntry);
		directorySearcher.ReferralChasing = ReferralChasingOption.None;
		return directorySearcher;
	}
}
