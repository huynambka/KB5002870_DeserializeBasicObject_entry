using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.PushNotificationSubscriberCollection", ServerTypeId = "{99676b16-b4c9-429a-b3d9-de883c42c4d5}")]
public sealed class PushNotificationSubscriberCollection : ClientObjectCollection<PushNotificationSubscriber>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public PushNotificationSubscriberCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public PushNotificationSubscriber GetByStoreId(string id)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, PushNotificationSubscriber> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByStoreId", out var value))
		{
			dictionary = (Dictionary<string, PushNotificationSubscriber>)value;
		}
		else
		{
			dictionary = new Dictionary<string, PushNotificationSubscriber>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByStoreId"] = dictionary;
		}
		PushNotificationSubscriber value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new PushNotificationSubscriber(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByStoreId", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}
}
