using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Web.Hosting.Administration;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000D16 RID: 3350
	internal class SubscriptionClient : ClientBase, ISubscriptionService
	{
		// Token: 0x06008F20 RID: 36640 RVA: 0x003E32AE File Offset: 0x003E14AE
		public SubscriptionClient(Uri serviceAddress, X509Certificate2 cert)
			: base(serviceAddress, cert)
		{
		}

		// Token: 0x06008F21 RID: 36641 RVA: 0x003E32B8 File Offset: 0x003E14B8
		public SubscriptionClient(Uri serviceAddress, string username, string password)
			: base(serviceAddress, username, password)
		{
		}

		// Token: 0x06008F22 RID: 36642 RVA: 0x003E32C3 File Offset: 0x003E14C3
		public Subscriptions GetSubscriptions()
		{
			return base.Get<Subscriptions>("subscriptions/");
		}

		// Token: 0x06008F23 RID: 36643 RVA: 0x003E32D0 File Offset: 0x003E14D0
		public Subscription GetSubscription(string name)
		{
			return base.Get<Subscription>(string.Format("subscriptions/{0}", name));
		}

		// Token: 0x06008F24 RID: 36644 RVA: 0x003E32E3 File Offset: 0x003E14E3
		public Subscription CreateSubscription(Subscription subscription)
		{
			return base.Post<Subscription>("subscriptions/", subscription);
		}

		// Token: 0x06008F25 RID: 36645 RVA: 0x003E32F1 File Offset: 0x003E14F1
		public void UpdateSubscription(string name, Subscription subscription)
		{
			base.Put<Subscription>(string.Format("subscriptions/{0}", name), subscription);
		}

		// Token: 0x06008F26 RID: 36646 RVA: 0x003E3305 File Offset: 0x003E1505
		public void DeleteSubscription(string name)
		{
			base.Delete(string.Format("subscriptions/{0}", name));
		}

		// Token: 0x06008F27 RID: 36647 RVA: 0x003E3318 File Offset: 0x003E1518
		public WebSpaces GetWebSpaces(string subscriptionName)
		{
			return base.Get<WebSpaces>(string.Format("subscriptions/{0}/webspaces", subscriptionName));
		}

		// Token: 0x06008F28 RID: 36648 RVA: 0x003E332B File Offset: 0x003E152B
		public WebSpace GetWebSpace(string subscriptionName, string name)
		{
			return base.Get<WebSpace>(string.Format("subscriptions/{0}/webspaces/{1}", subscriptionName, name));
		}

		// Token: 0x06008F29 RID: 36649 RVA: 0x003E333F File Offset: 0x003E153F
		public WebSpace CreateWebSpace(string subscriptionName, WebSpace webSpace)
		{
			return base.Post<WebSpace>(string.Format("subscriptions/{0}/webspaces", subscriptionName), webSpace);
		}

		// Token: 0x06008F2A RID: 36650 RVA: 0x003E3353 File Offset: 0x003E1553
		public void UpdateWebSpace(string subscriptionName, string name, WebSpace webSpace)
		{
			base.Put<WebSpace>(string.Format("subscriptions/{0}/webspaces/{1}", subscriptionName, name), webSpace);
		}

		// Token: 0x06008F2B RID: 36651 RVA: 0x003E3368 File Offset: 0x003E1568
		public void DeleteWebSpace(string subscriptionName, string name)
		{
			base.Delete(string.Format("subscriptions/{0}/webspaces/{1}", subscriptionName, name));
		}

		// Token: 0x06008F2C RID: 36652 RVA: 0x003E337C File Offset: 0x003E157C
		public Usages GetUsages(string subscriptionName, string webspaceName)
		{
			return base.Get<Usages>(string.Format("subscriptions/{0}/webspaces/{1}/usages", subscriptionName, webspaceName));
		}

		// Token: 0x04004FE0 RID: 20448
		private const string subscriptionFormat = "subscriptions/{0}";

		// Token: 0x04004FE1 RID: 20449
		private const string subscriptionsResource = "subscriptions/";

		// Token: 0x04004FE2 RID: 20450
		private const string webspacesResource = "subscriptions/{0}/webspaces";

		// Token: 0x04004FE3 RID: 20451
		private const string webspacesFormat = "subscriptions/{0}/webspaces/{1}";

		// Token: 0x04004FE4 RID: 20452
		private const string usagesFormat = "subscriptions/{0}/webspaces/{1}/usages";
	}
}
