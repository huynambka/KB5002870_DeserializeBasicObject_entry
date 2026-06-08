using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Library;

internal class EditorsTableBlob : CobaltTransientDataBlob
{
	[Serializable]
	public struct SerializableData
	{
		internal Dictionary<Guid, EditorsTableEntry> ClientTable;

		internal Dictionary<Guid, Tuple<long, string>> ClientUpdates;

		internal bool IsEndingSession;

		internal DateTime EndingSessionTimeout;

		internal bool IsDocumentCoauthored;

		internal ulong WaterlineKnowledge;

		internal Random RandomSaltGenerator;
	}

	private const int MaxClientProperties = 64;

	private const int MaxClientKeyLength = 256;

	private const int MaxClientValueLength = 10240;

	private const ulong s_waterlineIncrement = 16777216uL;

	private const ulong s_waterlineMask = 18446744073692774400uL;

	private const int s_waterlineShift = 24;

	private const long WaterlineTimeBaseInTicks = 619820479200000000L;

	private const long HalfSecondInTicks = 5000000L;

	private List<Guid> m_editorsUpdated = new List<Guid>();

	internal static readonly Guid EditorsPartitionId = SPFileFragmentManager.s_Partition2;

	public SerializableData _serializableData;

	private static readonly Type[] KnownTypes = new Type[27]
	{
		typeof(SerializableData),
		Type.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.Guid]]", throwOnError: false),
		Type.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.String]]", throwOnError: false),
		typeof(Atom).GetNestedType("AtomFromByteArray", BindingFlags.NonPublic),
		typeof(Atom),
		typeof(DoNotUseThisImmutableDictionary<string, Atom>),
		typeof(EditorsTableEntry),
		typeof(bool),
		typeof(byte),
		typeof(char),
		typeof(Dictionary<Guid, Tuple<long, string>>),
		typeof(Dictionary<Guid, EditorsTableEntry>),
		typeof(Dictionary<string, Atom>),
		typeof(KeyValuePair<Guid, EditorsTableEntry>),
		typeof(KeyValuePair<Guid, Tuple<long, string>>),
		typeof(KeyValuePair<string, Atom>),
		typeof(DateTime),
		typeof(Guid),
		typeof(short),
		typeof(int),
		typeof(int[]),
		typeof(long),
		typeof(object),
		typeof(Random),
		typeof(string),
		typeof(Tuple<long, string>),
		typeof(ulong)
	};

	public ulong Waterline => _serializableData.WaterlineKnowledge;

	public Dictionary<ArrayGuid, EditorsTableEntryNew> EditorsTableAsDictionary => _serializableData.ClientTable.ToDictionary((KeyValuePair<Guid, EditorsTableEntry> kv) => new ArrayGuid(kv.Key), (KeyValuePair<Guid, EditorsTableEntry> kv) => kv.Value.GetEditorsTableEntryNew());

	public string RoundtripId { get; set; }

	internal override Guid PartitionId => EditorsPartitionId;

	public EditorsTableBlob()
	{
		_serializableData = new SerializableData
		{
			RandomSaltGenerator = new Random(),
			ClientTable = new Dictionary<Guid, EditorsTableEntry>(),
			ClientUpdates = new Dictionary<Guid, Tuple<long, string>>(),
			IsEndingSession = false,
			EndingSessionTimeout = new DateTime(0L),
			IsDocumentCoauthored = false,
			WaterlineKnowledge = (ulong)((DateTime.UtcNow.Ticks - 619820479200000000L) / 10000000 << 24)
		};
		IncrementWaterline();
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
			ULS.SendTraceTag(593764767u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "EditorsTableBlob.DeserializeBlob: {0}. ERROR HANDLED and IGNORED.", ex.ToString());
			throw;
		}
	}

	internal override void OnWriteBlob()
	{
		IncrementWaterline();
		foreach (Guid item in m_editorsUpdated)
		{
			_serializableData.ClientUpdates[item] = new Tuple<long, string>(DateTime.UtcNow.Ticks, RoundtripId);
		}
	}

	private ulong IncrementWaterline()
	{
		_serializableData.WaterlineKnowledge += 16777216uL;
		_serializableData.WaterlineKnowledge &= 18446744073692774400uL;
		_serializableData.WaterlineKnowledge += (uint)_serializableData.RandomSaltGenerator.Next(16777216);
		return Waterline;
	}

	public void AddClient(Guid clientId, SPFile spfile, bool hasEditPermission, uint nTimeout)
	{
		string userName = null;
		string userLogin = null;
		string sipAddress = null;
		string emailAddress = null;
		nTimeout = Math.Min(nTimeout, 43200u);
		try
		{
			SPUser currentUser = spfile.Web.CurrentUser;
			userName = currentUser.Name;
			userLogin = currentUser.LoginName;
			emailAddress = currentUser.Email;
			try
			{
				sipAddress = currentUser.SipAddress;
			}
			catch (SystemException)
			{
			}
			catch (ApplicationException)
			{
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17363782u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "AddClient threw error: {0}. ERROR HANDLED and IGNORED.", ex3.Message.ToString());
		}
		AddClient(clientId, userName, userLogin, sipAddress, emailAddress, hasEditPermission, nTimeout, spfile);
	}

	public void AddClient(Guid clientId, string userName, string userLogin, string sipAddress, string emailAddress, bool hasEditPermission, uint nTimeout, SPFile spFile)
	{
		DateTime dtTimeout = DateTime.UtcNow.AddSeconds(nTimeout);
		if (_serializableData.ClientTable.ContainsKey(clientId))
		{
			CheckClientNotUpdatedTooRecently(clientId);
			if (dtTimeout.CompareTo(_serializableData.ClientTable[clientId].DtTimeout) > 0)
			{
				DoNotUseThisImmutableDictionary<string, Atom> properties = _serializableData.ClientTable[clientId].Properties;
				EditorsTableEntry value = new EditorsTableEntry(dtTimeout, clientId, userName, userLogin, sipAddress, emailAddress, hasEditPermission, properties);
				_serializableData.ClientTable[clientId] = value;
				m_editorsUpdated.Add(clientId);
			}
		}
		else
		{
			EditorsTableEntry value2 = new EditorsTableEntry(dtTimeout, clientId, userName, userLogin, sipAddress, emailAddress, hasEditPermission, DoNotUseThisImmutableDictionary<string, Atom>.Empty);
			_serializableData.ClientTable.Add(clientId, value2);
			m_editorsUpdated.Add(clientId);
		}
		ULS.SendTraceTag(17363783u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Editors Table: Client added [File={0}] [ClientId={1}] [Username={2}] [HasEditorPermission={3}] [TotalEditors={4}] [Timeout={5}]", spFile.Path, clientId, userName, hasEditPermission.ToString(), CountOfClients(), dtTimeout.ToString());
	}

	private void CheckClientNotUpdatedTooRecently(Guid clientId)
	{
		if (CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() || DateTime.UtcNow.Ticks >= _serializableData.ClientUpdates[clientId].Item1 + 5000000 || !(_serializableData.ClientUpdates[clientId].Item2 != RoundtripId))
		{
			return;
		}
		ULS.SendTraceTag(20574495u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Editors Table: ClientUpdatedTooRecently [ClientId={0}]", clientId);
		throw new ErrorException(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
	}

	public void AddProperty(Guid clientId, SPFile spfile, string clientKey, Atom clientValue)
	{
		if (!_serializableData.ClientTable.ContainsKey(clientId))
		{
			throw new ErrorException(ErrorValue.EditorClientIdNotFound);
		}
		EditorsTableEntry editorsTableEntry = _serializableData.ClientTable[clientId];
		DoNotUseThisImmutableDictionary<string, Atom> properties = editorsTableEntry.Properties;
		if (editorsTableEntry.Properties.Count >= 64)
		{
			throw new ErrorException(ErrorValue.EditorMetadataQuotaReached);
		}
		if (clientKey.Length >= 256 || clientValue.Length >= 10240)
		{
			throw new ErrorException(ErrorValue.EditorMetadataStringExceedsLengthLimit);
		}
		if (properties.ContainsKey(clientKey))
		{
			CheckClientNotUpdatedTooRecently(clientId);
			EditorsTableEntry value = EditorsTableEntry.CreateFromCopy(editorsTableEntry, null, null, null, null, null, null, false, editorsTableEntry.Properties.SetItemX(clientKey, clientValue));
			_serializableData.ClientTable[clientId] = value;
			m_editorsUpdated.Add(clientId);
		}
		else
		{
			_serializableData.ClientTable[clientId] = EditorsTableEntry.CreateFromCopy(editorsTableEntry, null, null, null, null, null, null, false, properties.AddX(clientKey, clientValue));
			m_editorsUpdated.Add(clientId);
		}
		ULS.SendTraceTag(17363784u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Editors Table: Property added [File={0}] [ClientId={1}] [Username={2}] [Property key={3} value={4}]", spfile.Path, clientId, spfile.Web.CurrentUser.Name, clientKey, clientValue);
	}

	public void RemoveClient(Guid clientId, SPFile spfile)
	{
		_serializableData.ClientTable.Remove(clientId);
		_serializableData.ClientUpdates.Remove(clientId);
		ULS.SendTraceTag(17363785u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Editors Table: Client removed [File={0}] [ClientId={1}] [Username={2}] [TotalEditors={3}]", spfile.Path, clientId, spfile.Web.CurrentUser.Name, CountOfClients());
	}

	public void ClearProperty(Guid clientId, SPFile spfile, string clientKey)
	{
		CheckClientNotUpdatedTooRecently(clientId);
		EditorsTableEntry editorsTableEntry = _serializableData.ClientTable[clientId];
		DoNotUseThisImmutableDictionary<string, Atom> properties = editorsTableEntry.Properties;
		_serializableData.ClientTable[clientId] = EditorsTableEntry.CreateFromCopy(editorsTableEntry, null, null, null, null, null, null, false, properties.RemoveX(clientKey));
		m_editorsUpdated.Add(clientId);
		ULS.SendTraceTag(17363786u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Editors Table: Property removed [File={0}] [ClientId={1}] [Username={2}] [Property key={3} value={4}]", spfile.Path, clientId, spfile.Web.CurrentUser.Name, clientKey);
	}

	public bool IsClientPresent(Guid clientId)
	{
		if (!_serializableData.ClientTable.ContainsKey(clientId))
		{
			return false;
		}
		return DateTime.UtcNow.CompareTo(_serializableData.ClientTable[clientId].DtTimeout) < 0;
	}

	public int CountOfClients()
	{
		int num = 0;
		if (_serializableData.ClientTable.Count > 0)
		{
			foreach (EditorsTableEntry value in _serializableData.ClientTable.Values)
			{
				if (DateTime.UtcNow.CompareTo(value.DtTimeout) < 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void PurgeExpiredClients()
	{
		List<Guid> list = new List<Guid>();
		foreach (EditorsTableEntry value in _serializableData.ClientTable.Values)
		{
			if (DateTime.UtcNow.CompareTo(value.DtTimeout) >= 0)
			{
				list.Add(value.ClientId);
			}
		}
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				_serializableData.ClientTable.Remove(list[i]);
			}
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

	public bool DocumentCoauthored()
	{
		return _serializableData.IsDocumentCoauthored;
	}

	public void SetDocumentCoauthored(bool fDocumentCoauthored)
	{
		_serializableData.IsDocumentCoauthored = fDocumentCoauthored;
	}
}
