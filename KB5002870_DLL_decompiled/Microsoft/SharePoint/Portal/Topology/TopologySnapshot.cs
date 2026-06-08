using System;
using System.Collections;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class TopologySnapshot
{
	private Hashtable m_GlobalSettings;

	private Hashtable m_ActiveServiceCounts;

	internal Hashtable GlobalSettings => m_GlobalSettings;

	internal Hashtable ActiveServiceCounts => m_ActiveServiceCounts;

	internal TopologySnapshot(TopologyManager tm)
	{
		if (tm == null)
		{
			throw new ArgumentNullException("tm");
		}
		m_GlobalSettings = GetGlobalSettings(tm);
		m_ActiveServiceCounts = GetActivePortalServiceCounts(tm);
	}

	private static Hashtable GetGlobalSettings(TopologyManager tm)
	{
		if (tm == null)
		{
			throw new ArgumentNullException("tm");
		}
		GlobalProperties globalProperties = tm.GlobalProperties;
		Hashtable hashtable = new Hashtable();
		hashtable[GlobalSetting.IsFederated] = globalProperties.IsFederated;
		hashtable[GlobalSetting.IsCentral] = globalProperties.IsCentral;
		hashtable[GlobalSetting.IsStandalone] = TopologyManager.IsStandalone;
		return hashtable;
	}

	private static Hashtable GetActivePortalServiceCounts(TopologyManager tm)
	{
		if (tm == null)
		{
			throw new ArgumentNullException("tm");
		}
		Hashtable hashtable = new Hashtable();
		foreach (Server server in tm.Servers)
		{
			ValidatedPortalService activePortalServices = GetActivePortalServices(server);
			if (activePortalServices != ValidatedPortalService.Unknown)
			{
				object obj = hashtable[activePortalServices];
				if (obj == null)
				{
					hashtable[activePortalServices] = 1;
				}
				else
				{
					hashtable[activePortalServices] = checked((int)obj + 1);
				}
			}
		}
		return hashtable;
	}

	private static ValidatedPortalService GetActivePortalServices(Server server)
	{
		ValidatedPortalService validatedPortalService = ValidatedPortalService.Unknown;
		if (server.IsServiceActive(WebService.ServiceClass))
		{
			validatedPortalService |= ValidatedPortalService.WebService;
		}
		if (server.IsServiceActive(DatabaseService.ServiceClass))
		{
			validatedPortalService |= ValidatedPortalService.DatabaseService;
		}
		if (server.IsServiceActive(DocumentService.ServiceClass))
		{
			validatedPortalService |= ValidatedPortalService.DocumentService;
		}
		return validatedPortalService;
	}

	internal void RemovePortalService(ValidatedPortalService service)
	{
		Hashtable hashtable = new Hashtable();
		IDictionaryEnumerator enumerator = m_ActiveServiceCounts.GetEnumerator();
		while (enumerator.MoveNext())
		{
			ValidatedPortalService validatedPortalService = (ValidatedPortalService)enumerator.Key;
			if ((validatedPortalService & service) != ValidatedPortalService.Unknown)
			{
				validatedPortalService &= ~service;
				if (validatedPortalService == ValidatedPortalService.Unknown)
				{
					continue;
				}
			}
			object obj = hashtable[validatedPortalService];
			if (obj == null)
			{
				hashtable[validatedPortalService] = enumerator.Value;
			}
			else
			{
				hashtable[validatedPortalService] = checked((int)obj + (int)enumerator.Value);
			}
		}
		m_ActiveServiceCounts = hashtable;
	}
}
