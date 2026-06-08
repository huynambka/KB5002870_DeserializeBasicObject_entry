using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.MossHost.SqlAzure;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Administration.DatabaseProvider;

namespace Microsoft.Office.Access.Services.MossHost;

internal class WindowsAzureDatabaseProvider : MossDatabaseProvider
{
	private const string FirewallRuleName = "SharePointAppInstallFirewallRule";

	private const string DefaultLogicalServer = "DefaultDatabaseLogicalServer";

	private const string DatabaseServerGroupName = "PublicSqlAzure";

	private const string LogicalServerLoginName = "SharePointDatabaseAdmin";

	private SqlAzureClient m_sqlClient;

	internal string m_azureSubscriptionId;

	internal string m_webSpaceRegion;

	private SPSite m_site;

	private IEnumerable<IPAddressRange> m_ipAddressRanges;

	internal WindowsAzureDatabaseProvider(SPSite site, Uri databaseManagementAddress, X509Certificate2 certificate, string azureSubscriptionId, string webspaceRegion, IEnumerable<IPAddressRange> ipAddressRanges)
	{
		m_sqlClient = new SqlAzureClient(databaseManagementAddress, certificate);
		m_azureSubscriptionId = azureSubscriptionId;
		m_webSpaceRegion = webspaceRegion;
		m_site = site;
		m_ipAddressRanges = ipAddressRanges;
	}

	internal override ServerContext GetAvailableServerInternal(SqlAuthenticationMode authMode, PackageSource source)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		Servers servers = m_sqlClient.GetServers(m_azureSubscriptionId);
		Microsoft.Office.Access.Services.MossHost.SqlAzure.Server server = null;
		string defaultLogicalServerName = GetDefaultLogicalServerName();
		foreach (Microsoft.Office.Access.Services.MossHost.SqlAzure.Server item in servers)
		{
			if (item.Name == defaultLogicalServerName)
			{
				server = item;
			}
		}
		ServerContext val = null;
		AccessServicesWebServiceApplication local = AccessServicesWebServiceApplication.GetLocal();
		if (server == null)
		{
			server = CreateDatabaseServer(out var serverName, out var fullyQualifiedServerName, out var masterCredential);
			CreateFirewallRules(serverName);
			Guid guid = Guid.NewGuid();
			AccessServicesDatabaseServerGroup byGroupName = local.DatabaseServerGroups.GetByGroupName("PublicSqlAzure", autoCreate: true);
			byGroupName.DatabaseServers.Ensure(guid, fullyQualifiedServerName, masterCredential, availableForCreate: true, encrypt: false, trustServerCertificate: false, null, null, LoginType.WindowsAzureServerLogin);
			((SPPersistedObject)local).Update();
			val = new ServerContext(guid, masterCredential);
			SetDefaultLogicalServerName(serverName);
		}
		else
		{
			AccessServicesDatabaseServerGroup byGroupName2 = local.DatabaseServerGroups.GetByGroupName("PublicSqlAzure", autoCreate: true);
			AccessServicesDatabaseServer serverByPrimaryName = byGroupName2.DatabaseServers.GetServerByPrimaryName(server.FullyQualifiedDomainName);
			val = new ServerContext(serverByPrimaryName.ServerReferenceId, serverByPrimaryName.Credentials);
			CreateFirewallRules(server.Name);
		}
		return val;
	}

	internal string GetDefaultLogicalServerName()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		SPSiteSubscription siteSubscription = m_site.SiteSubscription;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
		if (settings != null)
		{
			if (settings.TryGetProperty("DefaultDatabaseLogicalServer", ref result))
			{
				return result;
			}
			return result;
		}
		throw new SPException("Can't find subscription settings for site subscription");
	}

	internal void SetDefaultLogicalServerName(string serverName)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
		if (local != null)
		{
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(m_site.SiteSubscription);
			if (properties != null)
			{
				properties.SetValue("DefaultDatabaseLogicalServer", serverName);
				((SPSiteSubscriptionSettingsObject)properties).Update();
			}
			return;
		}
		throw new SPException();
	}

	internal Microsoft.Office.Access.Services.MossHost.SqlAzure.Server CreateDatabaseServer(out string serverName, out string fullyQualifiedServerName, out NetworkCredential masterCredential)
	{
		string text = "SharePointDatabaseAdmin";
		SecureString secureString = PasswordManager.GeneratePassword();
		masterCredential = new NetworkCredential(text, secureString);
		string webSpaceRegion = m_webSpaceRegion;
		Microsoft.Office.Access.Services.MossHost.SqlAzure.Server server = new Microsoft.Office.Access.Services.MossHost.SqlAzure.Server();
		server.AdministratorLogin = text;
		server.AdministratorLoginPassword = PasswordManager.SecureStringToString(secureString);
		server.Location = webSpaceRegion;
		Microsoft.Office.Access.Services.MossHost.SqlAzure.Server server2 = server;
		XmlElement xmlElement = m_sqlClient.CreateServer(m_azureSubscriptionId, server2);
		serverName = xmlElement.FirstChild.Value;
		fullyQualifiedServerName = xmlElement.Attributes["FullyQualifiedDomainName"].Value;
		return server2;
	}

	internal void CreateFirewallRules(string serverName)
	{
		int num = 0;
		foreach (IPAddressRange ipAddressRange in m_ipAddressRanges)
		{
			string startIpAddress = ipAddressRange.StartIPAddress.ToString();
			string endIpAddress = ipAddressRange.EndIPAddress.ToString();
			m_sqlClient.CreateFirewallRule(m_azureSubscriptionId, serverName, string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "SharePointAppInstallFirewallRule", num }), startIpAddress, endIpAddress);
			num++;
		}
	}
}
