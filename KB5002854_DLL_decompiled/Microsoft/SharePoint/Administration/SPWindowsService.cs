using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("914E6AD5-6504-4691-AFEE-ABDB42520258")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWindowsService : SPService
{
	private SPProcessIdentity m_CreationTimeProcessIdentity;

	public SPProcessIdentity ProcessIdentity
	{
		get
		{
			if (m_CreationTimeProcessIdentity != null)
			{
				return m_CreationTimeProcessIdentity;
			}
			return GetChild<SPProcessIdentity>();
		}
	}

	public SPWindowsService()
	{
	}

	protected SPWindowsService(string name, SPFarm farm)
		: base(name, farm)
	{
		m_CreationTimeProcessIdentity = new SPProcessIdentity(string.Empty, this);
	}

	public override void Update()
	{
		bool wasCreated = base.WasCreated;
		base.Update();
		if (!wasCreated)
		{
			if (base.Id != m_CreationTimeProcessIdentity.ParentId)
			{
				m_CreationTimeProcessIdentity = null;
			}
			else
			{
				m_CreationTimeProcessIdentity.Update();
			}
			m_CreationTimeProcessIdentity = null;
		}
	}

	protected internal virtual void OnPasswordChange(SPManagedAccount.EventType eventType)
	{
	}

	internal virtual void ProvisionCredentials()
	{
	}

	public virtual void UpdateCredentials(string formerUsername)
	{
	}
}
