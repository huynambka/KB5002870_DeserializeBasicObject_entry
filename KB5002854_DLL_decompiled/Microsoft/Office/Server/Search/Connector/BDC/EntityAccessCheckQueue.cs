using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class EntityAccessCheckQueue
{
	private IEntity entity;

	private Dictionary<string, Dictionary<string, LobSystemInstanceAccessCheckQueue>> lsToLsiQueues;

	internal IEntity Entity => entity;

	internal LobSystemInstanceAccessCheckQueue this[ILobSystemInstance lsi]
	{
		get
		{
			Util.EnsureNotNull("lsi", lsi);
			Dictionary<string, LobSystemInstanceAccessCheckQueue> value = null;
			string name = ((IMetadataStruct)lsi.GetLobSystem()).Name;
			lsToLsiQueues.TryGetValue(name, out value);
			if (value == null)
			{
				value = new Dictionary<string, LobSystemInstanceAccessCheckQueue>();
				lsToLsiQueues[name] = value;
			}
			LobSystemInstanceAccessCheckQueue value2 = null;
			value.TryGetValue(((IMetadataStruct)lsi).Name, out value2);
			if (value2 == null)
			{
				value2 = new LobSystemInstanceAccessCheckQueue(lsi);
				value[((IMetadataStruct)lsi).Name] = value2;
			}
			return value2;
		}
	}

	internal IEnumerable<LobSystemInstanceAccessCheckQueue> GetQueues()
	{
		foreach (KeyValuePair<string, Dictionary<string, LobSystemInstanceAccessCheckQueue>> lsPair in lsToLsiQueues)
		{
			KeyValuePair<string, Dictionary<string, LobSystemInstanceAccessCheckQueue>> keyValuePair = lsPair;
			foreach (KeyValuePair<string, LobSystemInstanceAccessCheckQueue> lsiQueuePair in keyValuePair.Value)
			{
				KeyValuePair<string, LobSystemInstanceAccessCheckQueue> keyValuePair2 = lsiQueuePair;
				yield return keyValuePair2.Value;
			}
		}
	}

	internal EntityAccessCheckQueue(IEntity entity)
	{
		Util.EnsureNotNull("entity", entity);
		this.entity = entity;
		lsToLsiQueues = new Dictionary<string, Dictionary<string, LobSystemInstanceAccessCheckQueue>>();
	}
}
