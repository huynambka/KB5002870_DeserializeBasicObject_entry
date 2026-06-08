using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Serializable]
internal sealed class ChildStateData : IBinaryDeserializable, IBinarySerializable
{
	private byte[] _rawData;

	private ChildStateStatus _status;

	internal ChildStateStatus Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
		}
	}

	internal byte[] SessionStateData
	{
		get
		{
			return _rawData;
		}
		set
		{
			_rawData = value;
		}
	}

	internal ChildStateData(byte[] data, ChildStateStatus itemState)
	{
		if (data == null)
		{
			_rawData = new byte[0];
		}
		else
		{
			_rawData = data;
		}
		_status = itemState;
	}

	public ChildStateData()
	{
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteArray(_rawData, _rawData.Length);
		writer.WriteCompressedInt((int)_status);
	}

	void IBinaryDeserializable.Deserialize(EnhancedBinaryReader reader)
	{
		_rawData = reader.ReadByteArray();
		_status = (ChildStateStatus)reader.ReadCompressedInt();
	}

	internal static void UpdateStateInfoFromPTC(Document document, Dictionary<string, ChildStateData> stateItems)
	{
		foreach (KeyValuePair<string, ChildStateData> stateItem in stateItems)
		{
			switch (stateItem.Value.Status)
			{
			case ChildStateStatus.Updated:
			case ChildStateStatus.New:
				DocumentChildState.SetChildState(document, stateItem.Key, stateItem.Value.SessionStateData);
				break;
			case ChildStateStatus.Removed:
				if (document.ChildStateKeys.ContainsKey(stateItem.Key))
				{
					DocumentChildState.DeleteChildState(document, stateItem.Key);
				}
				break;
			}
		}
	}

	internal static Dictionary<string, ChildStateData> GetDirtyStateItems()
	{
		Dictionary<string, ChildStateData> dictionary = new Dictionary<string, ChildStateData>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, ChildStateData> stateDataItem in GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData).StateDataItems)
		{
			if (stateDataItem.Value.Status != ChildStateStatus.NoChange)
			{
				dictionary.Add(stateDataItem.Key, stateDataItem.Value);
			}
		}
		return dictionary;
	}
}
