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

namespace Microsoft.SharePoint.Webhooks;

[ClientCallableType(Name = "SubscriptionCollection", CollectionChildItemType = typeof(SPWebhookSubscription), CollectionCreateEntityMethodClientName = "Add", CollectionIndexerMethodClientName = "GetById", ServerTypeId = "D4F40890-E1AC-46AF-B67E-589A45E40F96", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPWebhookSubscriptionCollection : IEnumerable<SPWebhookSubscription>, IEnumerable
{
	private SPList list;

	private Dictionary<Guid, SPWebhookSubscription> subscriptions;

	private Dictionary<Guid, SPWebhookSubscription> Subscriptions
	{
		get
		{
			EnsureSubscriptions();
			return subscriptions;
		}
	}

	public SPWebhookSubscriptionCollection(SPList list)
	{
		this.list = list;
	}

	private void EnsureSubscriptions()
	{
		if (subscriptions != null)
		{
			return;
		}
		subscriptions = new Dictionary<Guid, SPWebhookSubscription>();
		string resource = list.ID.ToString();
		foreach (SPEventReceiverDefinition item in SPWebhookUtilities.WebhookEventReceivers(list))
		{
			SPWebhookProperties sPWebhookProperties = new SPWebhookProperties();
			if (sPWebhookProperties.TryDeserializeFromString(item.Data) && !subscriptions.ContainsKey(sPWebhookProperties.Id))
			{
				SPWebhookSubscription sPWebhookSubscription = new SPWebhookSubscription(list, sPWebhookProperties.Id);
				sPWebhookSubscription.resource = resource;
				sPWebhookSubscription.resourceData = sPWebhookProperties.Resource;
				sPWebhookSubscription.notificationUrl = item.Url;
				sPWebhookSubscription.clientState = sPWebhookProperties.Context;
				sPWebhookSubscription.expirationDateTime = sPWebhookProperties.ExpirationDateTime;
				subscriptions[sPWebhookProperties.Id] = sPWebhookSubscription;
			}
		}
	}

	[ClientCallable]
	internal SPWebhookSubscription Add(SPWebhookSubscriptionInformation parameters)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscriptionCollection_Add", TaggingUtilities.ReserveTag(18409283u), TaggingUtilities.ReserveTag(18409284u), TaggingUtilities.ReserveTag(18409285u), SPLogType.Diagnostic);
		if (parameters.resource == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409286u), "resource parameter missing");
			string message = SPResource.GetString("WebHookRequiredParameterMissing", "resource");
			throw new ArgumentException(message, "resource");
		}
		if (parameters.notificationUrl == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409287u), "notificationUrl parameter missing");
			string message2 = SPResource.GetString("WebHookRequiredParameterMissing", "notificationUrl");
			throw new ArgumentException(message2, "notificationUrl");
		}
		if (parameters.expirationDateTime == DateTime.MinValue)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409288u), "expirationDateTime parameter missing");
			string message3 = SPResource.GetString("WebHookRequiredParameterMissing", "expirationDateTime");
			throw new ArgumentException(message3, "expirationDateTime");
		}
		Guid subscriptionId;
		try
		{
			subscriptionId = SPWebhookUtilities.AddWebhook(list, parameters.notificationUrl, parameters.clientState, parameters.expirationDateTime);
		}
		catch (ArgumentException ex)
		{
			if (SPKillSwitch.IsActivated(SPWebhookUtilities.WebhookLoggingImprovementsFeb2017KillSwitchId, "02/16/2017", "Webhook logging improvements Feb 2017"))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763593u), "Parameter validation failed.");
				throw;
			}
			switch (ex.ParamName)
			{
			case "notificationUrl":
			{
				string message6 = string.Format(CultureInfo.InvariantCulture, "notificationUrl parameter validation failed.  {0}.  notificationUrl parameter value: {1}", new object[2] { ex.Message, parameters.notificationUrl });
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763590u), message6);
				break;
			}
			case "clientState":
			{
				string message5 = string.Format(CultureInfo.InvariantCulture, "clientState parameter validation failed.  {0}.", new object[1] { ex.Message });
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763591u), message5);
				break;
			}
			case "expirationDateTime":
			{
				string message4 = string.Format(CultureInfo.InvariantCulture, "expirationDateTime parameter validation failed.  {0}.", new object[1] { ex.Message });
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763592u), message4);
				break;
			}
			default:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763593u), "Parameter validation failed.");
				break;
			}
			throw;
		}
		string resource = list.ID.ToString();
		SPWebhookSubscription sPWebhookSubscription = new SPWebhookSubscription(list, subscriptionId);
		sPWebhookSubscription.resource = resource;
		sPWebhookSubscription.resourceData = parameters.resourceData;
		sPWebhookSubscription.clientState = parameters.clientState;
		sPWebhookSubscription.notificationUrl = parameters.notificationUrl;
		sPWebhookSubscription.expirationDateTime = parameters.expirationDateTime;
		sPReliabilityMonitor.Success();
		return sPWebhookSubscription;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal SPWebhookSubscription GetById(Guid id)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscriptionCollection_GetById", TaggingUtilities.ReserveTag(18409290u), TaggingUtilities.ReserveTag(18409291u), TaggingUtilities.ReserveTag(18409292u), SPLogType.Diagnostic);
		SPWebhookSubscription result = null;
		if (Subscriptions.ContainsKey(id))
		{
			result = Subscriptions[id];
			sPReliabilityMonitor.Success();
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18409293u), "Subscription was not found");
			if (RESTfulOperationContext.Current == null)
			{
				throw new IndexOutOfRangeException("id");
			}
			RESTfulOperationContext.Current.StatusCode = HttpStatusCode.NotFound;
		}
		return result;
	}

	[ClientCallable]
	internal void Remove(Guid subscriptionId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookSubscriptionCollection_Remove", TaggingUtilities.ReserveTag(18409294u), TaggingUtilities.ReserveTag(18409295u), TaggingUtilities.ReserveTag(18409296u), SPLogType.Diagnostic);
		SPWebhookUtilities.RemoveWebhook(list, subscriptionId);
		if (RESTfulOperationContext.Current != null)
		{
			RESTfulOperationContext.Current.StatusCode = HttpStatusCode.NoContent;
		}
		sPReliabilityMonitor.Success();
	}

	public IEnumerator<SPWebhookSubscription> GetEnumerator()
	{
		foreach (Guid key in Subscriptions.Keys)
		{
			yield return Subscriptions[key];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
