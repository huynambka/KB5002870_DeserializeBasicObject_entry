using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppDomain : SPAutoSerializingObject
{
	[Persisted]
	private string m_AppDomain;

	[Persisted]
	private SPUrlZone m_Zone;

	[Persisted]
	private int m_Port;

	[Persisted]
	private bool m_bSSL;

	[Persisted]
	private bool m_bCreatedBindingInIIS;

	private SPAppDomainCollection m_Collection;

	private static readonly Regex ValidAppDomainCharsRegex = new Regex("^[A-Za-z0-9\\-][A-Za-z0-9\\-\\.]*$|");

	public string AppDomain => m_AppDomain;

	public SPUrlZone UrlZone => m_Zone;

	public int Port => m_Port;

	public bool IsSchemeSSL => m_bSSL;

	internal SPAppDomainCollection Collection => m_Collection;

	internal bool CreatedBindingInIIS
	{
		get
		{
			return m_bCreatedBindingInIIS;
		}
		set
		{
			m_bCreatedBindingInIIS = value;
		}
	}

	public SPAppDomain()
	{
	}

	public SPAppDomain(string appDomain, SPUrlZone urlZone, int port, bool isSchemeSSL)
	{
		if (!IsValidAppDomain(appDomain))
		{
			throw new ArgumentException(SPResource.GetString("InvalidParametersForAppDomain", appDomain));
		}
		m_AppDomain = appDomain;
		m_Zone = urlZone;
		m_Port = port;
		m_bSSL = isSchemeSSL;
	}

	public static List<SPAppDomain> Lookup(string appDomain)
	{
		if (SPFarm.Local == null)
		{
			return null;
		}
		return LookupCore(appDomain, SPFarm.Local);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (!(obj is SPAppDomain sPAppDomain))
		{
			return false;
		}
		if (AppDomain.Equals(sPAppDomain.AppDomain))
		{
			return Port.Equals(sPAppDomain.Port);
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return m_AppDomain.GetHashCode();
	}

	internal static List<SPAppDomain> LookupCore(string appDomain, SPFarm farm)
	{
		return farm.AppDomainCollections.LookupAppDomainList(appDomain);
	}

	internal static bool IsValidAppDomain(string appDomain)
	{
		if (ValidAppDomainCharsRegex.IsMatch(appDomain))
		{
			return appDomain.Length < 255;
		}
		return false;
	}

	internal static bool IsValidUrlZone(SPUrlZone urlZone)
	{
		if (urlZone < SPUrlZone.Default || urlZone > SPUrlZone.Extranet)
		{
			return false;
		}
		return true;
	}

	internal void SetCollection(SPAppDomainCollection value)
	{
		m_Collection = value;
	}
}
