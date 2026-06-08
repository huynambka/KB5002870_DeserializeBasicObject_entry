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

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003861 RID: 14433
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SubscriptionExtended
	{
		// Token: 0x06021489 RID: 136329 RVA: 0x00B8B288 File Offset: 0x00B89488
		internal SubscriptionExtended(IDictionary<string, object> lobSubscriptionId, Guid internalSubscriptionId, Guid storeSiteId, Guid storeWebId)
		{
			this.LobSubscriptionId = lobSubscriptionId;
			this.InternalSubscriptionId = internalSubscriptionId;
			this.StoreSiteId = storeSiteId;
			this.StoreWebId = storeWebId;
		}

		// Token: 0x1700A854 RID: 43092
		// (get) Token: 0x0602148A RID: 136330 RVA: 0x00B8B2B0 File Offset: 0x00B894B0
		internal string SubscriptionHash
		{
			get
			{
				string lobSubscriptionIdHash = this.GetLobSubscriptionIdHash();
				object[] array = new object[]
				{
					lobSubscriptionIdHash,
					this.InternalSubscriptionId.ToString(),
					this.StoreSiteId.ToString(),
					this.StoreWebId.ToString()
				};
				Identity identity = new Identity(array);
				return identity.Serialize();
			}
		}

		// Token: 0x0602148B RID: 136331 RVA: 0x00B8B326 File Offset: 0x00B89526
		internal Microsoft.BusinessData.Runtime.Subscription GetSubscription()
		{
			return new Microsoft.BusinessData.Runtime.Subscription(this.LobSubscriptionId, this.SubscriptionHash);
		}

		// Token: 0x1700A855 RID: 43093
		// (get) Token: 0x0602148C RID: 136332 RVA: 0x00B8B339 File Offset: 0x00B89539
		// (set) Token: 0x0602148D RID: 136333 RVA: 0x00B8B341 File Offset: 0x00B89541
		internal IDictionary<string, object> LobSubscriptionId { get; private set; }

		// Token: 0x1700A856 RID: 43094
		// (get) Token: 0x0602148E RID: 136334 RVA: 0x00B8B34A File Offset: 0x00B8954A
		// (set) Token: 0x0602148F RID: 136335 RVA: 0x00B8B352 File Offset: 0x00B89552
		internal Guid InternalSubscriptionId { get; private set; }

		// Token: 0x1700A857 RID: 43095
		// (get) Token: 0x06021490 RID: 136336 RVA: 0x00B8B35B File Offset: 0x00B8955B
		// (set) Token: 0x06021491 RID: 136337 RVA: 0x00B8B363 File Offset: 0x00B89563
		internal Guid StoreSiteId { get; private set; }

		// Token: 0x1700A858 RID: 43096
		// (get) Token: 0x06021492 RID: 136338 RVA: 0x00B8B36C File Offset: 0x00B8956C
		// (set) Token: 0x06021493 RID: 136339 RVA: 0x00B8B374 File Offset: 0x00B89574
		internal Guid StoreWebId { get; private set; }

		// Token: 0x06021494 RID: 136340 RVA: 0x00B8B380 File Offset: 0x00B89580
		internal static string GetSerializedLobSubscriptionId(IDictionary<string, object> lobSubscriptionId)
		{
			List<object> list = new List<object>(lobSubscriptionId.Count * 2);
			IEnumerable<string> enumerable = lobSubscriptionId.Keys.OrderBy<string, string>((string key) => key);
			foreach (string text in enumerable)
			{
				list.Add(text);
				list.Add(lobSubscriptionId[text]);
			}
			Identity identity = new Identity(list.ToArray());
			return identity.Serialize();
		}

		// Token: 0x06021495 RID: 136341 RVA: 0x00B8B424 File Offset: 0x00B89624
		internal static Dictionary<string, object> DeserializeLobSubscriptionId(string serializedLobSubscriptionId)
		{
			Identity identity = Identity.Deserialize(serializedLobSubscriptionId);
			object[] identifierValues = identity.GetIdentifierValues();
			if (identifierValues.Length % 2 == 1)
			{
				ULS.SendTraceTag(2381200U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Number of keys and values in serializedLobSubscriptionId are mismatching");
				throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdTampered);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>(identifierValues.Length / 2);
			for (int i = 0; i < identifierValues.Length; i += 2)
			{
				string text = (string)identifierValues[i];
				dictionary[text] = identifierValues[i + 1];
			}
			return dictionary;
		}

		// Token: 0x06021496 RID: 136342 RVA: 0x00B8B498 File Offset: 0x00B89698
		private string GetLobSubscriptionIdHash()
		{
			string serializedLobSubscriptionId = SubscriptionExtended.GetSerializedLobSubscriptionId(this.LobSubscriptionId);
			byte[] array = FieldValueHelpers.GetHashAlgorithm().ComputeHash(Encoding.UTF8.GetBytes(serializedLobSubscriptionId));
			return new HashCode(array).ToString();
		}

		// Token: 0x06021497 RID: 136343 RVA: 0x00B8B4D4 File Offset: 0x00B896D4
		internal static SubscriptionExtended GetBusinessSubscription(Microsoft.BusinessData.Runtime.Subscription subscription)
		{
			Identity identity = Identity.Deserialize(subscription.Hash);
			object[] identifierValues = identity.GetIdentifierValues();
			if (identifierValues == null || identifierValues.Length != 4)
			{
				ULS.SendTraceTag(2381201U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Subscription has been tampered. identifierValues is null or has incorrect number of entries.");
				throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdTampered);
			}
			IDictionary<string, object> id = subscription.ID;
			string text = (string)identifierValues[0];
			Guid guid = new Guid((string)identifierValues[1]);
			Guid guid2 = new Guid((string)identifierValues[2]);
			Guid guid3 = new Guid((string)identifierValues[3]);
			SubscriptionExtended subscriptionExtended = new SubscriptionExtended(id, guid, guid2, guid3);
			string lobSubscriptionIdHash = subscriptionExtended.GetLobSubscriptionIdHash();
			if (!lobSubscriptionIdHash.Equals(text))
			{
				ULS.SendTraceTag(2381202U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Subscription has been tampered. Provided={0} ActualEncoded={1}", new object[] { lobSubscriptionIdHash, text });
				throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdTampered);
			}
			return subscriptionExtended;
		}

		// Token: 0x06021498 RID: 136344 RVA: 0x00B8B5AC File Offset: 0x00B897AC
		internal static SubscriptionExtended GetBusinessSubscription(ExternalSubscriptionStoreItem subscription)
		{
			string externalSubscriptionId = subscription.ExternalSubscriptionId;
			Dictionary<string, object> dictionary = SubscriptionExtended.DeserializeLobSubscriptionId(externalSubscriptionId);
			Guid id = subscription.Id;
			if (subscription.Subscriptions == null)
			{
				ULS.SendTraceTag(2381203U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "SubscriptionStoreItem does not contain any subscriptions");
				throw new InvalidOperationException();
			}
			Guid id2 = subscription.Subscriptions.ParentWeb.ID;
			Guid id3 = subscription.Subscriptions.ParentWeb.Site.ID;
			return new SubscriptionExtended(dictionary, id, id3, id2);
		}
	}
}
