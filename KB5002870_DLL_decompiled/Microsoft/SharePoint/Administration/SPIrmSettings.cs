using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPIrmSettings : SPAutoSerializingObject
{
	[Persisted]
	private bool m_IrmEnabled;

	[Persisted]
	private bool m_IrmEnabledNonRMS;

	[Persisted]
	private bool m_IrmUseAD = true;

	[Persisted]
	private bool m_IrmSubscriptionScopeSettingsEnabled;

	[Persisted]
	private string m_IrmCertServer = "";

	[Persisted]
	private string m_IrmServiceCertificateName = "";

	[Persisted]
	private string m_IrmServiceCertificateThumbprint = "";

	[Persisted]
	private bool m_IrmUseOauth;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private uint m_IrmChanges;

	public bool IrmRMSEnabled
	{
		get
		{
			return m_IrmEnabled;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmEnabled = value;
		}
	}

	public bool IrmAddinsEnabled
	{
		get
		{
			return m_IrmEnabledNonRMS;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmEnabledNonRMS = value;
		}
	}

	public bool IrmRMSUseAD
	{
		get
		{
			return m_IrmUseAD;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmUseAD = value;
		}
	}

	public bool IrmSubscriptionScopeSettingsEnabled
	{
		get
		{
			return m_IrmSubscriptionScopeSettingsEnabled;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmSubscriptionScopeSettingsEnabled = value;
		}
	}

	internal string IrmServiceAuthenticationCertificateName
	{
		get
		{
			return m_IrmServiceCertificateName;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmServiceCertificateName = value;
		}
	}

	internal string IrmServiceAuthenticationCertificateThumbprint
	{
		get
		{
			return m_IrmServiceCertificateThumbprint;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmServiceCertificateThumbprint = value;
		}
	}

	public string IrmRMSCertServer
	{
		get
		{
			return m_IrmCertServer;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmCertServer = value;
		}
	}

	public uint IrmChanges
	{
		get
		{
			return m_IrmChanges;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmChanges = value;
		}
	}

	public bool IrmUseOauth
	{
		get
		{
			return m_IrmUseOauth;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_IrmUseOauth = value;
		}
	}
}
