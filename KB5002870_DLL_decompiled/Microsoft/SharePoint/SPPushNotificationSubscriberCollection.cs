using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "PushNotificationSubscriberCollection", ServerTypeId = "{99676B16-B4C9-429A-B3D9-DE883C42C4D5}", CollectionIndexerMethodClientName = "GetByStoreId", CollectionChildItemType = typeof(SPPushNotificationSubscriber))]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPushNotificationSubscriberCollection : SPBaseCollection
{
	private IEnumerable<SPPushNotificationSubscriber> m_subscriberCollection;

	private SPWeb m_web;

	public SPPushNotificationSubscriber this[int index] => ItemAtIndex(index) as SPPushNotificationSubscriber;

	public override int Count => m_subscriberCollection.Count();

	internal override bool IsDirty => false;

	internal SPPushNotificationSubscriberCollection(SPWeb web, IEnumerable<SPPushNotificationSubscriber> subscriberCollection)
	{
		m_web = web;
		m_subscriberCollection = subscriberCollection;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		if (iIndex < 0 || iIndex >= Count)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(98758u, ULSCat.msoulscat_WSS_General, "iIndex", typeof(ArgumentOutOfRangeException));
		}
		return m_subscriberCollection.ElementAt(iIndex);
	}

	internal override void Undirty()
	{
	}

	[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
	internal SPPushNotificationSubscriber GetByStoreId(string id)
	{
		int storeItemId = Convert.ToInt32(id, CultureInfo.InvariantCulture);
		SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(m_web);
		return sPPushNotificationSubscriberProvider.ReadSubscriber(storeItemId);
	}
}
