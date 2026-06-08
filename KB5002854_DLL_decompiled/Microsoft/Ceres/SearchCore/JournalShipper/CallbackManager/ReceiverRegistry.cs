using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal sealed class ReceiverRegistry : IReceiverRegistry
{
	private readonly ILogFront log;

	private readonly IDictionary<int, string> receiverIdMap = new Dictionary<int, string>();

	private readonly ISet<string> receivers = new SortedSet<string>();

	internal ReceiverRegistry(Config config)
	{
		log = config.CreateLogger((LogCategory)0);
	}

	public void RegisterReceiver(string member, int id)
	{
		if (receiverIdMap.ContainsKey(id))
		{
			if (!(receiverIdMap[id] != member))
			{
				((ILevelMessageLogger)log.TraceTag(8198049u, "RegisterReceiver", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 35)).Medium("Member {0} with id {1} is already registered. Likely lost unregister call from receiver.", new object[2] { member, id });
				return;
			}
			((ILevelMessageLogger)log.TraceTag(8198047u, "RegisterReceiver", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 25)).Medium("Conflict when registering journal receiver {0} with id {1}. Id {1} in use by member {2}. Assuming {2} is no longer with us but failed to unregister. Removing old registration and inserting new.", new object[3]
			{
				member,
				id,
				receiverIdMap[id]
			});
			receivers.Remove(receiverIdMap[id]);
			receiverIdMap.Remove(id);
		}
		else if (receiverIdMap.Values.Contains(member))
		{
			int key = receiverIdMap.First((KeyValuePair<int, string> s) => s.Value == member).Key;
			((ILevelMessageLogger)log.TraceTag(8198051u, "RegisterReceiver", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 44)).Medium("Conflict when registering journal receiver {0} with id {1}. Already registered with id {2}. Likely lost unregister call from receiver. ", new object[4] { "Removing old registration and inserting new.", member, id, key });
			receivers.Remove(member);
			receiverIdMap.Remove(key);
		}
		((ILevelMessageLogger)log.TraceTag(8198081u, "RegisterReceiver", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 53)).Medium("Registering receiver {0} with id {1}.", new object[2] { member, id });
		receiverIdMap.Add(id, member);
		receivers.Add(member);
	}

	public void UnRegisterReceiver(string member, int id)
	{
		if (receiverIdMap.ContainsKey(id))
		{
			if (receiverIdMap[id] == member)
			{
				((ILevelMessageLogger)log.TraceTag(8198083u, "UnRegisterReceiver", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 64)).Medium("Unregistering receiver {0}.", new object[1] { member });
				receiverIdMap.Remove(id);
				receivers.Remove(member);
			}
			else
			{
				((ILevelMessageLogger)log.TraceTag(8198085u, "UnRegisterReceiver", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 70)).Unexpected("Id {0} belongs to member {1} and not {2} as unregister call suggests.", new object[3]
				{
					id,
					receiverIdMap[id],
					member
				});
			}
		}
		else if (receiverIdMap.Values.Contains(member))
		{
			((ILevelMessageLogger)log.TraceTag(8198087u, "UnRegisterReceiver", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 77)).Unexpected("Member {0} is registered with id {1} and not {2} as unregister call suggests.", new object[3]
			{
				member,
				receiverIdMap.First((KeyValuePair<int, string> r) => r.Value == member).Key,
				id
			});
		}
		else
		{
			((ILevelMessageLogger)log.TraceTag(8198089u, "UnRegisterReceiver", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 83)).Unexpected("Member {0} with id {1} is not registered.", new object[2] { member, id });
		}
	}

	public string GetReceiverName(int receiverId)
	{
		receiverIdMap.TryGetValue(receiverId, out var value);
		if (value == null)
		{
			((ILevelMessageLogger)log.TraceTag(8198091u, "GetReceiverName", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\ReceiverRegistry.cs", 95)).Unexpected("Ignoring generation prepared call from unknown member with id {0}.", new object[1] { receiverId });
			return null;
		}
		return value;
	}
}
