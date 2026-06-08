using System.Security.Principal;

namespace Microsoft.Search.Administration.Security;

internal abstract class Resources
{
	private const string m_DataDirectoryKey = "DataDirectory";

	private NTAccount m_UserProcessGroup;

	private NTAccount m_AdminProcessGroup;

	protected NTAccount UserProcessGroup => m_UserProcessGroup;

	protected NTAccount AdminProcessGroup => m_AdminProcessGroup;

	protected string DataDirectoryKey => "DataDirectory";

	internal string InstallDirectoryKey => "InstallDirectory";

	protected Resources()
	{
	}

	protected Resources(string stringUserProcessGroup, string stringAdminProcessGroup)
	{
		m_UserProcessGroup = new NTAccount(stringUserProcessGroup);
		m_AdminProcessGroup = new NTAccount(stringAdminProcessGroup);
	}

	internal virtual bool Provision()
	{
		return true;
	}

	internal virtual void Unprovision()
	{
	}
}
