using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Library;

internal class SharedLockBlob : CobaltTransientDataBlob
{
	[Serializable]
	public struct SerializableData
	{
		public Hashtable ClientTable;

		public bool IsEndingSession;

		public DateTime EndingSessionTimeout;

		public bool IsDocumentCoauthored;
	}

	public SerializableData _serializableData;

	internal static readonly Guid SharedLockBlobPartitionId = SPFileFragmentManager.s_Partition3;

	private static readonly Type[] KnownTypes = new Type[5]
	{
		typeof(SerializableData),
		typeof(bool),
		typeof(Hashtable),
		typeof(DateTime),
		typeof(Guid)
	};

	internal override Guid PartitionId => SharedLockBlobPartitionId;

	public SharedLockBlob()
	{
		_serializableData = new SerializableData
		{
			ClientTable = new Hashtable(),
			IsEndingSession = false,
			EndingSessionTimeout = new DateTime(0L),
			IsDocumentCoauthored = false
		};
	}

	internal override void SerializeBlob(Stream serializeTo)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(serializeTo, _serializableData);
	}

	internal override void DeserializeBlob(Stream serializeFrom)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		SPValidatingBinder binder = new SPValidatingBinder(KnownTypes, allowAllEnums: true, throwException: false);
		binaryFormatter.Binder = binder;
		try
		{
			_serializableData = (SerializableData)binaryFormatter.Deserialize(serializeFrom);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(593764766u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "SharedLockBlob.DeserializeBlob: {0}. ERROR HANDLED and IGNORED.", ex.ToString());
			throw;
		}
	}

	public void AddClient(Guid clientId, uint nTimeout, out bool alreadyExisted)
	{
		DateTime dateTime = DateTime.UtcNow.AddSeconds(nTimeout);
		alreadyExisted = false;
		if (_serializableData.ClientTable.ContainsKey(ClientIdToHashTableKey(clientId)))
		{
			if (DateTime.UtcNow.CompareTo(_serializableData.ClientTable[ClientIdToHashTableKey(clientId)]) > 0)
			{
				_serializableData.ClientTable[ClientIdToHashTableKey(clientId)] = dateTime;
				alreadyExisted = true;
				ULS.SendTraceTag(17364488u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Client timeout updated in refcount blob: clientId: {0} Timeout: {1}", ClientIdToHashTableKey(clientId), dateTime.ToString(CultureInfo.InvariantCulture));
			}
		}
		else
		{
			_serializableData.ClientTable.Add(ClientIdToHashTableKey(clientId), dateTime);
			ULS.SendTraceTag(17364489u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Client added to refcount blob: clientId: {0} Timeout: {1}", ClientIdToHashTableKey(clientId), dateTime.ToString(CultureInfo.InvariantCulture));
		}
	}

	public void RemoveClient(Guid clientId)
	{
		_serializableData.ClientTable.Remove(ClientIdToHashTableKey(clientId));
		ULS.SendTraceTag(17364490u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Client removed from refcount blob: clientId: {0}", ClientIdToHashTableKey(clientId));
	}

	public bool IsClientPresent(Guid clientId)
	{
		string reasonIfNotPresent;
		return IsClientPresent(clientId, out reasonIfNotPresent);
	}

	public bool IsClientPresent(Guid clientId, out string reasonIfNotPresent)
	{
		reasonIfNotPresent = string.Empty;
		bool flag;
		if (!_serializableData.ClientTable.ContainsKey(ClientIdToHashTableKey(clientId)))
		{
			reasonIfNotPresent = $"There are {_serializableData.ClientTable.Count} Clients and ClientId {clientId} is not one of them.";
			flag = false;
		}
		else
		{
			flag = DateTime.UtcNow.CompareTo(_serializableData.ClientTable[ClientIdToHashTableKey(clientId)]) < 0;
			if (!flag)
			{
				reasonIfNotPresent = $"ClientId {clientId} was expired.";
			}
		}
		return flag;
	}

	public int CountOfClients()
	{
		int num = 0;
		if (_serializableData.ClientTable.Count > 0)
		{
			foreach (DictionaryEntry item in _serializableData.ClientTable)
			{
				if (DateTime.UtcNow.CompareTo(item.Value) < 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void PurgeExpiredClients()
	{
		ArrayList arrayList = new ArrayList();
		foreach (DictionaryEntry item in _serializableData.ClientTable)
		{
			if (DateTime.UtcNow.CompareTo(item.Value) >= 0)
			{
				arrayList.Add(item.Key);
			}
		}
		for (int i = 0; i < arrayList.Count; i++)
		{
			_serializableData.ClientTable.Remove(arrayList[i]);
		}
	}

	public bool IsEndingSession()
	{
		if (DateTime.UtcNow.CompareTo(_serializableData.EndingSessionTimeout) > 0)
		{
			_serializableData.IsEndingSession = false;
		}
		return _serializableData.IsEndingSession;
	}

	public void SetEndingSessionFlag()
	{
		DateTime endingSessionTimeout = DateTime.UtcNow.AddSeconds(60.0);
		_serializableData.EndingSessionTimeout = endingSessionTimeout;
		_serializableData.IsEndingSession = true;
	}

	public bool IsDocumentCoauthored()
	{
		return _serializableData.IsDocumentCoauthored;
	}

	public void SetDocumentCoauthored(bool fDocumentCoauthored)
	{
		_serializableData.IsDocumentCoauthored = fDocumentCoauthored;
	}

	private object ClientIdToHashTableKey(Guid clientId)
	{
		return clientId.ToString("B");
	}
}
