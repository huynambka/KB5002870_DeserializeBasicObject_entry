using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Connector.BDC;
using Microsoft.Office.Server.Search.Connector.BDC.CustomConnector;
using Microsoft.Office.Server.Search.Connector.BDC.Exchange;
using Microsoft.Office.Server.Search.Connector.BDC.Notes;
using Microsoft.Office.Server.Search.Connector.BDC.SPBDC;
using Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Connector;

public static class ProtocolManager
{
	private static object syncRoot = 1;

	private static List<string> protocolListCache = new List<string>();

	[ThreadStatic]
	private static SPServiceContextScope serviceContextScope;

	public static IConnector GetConnector(Uri path)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		string scheme = path.Scheme;
		if (string.Equals("bdc3", scheme, StringComparison.OrdinalIgnoreCase))
		{
			SetSPServiceContextScope(path);
			return new LobConnector<SPBdcUri, SPBdcNamingContainer>();
		}
		if (string.Equals("pf", scheme, StringComparison.OrdinalIgnoreCase))
		{
			return new LobConnector<FolderUri, ExchangeNamingContainer>();
		}
		if (string.Equals("mail", scheme, StringComparison.OrdinalIgnoreCase))
		{
			return new LobConnector<MailUri, ExchangeNamingContainer>();
		}
		if (string.Equals("pfroot", scheme, StringComparison.OrdinalIgnoreCase))
		{
			return new LobConnector<ExchangeServerUri, ExchangeNamingContainer>();
		}
		if (string.Equals("notes", scheme, StringComparison.OrdinalIgnoreCase))
		{
			return new LobConnector<NotesUri, NotesNamingContainer>();
		}
		if (string.Equals("http", scheme, StringComparison.OrdinalIgnoreCase) || string.Equals("https", scheme, StringComparison.OrdinalIgnoreCase) || string.Equals("exchange", scheme, StringComparison.OrdinalIgnoreCase))
		{
			return new LobConnector<OWAUri, OWANamingContainer>();
		}
		if (string.Equals(TopicPagesLobUri.PROTOCOLSCHEME, scheme, StringComparison.OrdinalIgnoreCase) || string.Equals(TopicPagesLobUri.PROTOCOLSCHEMESECURE, scheme, StringComparison.OrdinalIgnoreCase))
		{
			return new LobConnector<TopicPagesLobUri, TopicPagesNamingContainer>();
		}
		if (IsCustomConnectorScheme(scheme))
		{
			return new LobConnector<CustomConnectorUri, CustomConnectorNamingContainer>();
		}
		throw new ArgumentException("Invalid protocol", scheme);
	}

	private static bool IsCustomConnectorScheme(string scheme)
	{
		if (protocolListCache.Contains(scheme))
		{
			return true;
		}
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			SearchServiceApplication val = (SearchServiceApplication)(object)((item is SearchServiceApplication) ? item : null);
			ULS.SendTraceTag(1684680759u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Checking Search Application " + ((SPPersistedObject)val).Name + " for protocol " + scheme);
			IDictionary<string, string> registeredConnectorsInfo = CustomConnectorContentSource.GetRegisteredConnectorsInfo(val);
			if (!registeredConnectorsInfo.ContainsKey(scheme))
			{
				continue;
			}
			lock (syncRoot)
			{
				if (!protocolListCache.Contains(scheme))
				{
					protocolListCache.Add(scheme);
				}
			}
			return true;
		}
		return false;
	}

	private static void SetSPServiceContextScope(Uri path)
	{
		if (serviceContextScope != null)
		{
			serviceContextScope.Dispose();
		}
		serviceContextScope = GetSPServiceContextScope(path);
	}

	internal static SPServiceContextScope GetSPServiceContextScope(Uri path)
	{
		UriParser uriParser = new UriParser(path);
		if (uriParser.Segments.Count <= 1)
		{
			throw new UriFormatException();
		}
		string bdcApplicationProxyGroupName = uriParser.Segments[0];
		return GetSPServiceContextScope(bdcApplicationProxyGroupName);
	}

	internal static SPServiceContextScope GetSPServiceContextScope(string bdcApplicationProxyGroupName)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		if (string.Equals(bdcApplicationProxyGroupName, "Default", StringComparison.OrdinalIgnoreCase))
		{
			bdcApplicationProxyGroupName = string.Empty;
		}
		SPServiceApplicationProxyGroup val = null;
		if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null && SPFarm.Local.ServiceApplicationProxyGroups != null)
		{
			val = ((SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)SPFarm.Local.ServiceApplicationProxyGroups).GetValue<SPServiceApplicationProxyGroup>(bdcApplicationProxyGroupName);
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_ApplicationProxyGroupNotFound, CultureInfo.InvariantCulture), new object[1] { bdcApplicationProxyGroupName }));
		}
		SPServiceContext context = SPServiceContext.GetContext(val, SPSiteSubscriptionIdentifier.Default);
		Util.EnsureNotNull("SPServiceContext", context);
		return new SPServiceContextScope(context);
	}
}
