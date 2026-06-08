using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Web.Hosting.Administration;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class SubscriptionClient : ClientBase, ISubscriptionService
{
	private const string subscriptionFormat = "subscriptions/{0}";

	private const string subscriptionsResource = "subscriptions/";

	private const string webspacesResource = "subscriptions/{0}/webspaces";

	private const string webspacesFormat = "subscriptions/{0}/webspaces/{1}";

	private const string usagesFormat = "subscriptions/{0}/webspaces/{1}/usages";

	public SubscriptionClient(Uri serviceAddress, X509Certificate2 cert)
		: base(serviceAddress, cert)
	{
	}

	public SubscriptionClient(Uri serviceAddress, string username, string password)
		: base(serviceAddress, username, password)
	{
	}

	public Subscriptions GetSubscriptions()
	{
		return Get<Subscriptions>("subscriptions/");
	}

	public Subscription GetSubscription(string name)
	{
		return Get<Subscription>($"subscriptions/{name}");
	}

	public Subscription CreateSubscription(Subscription subscription)
	{
		return Post("subscriptions/", subscription);
	}

	public void UpdateSubscription(string name, Subscription subscription)
	{
		Put($"subscriptions/{name}", subscription);
	}

	public void DeleteSubscription(string name)
	{
		Delete($"subscriptions/{name}");
	}

	public WebSpaces GetWebSpaces(string subscriptionName)
	{
		return Get<WebSpaces>($"subscriptions/{subscriptionName}/webspaces");
	}

	public WebSpace GetWebSpace(string subscriptionName, string name)
	{
		return Get<WebSpace>($"subscriptions/{subscriptionName}/webspaces/{name}");
	}

	public WebSpace CreateWebSpace(string subscriptionName, WebSpace webSpace)
	{
		return Post($"subscriptions/{subscriptionName}/webspaces", webSpace);
	}

	public void UpdateWebSpace(string subscriptionName, string name, WebSpace webSpace)
	{
		Put($"subscriptions/{subscriptionName}/webspaces/{name}", webSpace);
	}

	public void DeleteWebSpace(string subscriptionName, string name)
	{
		Delete($"subscriptions/{subscriptionName}/webspaces/{name}");
	}

	public Usages GetUsages(string subscriptionName, string webspaceName)
	{
		return Get<Usages>($"subscriptions/{subscriptionName}/webspaces/{webspaceName}/usages");
	}
}
