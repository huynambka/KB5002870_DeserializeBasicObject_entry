using System.ComponentModel;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace Microsoft.Web.Hosting.Administration;

[ServiceContract]
public interface ISubscriptionService
{
	[Description("Returns all subscriptions")]
	[WebGet(UriTemplate = "")]
	Subscriptions GetSubscriptions();

	[Description("Returns the subscription details")]
	[WebGet(UriTemplate = "/{name}")]
	Subscription GetSubscription(string name);

	[Description("Creates a new subscription")]
	[WebInvoke(UriTemplate = "", Method = "POST")]
	Subscription CreateSubscription(Subscription subscription);

	[Description("Updates an existing subscription")]
	[WebInvoke(UriTemplate = "/{name}", Method = "PUT")]
	void UpdateSubscription(string name, Subscription subscription);

	[Description("Delete a subscription")]
	[WebInvoke(UriTemplate = "/{name}", Method = "DELETE")]
	void DeleteSubscription(string name);

	[Description("Gets all webspaces for subscription")]
	[WebGet(UriTemplate = "{subscriptionName}/webspaces")]
	WebSpaces GetWebSpaces(string subscriptionName);

	[Description("Gets all webspaces for subscription")]
	[WebGet(UriTemplate = "{subscriptionName}/webspaces/{name}")]
	WebSpace GetWebSpace(string subscriptionName, string name);

	[Description("Creates a new webspace")]
	[WebInvoke(UriTemplate = "{subscriptionName}/webspaces", Method = "POST")]
	WebSpace CreateWebSpace(string subscriptionName, WebSpace webSpace);

	[Description("Updates an existing webspace")]
	[WebInvoke(UriTemplate = "{subscriptionName}/webspaces/{name}", Method = "PUT")]
	void UpdateWebSpace(string subscriptionName, string name, WebSpace webSpace);

	[Description("Deletes a webspace")]
	[WebInvoke(UriTemplate = "{subscriptionName}/webspaces/{name}", Method = "DELETE")]
	void DeleteWebSpace(string subscriptionName, string name);

	[Description("Gets quota usages")]
	[WebGet(UriTemplate = "{subscriptionName}/webspaces/{webspaceName}/usages")]
	Usages GetUsages(string subscriptionName, string webspaceName);
}
