using System;
using System.ComponentModel;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CE7 RID: 3303
	[ServiceContract]
	public interface ISubscriptionService
	{
		// Token: 0x06008DB8 RID: 36280
		[Description("Returns all subscriptions")]
		[WebGet(UriTemplate = "")]
		Subscriptions GetSubscriptions();

		// Token: 0x06008DB9 RID: 36281
		[WebGet(UriTemplate = "/{name}")]
		[Description("Returns the subscription details")]
		Subscription GetSubscription(string name);

		// Token: 0x06008DBA RID: 36282
		[Description("Creates a new subscription")]
		[WebInvoke(UriTemplate = "", Method = "POST")]
		Subscription CreateSubscription(Subscription subscription);

		// Token: 0x06008DBB RID: 36283
		[WebInvoke(UriTemplate = "/{name}", Method = "PUT")]
		[Description("Updates an existing subscription")]
		void UpdateSubscription(string name, Subscription subscription);

		// Token: 0x06008DBC RID: 36284
		[Description("Delete a subscription")]
		[WebInvoke(UriTemplate = "/{name}", Method = "DELETE")]
		void DeleteSubscription(string name);

		// Token: 0x06008DBD RID: 36285
		[WebGet(UriTemplate = "{subscriptionName}/webspaces")]
		[Description("Gets all webspaces for subscription")]
		WebSpaces GetWebSpaces(string subscriptionName);

		// Token: 0x06008DBE RID: 36286
		[WebGet(UriTemplate = "{subscriptionName}/webspaces/{name}")]
		[Description("Gets all webspaces for subscription")]
		WebSpace GetWebSpace(string subscriptionName, string name);

		// Token: 0x06008DBF RID: 36287
		[Description("Creates a new webspace")]
		[WebInvoke(UriTemplate = "{subscriptionName}/webspaces", Method = "POST")]
		WebSpace CreateWebSpace(string subscriptionName, WebSpace webSpace);

		// Token: 0x06008DC0 RID: 36288
		[Description("Updates an existing webspace")]
		[WebInvoke(UriTemplate = "{subscriptionName}/webspaces/{name}", Method = "PUT")]
		void UpdateWebSpace(string subscriptionName, string name, WebSpace webSpace);

		// Token: 0x06008DC1 RID: 36289
		[Description("Deletes a webspace")]
		[WebInvoke(UriTemplate = "{subscriptionName}/webspaces/{name}", Method = "DELETE")]
		void DeleteWebSpace(string subscriptionName, string name);

		// Token: 0x06008DC2 RID: 36290
		[Description("Gets quota usages")]
		[WebGet(UriTemplate = "{subscriptionName}/webspaces/{webspaceName}/usages")]
		Usages GetUsages(string subscriptionName, string webspaceName);
	}
}
