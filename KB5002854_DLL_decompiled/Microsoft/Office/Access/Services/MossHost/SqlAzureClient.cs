using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.Office.Access.Services.MossHost.SqlAzure;

namespace Microsoft.Office.Access.Services.MossHost;

internal class SqlAzureClient : ClientBase
{
	private const string Header = "x-ms-version: 1.0";

	private const string ServersResource = "{0}/servers";

	private const string ServerResource = "{0}/servers/{1}";

	private const string ServerFirewallsResource = "{0}/servers/{1}/firewallrules";

	private const string ServerFirewallResource = "{0}/servers/{1}/firewallrules/{2}";

	private const string ServerFirewallAutoDetectResource = "{0}/servers/{1}/firewallrules/{2}?op=AutoDetectClientIP";

	public SqlAzureClient(Uri serviceAddress, X509Certificate2 certificate)
		: base(serviceAddress, certificate)
	{
		base.VersionHeader = "x-ms-version: 1.0";
	}

	public XmlElement CreateServer(string subscriptionName, Microsoft.Office.Access.Services.MossHost.SqlAzure.Server server)
	{
		return Post<Microsoft.Office.Access.Services.MossHost.SqlAzure.Server, XmlElement>(string.Format(CultureInfo.InvariantCulture, "{0}/servers", new object[1] { subscriptionName }), server);
	}

	public Microsoft.Office.Access.Services.MossHost.SqlAzure.Server GetServer(string subscriptionName, string serverName)
	{
		return Get<Microsoft.Office.Access.Services.MossHost.SqlAzure.Server>(string.Format(CultureInfo.InvariantCulture, "{0}/servers/{1}", new object[2] { subscriptionName, serverName }));
	}

	public Servers GetServers(string subscriptionName)
	{
		return Get<Servers>(string.Format(CultureInfo.InvariantCulture, "{0}/servers", new object[1] { subscriptionName }));
	}

	public void DeleteServer(string subscriptionName, string serverName)
	{
		Delete(string.Format(CultureInfo.InvariantCulture, "{0}/servers/{1}", new object[2] { subscriptionName, serverName }));
	}

	public FirewallRules GetFirewallRules(string subscriptionName, string serverName)
	{
		return Get<FirewallRules>(string.Format(CultureInfo.InvariantCulture, "{0}/servers/{1}/firewallrules", new object[2] { subscriptionName, serverName }));
	}

	public FirewallRule GetFirewallRule(string subscriptionName, string serverName, string firewallRuleName)
	{
		return Get<FirewallRule>(string.Format(CultureInfo.InvariantCulture, "{0}/servers/{1}/firewallrules/{2}", new object[3] { subscriptionName, serverName, firewallRuleName }));
	}

	public XmlElement CreateFirewallRuleAutoDetectIP(string subscriptionName, string serverName, string firewallRuleName)
	{
		return Post<XmlElement>(string.Format(CultureInfo.InvariantCulture, "{0}/servers/{1}/firewallrules/{2}?op=AutoDetectClientIP", new object[3] { subscriptionName, serverName, firewallRuleName }), null);
	}

	public void CreateFirewallRule(string subscriptionName, string serverName, string firewallRuleName, string startIpAddress, string endIpAddress)
	{
		FirewallRule firewallRule = new FirewallRule();
		firewallRule.StartIpAddress = startIpAddress;
		firewallRule.EndIpAddress = endIpAddress;
		FirewallRule data = firewallRule;
		Put(string.Format(CultureInfo.InvariantCulture, "{0}/servers/{1}/firewallrules/{2}", new object[3] { subscriptionName, serverName, firewallRuleName }), data);
	}

	public void DeleteFirewallRule(string subscriptionName, string serverName, string firewallRuleName)
	{
		Delete(string.Format(CultureInfo.InvariantCulture, "{0}/servers/{1}/firewallrules/{2}", new object[3] { subscriptionName, serverName, firewallRuleName }));
	}
}
