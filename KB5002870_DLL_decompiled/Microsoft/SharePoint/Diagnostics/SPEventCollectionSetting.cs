using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEventCollectionSetting : SPAutoSerializingObject
{
	[Persisted]
	private Guid m_ProviderId;

	[Persisted]
	private ulong m_MatchAnyKeywords;

	[Persisted]
	private byte m_Level;

	[Persisted]
	private bool m_IsEnabled;

	public Guid ProviderId
	{
		get
		{
			return m_ProviderId;
		}
		set
		{
			m_ProviderId = value;
		}
	}

	public ulong MatchAnyKeywords
	{
		get
		{
			return m_MatchAnyKeywords;
		}
		set
		{
			m_MatchAnyKeywords = value;
		}
	}

	public byte Level
	{
		get
		{
			return m_Level;
		}
		set
		{
			m_Level = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return m_IsEnabled;
		}
		set
		{
			m_IsEnabled = value;
		}
	}

	public SPEventCollectionSetting(Guid providerId, ulong matchAnyKeywords, byte level, bool isEnabled)
	{
		m_ProviderId = providerId;
		m_MatchAnyKeywords = matchAnyKeywords;
		m_Level = level;
		m_IsEnabled = isEnabled;
	}

	public SPEventCollectionSetting()
	{
	}
}
