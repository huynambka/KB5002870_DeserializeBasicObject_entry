using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x0200244B RID: 9291
	[ClientCallableType(Name = "SubscriptionCollection", CollectionChildItemType = typeof(SPWebhookSubscription), CollectionCreateEntityMethodClientName = "Add", CollectionIndexerMethodClientName = "GetById", ServerTypeId = "D4F40890-E1AC-46AF-B67E-589A45E40F96", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPWebhookSubscriptionCollection : IEnumerable<SPWebhookSubscription>, IEnumerable
	{
		// Token: 0x06016DC2 RID: 93634 RVA: 0x008B9F79 File Offset: 0x008B8179
		public SPWebhookSubscriptionCollection(SPList list)
		{
			this.list = list;
		}

		// Token: 0x06016DC3 RID: 93635 RVA: 0x008B9F88 File Offset: 0x008B8188
		private void EnsureSubscriptions()
		{
			if (this.subscriptions == null)
			{
				this.subscriptions = new Dictionary<Guid, SPWebhookSubscription>();
				string text = this.list.ID.ToString();
				foreach (SPEventReceiverDefinition speventReceiverDefinition in SPWebhookUtilities.WebhookEventReceivers(this.list))
				{
					SPWebhookProperties spwebhookProperties = new SPWebhookProperties();
					if (spwebhookProperties.TryDeserializeFromString(speventReceiverDefinition.Data) && !this.subscriptions.ContainsKey(spwebhookProperties.Id))
					{
						SPWebhookSubscription spwebhookSubscription = new SPWebhookSubscription(this.list, spwebhookProperties.Id);
						spwebhookSubscription.resource = text;
						spwebhookSubscription.resourceData = spwebhookProperties.Resource;
						spwebhookSubscription.notificationUrl = speventReceiverDefinition.Url;
						spwebhookSubscription.clientState = spwebhookProperties.Context;
						spwebhookSubscription.expirationDateTime = spwebhookProperties.ExpirationDateTime;
						this.subscriptions[spwebhookProperties.Id] = spwebhookSubscription;
					}
				}
			}
		}

		// Token: 0x17006DA8 RID: 28072
		// (get) Token: 0x06016DC4 RID: 93636 RVA: 0x008BA094 File Offset: 0x008B8294
		private Dictionary<Guid, SPWebhookSubscription> Subscriptions
		{
			get
			{
				this.EnsureSubscriptions();
				return this.subscriptions;
			}
		}

		// Token: 0x06016DC5 RID: 93637 RVA: 0x008BA0A4 File Offset: 0x008B82A4
		[ClientCallable]
		internal SPWebhookSubscription Add(SPWebhookSubscriptionInformation parameters)
		{
			SPWebhookSubscription spwebhookSubscription2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscriptionCollection_Add", TaggingUtilities.ReserveTag(18409283U), TaggingUtilities.ReserveTag(18409284U), TaggingUtilities.ReserveTag(18409285U), SPLogType.Diagnostic, null))
			{
				if (parameters.resource == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409286U), "resource parameter missing", null);
					string @string = SPResource.GetString("WebHookRequiredParameterMissing", new object[] { "resource" });
					throw new ArgumentException(@string, "resource");
				}
				if (parameters.notificationUrl == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409287U), "notificationUrl parameter missing", null);
					string string2 = SPResource.GetString("WebHookRequiredParameterMissing", new object[] { "notificationUrl" });
					throw new ArgumentException(string2, "notificationUrl");
				}
				if (parameters.expirationDateTime == DateTime.MinValue)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409288U), "expirationDateTime parameter missing", null);
					string string3 = SPResource.GetString("WebHookRequiredParameterMissing", new object[] { "expirationDateTime" });
					throw new ArgumentException(string3, "expirationDateTime");
				}
				Guid guid;
				try
				{
					guid = SPWebhookUtilities.AddWebhook(this.list, parameters.notificationUrl, parameters.clientState, parameters.expirationDateTime, null, null);
				}
				catch (ArgumentException ex)
				{
					if (SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763593U), "Parameter validation failed.", null);
						throw;
					}
					string paramName;
					if ((paramName = ex.ParamName) != null)
					{
						if (paramName == "notificationUrl")
						{
							string text = string.Format(CultureInfo.InvariantCulture, "notificationUrl parameter validation failed.  {0}.  notificationUrl parameter value: {1}", new object[] { ex.Message, parameters.notificationUrl });
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763590U), text, null);
							goto IL_0278;
						}
						if (paramName == "clientState")
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "clientState parameter validation failed.  {0}.", new object[] { ex.Message });
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763591U), text2, null);
							goto IL_0278;
						}
						if (paramName == "expirationDateTime")
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "expirationDateTime parameter validation failed.  {0}.", new object[] { ex.Message });
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763592U), text3, null);
							goto IL_0278;
						}
					}
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763593U), "Parameter validation failed.", null);
					IL_0278:
					throw;
				}
				string text4 = this.list.ID.ToString();
				SPWebhookSubscription spwebhookSubscription = new SPWebhookSubscription(this.list, guid);
				spwebhookSubscription.resource = text4;
				spwebhookSubscription.resourceData = parameters.resourceData;
				spwebhookSubscription.clientState = parameters.clientState;
				spwebhookSubscription.notificationUrl = parameters.notificationUrl;
				spwebhookSubscription.expirationDateTime = parameters.expirationDateTime;
				spreliabilityMonitor.Success(null);
				spwebhookSubscription2 = spwebhookSubscription;
			}
			return spwebhookSubscription2;
		}

		// Token: 0x06016DC6 RID: 93638 RVA: 0x008BA3E0 File Offset: 0x008B85E0
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal SPWebhookSubscription GetById(Guid id)
		{
			SPWebhookSubscription spwebhookSubscription2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscriptionCollection_GetById", TaggingUtilities.ReserveTag(18409290U), TaggingUtilities.ReserveTag(18409291U), TaggingUtilities.ReserveTag(18409292U), SPLogType.Diagnostic, null))
			{
				SPWebhookSubscription spwebhookSubscription = null;
				if (this.Subscriptions.ContainsKey(id))
				{
					spwebhookSubscription = this.Subscriptions[id];
					spreliabilityMonitor.Success(null);
				}
				else
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409293U), "Subscription was not found", null);
					if (RESTfulOperationContext.Current == null)
					{
						throw new IndexOutOfRangeException("id");
					}
					RESTfulOperationContext.Current.StatusCode = new HttpStatusCode?(HttpStatusCode.NotFound);
				}
				spwebhookSubscription2 = spwebhookSubscription;
			}
			return spwebhookSubscription2;
		}

		// Token: 0x06016DC7 RID: 93639 RVA: 0x008BA49C File Offset: 0x008B869C
		[ClientCallable]
		internal void Remove(Guid subscriptionId)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscriptionCollection_Remove", TaggingUtilities.ReserveTag(18409294U), TaggingUtilities.ReserveTag(18409295U), TaggingUtilities.ReserveTag(18409296U), SPLogType.Diagnostic, null))
			{
				SPWebhookUtilities.RemoveWebhook(this.list, subscriptionId);
				if (RESTfulOperationContext.Current != null)
				{
					RESTfulOperationContext.Current.StatusCode = new HttpStatusCode?(HttpStatusCode.NoContent);
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x06016DC8 RID: 93640 RVA: 0x008BA668 File Offset: 0x008B8868
		public IEnumerator<SPWebhookSubscription> GetEnumerator()
		{
			foreach (Guid key in this.Subscriptions.Keys)
			{
				yield return this.Subscriptions[key];
			}
			yield break;
		}

		// Token: 0x06016DC9 RID: 93641 RVA: 0x008BA684 File Offset: 0x008B8884
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400E999 RID: 59801
		private SPList list;

		// Token: 0x0400E99A RID: 59802
		private Dictionary<Guid, SPWebhookSubscription> subscriptions;
	}
}
