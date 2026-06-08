using System;
using System.Globalization;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

public class SPMigrationMappingData
{
	private bool m_IncludesKey;

	private string m_MigratedName;

	private string m_MigratedTitle;

	private SPClaim m_MigratedNameClaim;

	private string m_MigratedKey;

	private SPClaim m_MigratedKeyClaim;

	private string m_MigratedEmail;

	public virtual bool IncludesKey
	{
		get
		{
			return m_IncludesKey;
		}
		protected set
		{
			m_IncludesKey = value;
		}
	}

	public virtual string MigratedName
	{
		get
		{
			return m_MigratedName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(20283725u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The value is null or empty.");
				throw new ArgumentNullException("value");
			}
			m_MigratedNameClaim = null;
			m_MigratedName = value;
		}
	}

	public virtual string MigratedTitle
	{
		get
		{
			return m_MigratedTitle;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(20283726u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The value is null or empty.");
				throw new ArgumentNullException("value");
			}
			m_MigratedTitle = value;
		}
	}

	internal SPClaim MigratedNameClaim
	{
		get
		{
			SPClaim result = null;
			if (m_MigratedNameClaim != null)
			{
				result = m_MigratedNameClaim;
			}
			else if (SPClaimProviderManager.IsEncodedClaim(m_MigratedName))
			{
				try
				{
					m_MigratedNameClaim = SPClaimProviderManager.Local.DecodeClaim(m_MigratedName);
					result = m_MigratedNameClaim;
				}
				catch (Exception)
				{
				}
			}
			return result;
		}
	}

	public virtual string MigratedKey
	{
		get
		{
			return m_MigratedKey;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(20283727u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The value is null or empty.");
				throw new ArgumentNullException("value");
			}
			m_MigratedKeyClaim = null;
			m_MigratedKey = value;
			m_IncludesKey = true;
		}
	}

	internal SPClaim MigratedKeyClaim
	{
		get
		{
			SPClaim result = null;
			if (m_MigratedKeyClaim != null)
			{
				result = m_MigratedKeyClaim;
			}
			else if (SPClaimProviderManager.IsEncodedClaim(m_MigratedKey))
			{
				try
				{
					m_MigratedKeyClaim = SPClaimProviderManager.Local.DecodeClaim(m_MigratedKey);
					result = m_MigratedKeyClaim;
				}
				catch (Exception)
				{
				}
			}
			return result;
		}
	}

	public virtual string MigratedEmail
	{
		get
		{
			return m_MigratedEmail;
		}
		set
		{
			m_MigratedEmail = value;
		}
	}

	protected SPMigrationMappingData()
	{
	}

	public SPMigrationMappingData(bool includesKey)
	{
		m_IncludesKey = includesKey;
	}

	public SPMigrationMappingData(string newName)
	{
		if (string.IsNullOrEmpty(newName))
		{
			ULS.SendTraceTag(20283722u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The newName is null or empty.");
			throw new ArgumentNullException("newName");
		}
		m_MigratedName = newName;
		m_IncludesKey = false;
	}

	public SPMigrationMappingData(string newName, string newKey)
	{
		if (string.IsNullOrEmpty(newName))
		{
			ULS.SendTraceTag(20283723u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The newName is null or empty.");
			throw new ArgumentNullException("newName");
		}
		if (string.IsNullOrEmpty(newKey))
		{
			ULS.SendTraceTag(20283724u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The newKey is null or empty.");
			throw new ArgumentNullException("newKey");
		}
		m_MigratedName = newName;
		m_MigratedKey = newKey;
		m_IncludesKey = true;
	}

	public SPMigrationMappingData(string newName, string newKey, string newEmail)
		: this(newName, newKey)
	{
		if (!string.IsNullOrEmpty(newEmail))
		{
			m_MigratedEmail = newEmail;
		}
		else
		{
			m_MigratedEmail = null;
		}
	}

	internal virtual string LogString()
	{
		if (!SPPrincipalMigrator.AuthZenMigrationClaimsTitleUpdateKillSwitchEnabled())
		{
			return string.Format(CultureInfo.InvariantCulture, "Mapped Name: '{0}', Mapped Key '{1}', Mapped Title: '{2}', Mapped Email: '{3}'.", m_MigratedName ?? string.Empty, m_MigratedKey ?? string.Empty, m_MigratedTitle ?? string.Empty, m_MigratedEmail ?? string.Empty);
		}
		return string.Format(CultureInfo.InvariantCulture, "Mapped Name: '{0}', Mapped Key '{1}', Mapped Title: '{2}'.", new object[3]
		{
			m_MigratedName ?? string.Empty,
			m_MigratedKey ?? string.Empty,
			m_MigratedTitle ?? string.Empty
		});
	}
}
