using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SubscriptionExtended
{
	internal string SubscriptionHash
	{
		get
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			string lobSubscriptionIdHash = GetLobSubscriptionIdHash();
			object[] array = new object[4]
			{
				lobSubscriptionIdHash,
				InternalSubscriptionId.ToString(),
				StoreSiteId.ToString(),
				StoreWebId.ToString()
			};
			Identity val = new Identity(array);
			return val.Serialize();
		}
	}

	internal IDictionary<string, object> LobSubscriptionId { get; private set; }

	internal Guid InternalSubscriptionId { get; private set; }

	internal Guid StoreSiteId { get; private set; }

	internal Guid StoreWebId { get; private set; }

	internal SubscriptionExtended(IDictionary<string, object> lobSubscriptionId, Guid internalSubscriptionId, Guid storeSiteId, Guid storeWebId)
	{
		LobSubscriptionId = lobSubscriptionId;
		InternalSubscriptionId = internalSubscriptionId;
		StoreSiteId = storeSiteId;
		StoreWebId = storeWebId;
	}

	internal Subscription GetSubscription()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		return new Subscription(LobSubscriptionId, SubscriptionHash);
	}

	internal static string GetSerializedLobSubscriptionId(IDictionary<string, object> lobSubscriptionId)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		List<object> list = new List<object>(lobSubscriptionId.Count * 2);
		IEnumerable<string> enumerable = lobSubscriptionId.Keys.OrderBy((string key) => key);
		foreach (string item in enumerable)
		{
			list.Add(item);
			list.Add(lobSubscriptionId[item]);
		}
		Identity val = new Identity(list.ToArray());
		return val.Serialize();
	}

	internal static Dictionary<string, object> DeserializeLobSubscriptionId(string serializedLobSubscriptionId)
	{
		Identity val = Identity.Deserialize(serializedLobSubscriptionId);
		object[] identifierValues = val.GetIdentifierValues();
		if (identifierValues.Length % 2 == 1)
		{
			ULS.SendTraceTag(2381200u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Number of keys and values in serializedLobSubscriptionId are mismatching");
			throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdTampered);
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>(identifierValues.Length / 2);
		for (int i = 0; i < identifierValues.Length; i += 2)
		{
			string key = (string)identifierValues[i];
			dictionary[key] = identifierValues[i + 1];
		}
		return dictionary;
	}

	private string GetLobSubscriptionIdHash()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string serializedLobSubscriptionId = GetSerializedLobSubscriptionId(LobSubscriptionId);
		byte[] array = FieldValueHelpers.GetHashAlgorithm().ComputeHash(Encoding.UTF8.GetBytes(serializedLobSubscriptionId));
		return ((object)new HashCode(array)).ToString();
	}

	internal static SubscriptionExtended GetBusinessSubscription(Subscription subscription)
	{
		Identity val = Identity.Deserialize(subscription.Hash);
		object[] identifierValues = val.GetIdentifierValues();
		if (identifierValues == null || identifierValues.Length != 4)
		{
			ULS.SendTraceTag(2381201u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Subscription has been tampered. identifierValues is null or has incorrect number of entries.");
			throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdTampered);
		}
		IDictionary<string, object> iD = subscription.ID;
		string text = (string)identifierValues[0];
		Guid internalSubscriptionId = new Guid((string)identifierValues[1]);
		Guid storeSiteId = new Guid((string)identifierValues[2]);
		Guid storeWebId = new Guid((string)identifierValues[3]);
		SubscriptionExtended subscriptionExtended = new SubscriptionExtended(iD, internalSubscriptionId, storeSiteId, storeWebId);
		string lobSubscriptionIdHash = subscriptionExtended.GetLobSubscriptionIdHash();
		if (!lobSubscriptionIdHash.Equals(text))
		{
			ULS.SendTraceTag(2381202u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Subscription has been tampered. Provided={0} ActualEncoded={1}", lobSubscriptionIdHash, text);
			throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdTampered);
		}
		return subscriptionExtended;
	}

	internal static SubscriptionExtended GetBusinessSubscription(ExternalSubscriptionStoreItem subscription)
	{
		string externalSubscriptionId = subscription.ExternalSubscriptionId;
		Dictionary<string, object> lobSubscriptionId = DeserializeLobSubscriptionId(externalSubscriptionId);
		Guid id = subscription.Id;
		if (subscription.Subscriptions == null)
		{
			ULS.SendTraceTag(2381203u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SubscriptionStoreItem does not contain any subscriptions");
			throw new InvalidOperationException();
		}
		Guid iD = subscription.Subscriptions.ParentWeb.ID;
		Guid iD2 = subscription.Subscriptions.ParentWeb.Site.ID;
		return new SubscriptionExtended(lobSubscriptionId, id, iD2, iD);
	}
}
