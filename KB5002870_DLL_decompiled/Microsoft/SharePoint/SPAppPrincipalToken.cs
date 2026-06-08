using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal sealed class SPAppPrincipalToken
{
	private Dictionary<Guid, int> m_siteIdAppPrincipalIdDictionary;

	private bool m_isHostHeaderAppPrincipal;

	private string m_appPrincipal;

	private string m_appPrincipalPerms;

	private bool m_originalIsHostHeaderAppPrincipal;

	private string m_originalAppPrincipal;

	public string Name => m_appPrincipal;

	public string AppPrincipalPerms => m_appPrincipalPerms;

	internal bool IsHostHeaderAppPrincipal => m_isHostHeaderAppPrincipal;

	internal AppPrincipalType AppPrincipalType
	{
		get
		{
			if (m_isHostHeaderAppPrincipal)
			{
				return (AppPrincipalType)3;
			}
			return (AppPrincipalType)2;
		}
	}

	internal string OriginalName => m_originalAppPrincipal;

	internal bool OriginalIsHostHeaderAppPrincipal => m_originalIsHostHeaderAppPrincipal;

	internal Dictionary<Guid, int> SiteIdAppPrincipalIdDictionary => m_siteIdAppPrincipalIdDictionary;

	private SPAppPrincipalToken(string appPrincipal, bool isHostHeaderAppPrincipal, string appPrincipalPerms)
	{
		if (string.IsNullOrEmpty(appPrincipal))
		{
			throw new ArgumentNullException("appPrincipal");
		}
		m_appPrincipal = appPrincipal;
		m_isHostHeaderAppPrincipal = isHostHeaderAppPrincipal;
		m_originalAppPrincipal = m_appPrincipal;
		m_originalIsHostHeaderAppPrincipal = m_isHostHeaderAppPrincipal;
		m_siteIdAppPrincipalIdDictionary = new Dictionary<Guid, int>();
		m_appPrincipalPerms = appPrincipalPerms;
	}

	public static SPAppPrincipalToken FromAppPrincipalName(string name)
	{
		return FromAppPrincipalName(name, string.Empty);
	}

	internal static SPAppPrincipalToken FromAppPrincipalName(string name, string appPrincipalPerms)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		name = name.ToUpperInvariant();
		return new SPAppPrincipalToken(name, isHostHeaderAppPrincipal: false, appPrincipalPerms);
	}

	public static SPAppPrincipalToken FromHostHeaderName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		name = name.ToUpperInvariant();
		return new SPAppPrincipalToken(name, isHostHeaderAppPrincipal: true, string.Empty);
	}

	public static SPAppPrincipalToken FromHostHeaderName(string name, string appPrincipalPerms)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		name = name.ToUpperInvariant();
		return new SPAppPrincipalToken(name, isHostHeaderAppPrincipal: true, appPrincipalPerms);
	}

	internal void SetResolvedHostHeaderAppIdentifier(string appIdentifier)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		ULS.SendTraceTag(2413123u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Set the resolved app principal name to {0}. Its original value is {1}", appIdentifier, m_originalAppPrincipal);
		m_appPrincipal = appIdentifier.ToUpperInvariant();
		m_isHostHeaderAppPrincipal = false;
	}
}
