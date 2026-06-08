using System.Collections.Generic;
using System.Web;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DocumentChildState
{
	internal sealed class StateInfo : IBinaryDeserializable, IBinarySerializable
	{
		private string _serializedKey;

		private int _size;

		private int _version;

		internal string SerializedKey => _serializedKey;

		internal int Size => _size;

		internal int Version => _version;

		public StateInfo()
		{
		}

		public StateInfo(string serializedKey, int size, int version)
		{
			_serializedKey = serializedKey;
			_size = size;
			_version = version;
		}

		void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
		{
			writer.Write(_serializedKey);
			writer.WriteCompressedInt(_size);
			writer.WriteCompressedInt(_version);
		}

		void IBinaryDeserializable.Deserialize(EnhancedBinaryReader reader)
		{
			_serializedKey = reader.ReadString();
			_size = reader.ReadCompressedInt();
			_version = reader.ReadCompressedInt();
		}
	}

	private static StateKey GetStateKeyInternal(Document doc, string key)
	{
		if (!doc.ChildStateKeys.TryGetValue(key, out var value))
		{
			return null;
		}
		return StateKey.ParseKey(value.SerializedKey);
	}

	internal static StateInfo GetStateInfo(Document doc, string key)
	{
		if (!doc.ChildStateKeys.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private static StateKey EnsureStateKeyInternal(Document doc, string key, int size)
	{
		StateKey stateKey = GetStateKeyInternal(doc, key);
		if (stateKey == null)
		{
			stateKey = StateKey.GenerateKey();
			doc.ChildStateKeys.Add(key, new StateInfo(stateKey.ToString(), size, 0));
		}
		return stateKey;
	}

	public static void SetChildState(Document doc, string key, byte[] bytes)
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			SetChildStateFromPTCProcess(key, bytes);
		}
		else
		{
			SetChildStateFromMainProcess(doc, key, bytes);
		}
	}

	private static void SetChildStateFromMainProcess(Document doc, string key, byte[] bytes)
	{
		StateKey stateKeyInternal = GetStateKeyInternal(doc, key);
		if (stateKeyInternal == null)
		{
			StateManager.GetManager(HttpContext.Current).CreateState(EnsureStateKeyInternal(doc, key, bytes.Length), bytes, FormsService.GetLocal().ActiveSessionsTimeout);
			return;
		}
		StateManager.GetManager(HttpContext.Current).UpdateState(stateKeyInternal, bytes, DocumentSessionStateManager.SessionStateTimeout);
		StateInfo stateInfo = doc.ChildStateKeys[key];
		doc.ChildStateKeys[key] = new StateInfo(stateInfo.SerializedKey, bytes.Length, stateInfo.Version + 1);
	}

	private static void SetChildStateFromPTCProcess(string key, byte[] bytes)
	{
		Dictionary<string, ChildStateData> stateDataItems = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData).StateDataItems;
		if (stateDataItems.TryGetValue(key, out var value))
		{
			value.SessionStateData = bytes;
			value.Status = ChildStateStatus.Updated;
		}
		else
		{
			stateDataItems.Add(key, new ChildStateData(bytes, ChildStateStatus.New));
		}
	}

	public static byte[] GetChildState(Document doc, string key)
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			return GetChildStateFromPTCProcess(key);
		}
		return GetChildStateFromMainProcess(doc, key);
	}

	private static byte[] GetChildStateFromMainProcess(Document doc, string key)
	{
		StateKey stateKeyInternal = GetStateKeyInternal(doc, key);
		if (stateKeyInternal == null)
		{
			return null;
		}
		return StateManager.GetManager(HttpContext.Current).PeekState(stateKeyInternal);
	}

	private static byte[] GetChildStateFromPTCProcess(string key)
	{
		Dictionary<string, ChildStateData> stateDataItems = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData).StateDataItems;
		if (stateDataItems.TryGetValue(key, out var value))
		{
			return value.SessionStateData;
		}
		return null;
	}

	public static void DeleteChildState(Document doc, string key)
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			DeleteChildStateFromPTCProcess(key);
		}
		else
		{
			DeleteChildStateFromMainProcess(doc, key);
		}
	}

	private static void DeleteChildStateFromMainProcess(Document doc, string key)
	{
		StateKey stateKeyInternal = GetStateKeyInternal(doc, key);
		if (stateKeyInternal != null)
		{
			StateManager.GetManager(HttpContext.Current).DeleteState(stateKeyInternal);
		}
		doc.ChildStateKeys.Remove(key);
	}

	private static void DeleteChildStateFromPTCProcess(string key)
	{
		Dictionary<string, ChildStateData> stateDataItems = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData).StateDataItems;
		if (stateDataItems.TryGetValue(key, out var value))
		{
			value.SessionStateData = new byte[0];
			value.Status = ChildStateStatus.Removed;
		}
	}

	public static void DeleteAllChildState(Document doc)
	{
		string[] array = new string[doc.ChildStateKeys.Count];
		doc.ChildStateKeys.Keys.CopyTo(array, 0);
		string[] array2 = array;
		foreach (string key in array2)
		{
			DeleteChildState(doc, key);
		}
	}

	public static void RefreshAllChildState(Document doc)
	{
		foreach (string key in doc.ChildStateKeys.Keys)
		{
			StateManager.GetManager(HttpContext.Current).RefreshState(GetStateKeyInternal(doc, key));
		}
	}

	internal static int GetTotalChildStateSize(Document doc)
	{
		int num = 0;
		foreach (StateInfo value in doc.ChildStateKeys.Values)
		{
			num += value.Size;
		}
		return num;
	}

	internal static bool HasChildState(Document doc)
	{
		return doc.ChildStateKeys.Count > 0;
	}
}
