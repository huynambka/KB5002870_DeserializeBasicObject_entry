using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Library
{
	// Token: 0x0200111E RID: 4382
	internal class SharedLockBlob : CobaltTransientDataBlob
	{
		// Token: 0x0600B008 RID: 45064 RVA: 0x0046D570 File Offset: 0x0046B770
		public SharedLockBlob()
		{
			this._serializableData = new SharedLockBlob.SerializableData
			{
				ClientTable = new Hashtable(),
				IsEndingSession = false,
				EndingSessionTimeout = new DateTime(0L),
				IsDocumentCoauthored = false
			};
		}

		// Token: 0x17003513 RID: 13587
		// (get) Token: 0x0600B009 RID: 45065 RVA: 0x0046D5BC File Offset: 0x0046B7BC
		internal override Guid PartitionId
		{
			get
			{
				return SharedLockBlob.SharedLockBlobPartitionId;
			}
		}

		// Token: 0x0600B00A RID: 45066 RVA: 0x0046D5C4 File Offset: 0x0046B7C4
		internal override void SerializeBlob(Stream serializeTo)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(serializeTo, this._serializableData);
		}

		// Token: 0x0600B00B RID: 45067 RVA: 0x0046D5EC File Offset: 0x0046B7EC
		internal override void DeserializeBlob(Stream serializeFrom)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			SPValidatingBinder spvalidatingBinder = new SPValidatingBinder(SharedLockBlob.KnownTypes, true, false, null);
			binaryFormatter.Binder = spvalidatingBinder;
			try
			{
				this._serializableData = (SharedLockBlob.SerializableData)binaryFormatter.Deserialize(serializeFrom);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(593764766U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "SharedLockBlob.DeserializeBlob: {0}. ERROR HANDLED and IGNORED.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x0600B00C RID: 45068 RVA: 0x0046D664 File Offset: 0x0046B864
		public void AddClient(Guid clientId, uint nTimeout, out bool alreadyExisted)
		{
			DateTime dateTime = DateTime.UtcNow.AddSeconds(nTimeout);
			alreadyExisted = false;
			if (this._serializableData.ClientTable.ContainsKey(this.ClientIdToHashTableKey(clientId)))
			{
				if (DateTime.UtcNow.CompareTo(this._serializableData.ClientTable[this.ClientIdToHashTableKey(clientId)]) > 0)
				{
					this._serializableData.ClientTable[this.ClientIdToHashTableKey(clientId)] = dateTime;
					alreadyExisted = true;
					ULS.SendTraceTag(17364488U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Client timeout updated in refcount blob: clientId: {0} Timeout: {1}", new object[]
					{
						this.ClientIdToHashTableKey(clientId),
						dateTime.ToString(CultureInfo.InvariantCulture)
					});
					return;
				}
			}
			else
			{
				this._serializableData.ClientTable.Add(this.ClientIdToHashTableKey(clientId), dateTime);
				ULS.SendTraceTag(17364489U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Client added to refcount blob: clientId: {0} Timeout: {1}", new object[]
				{
					this.ClientIdToHashTableKey(clientId),
					dateTime.ToString(CultureInfo.InvariantCulture)
				});
			}
		}

		// Token: 0x0600B00D RID: 45069 RVA: 0x0046D77C File Offset: 0x0046B97C
		public void RemoveClient(Guid clientId)
		{
			this._serializableData.ClientTable.Remove(this.ClientIdToHashTableKey(clientId));
			ULS.SendTraceTag(17364490U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Client removed from refcount blob: clientId: {0}", new object[] { this.ClientIdToHashTableKey(clientId) });
		}

		// Token: 0x0600B00E RID: 45070 RVA: 0x0046D7C8 File Offset: 0x0046B9C8
		public bool IsClientPresent(Guid clientId)
		{
			string text;
			return this.IsClientPresent(clientId, out text);
		}

		// Token: 0x0600B00F RID: 45071 RVA: 0x0046D7E0 File Offset: 0x0046B9E0
		public bool IsClientPresent(Guid clientId, out string reasonIfNotPresent)
		{
			reasonIfNotPresent = string.Empty;
			bool flag;
			if (!this._serializableData.ClientTable.ContainsKey(this.ClientIdToHashTableKey(clientId)))
			{
				reasonIfNotPresent = string.Format("There are {0} Clients and ClientId {1} is not one of them.", this._serializableData.ClientTable.Count, clientId);
				flag = false;
			}
			else
			{
				flag = DateTime.UtcNow.CompareTo(this._serializableData.ClientTable[this.ClientIdToHashTableKey(clientId)]) < 0;
				if (!flag)
				{
					reasonIfNotPresent = string.Format("ClientId {0} was expired.", clientId);
				}
			}
			return flag;
		}

		// Token: 0x0600B010 RID: 45072 RVA: 0x0046D878 File Offset: 0x0046BA78
		public int CountOfClients()
		{
			int num = 0;
			if (this._serializableData.ClientTable.Count > 0)
			{
				foreach (object obj in this._serializableData.ClientTable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (DateTime.UtcNow.CompareTo(dictionaryEntry.Value) < 0)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x0600B011 RID: 45073 RVA: 0x0046D904 File Offset: 0x0046BB04
		public void PurgeExpiredClients()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this._serializableData.ClientTable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (DateTime.UtcNow.CompareTo(dictionaryEntry.Value) >= 0)
				{
					arrayList.Add(dictionaryEntry.Key);
				}
			}
			for (int i = 0; i < arrayList.Count; i++)
			{
				this._serializableData.ClientTable.Remove(arrayList[i]);
			}
		}

		// Token: 0x0600B012 RID: 45074 RVA: 0x0046D9B4 File Offset: 0x0046BBB4
		public bool IsEndingSession()
		{
			if (DateTime.UtcNow.CompareTo(this._serializableData.EndingSessionTimeout) > 0)
			{
				this._serializableData.IsEndingSession = false;
			}
			return this._serializableData.IsEndingSession;
		}

		// Token: 0x0600B013 RID: 45075 RVA: 0x0046D9F4 File Offset: 0x0046BBF4
		public void SetEndingSessionFlag()
		{
			DateTime dateTime = DateTime.UtcNow.AddSeconds(60.0);
			this._serializableData.EndingSessionTimeout = dateTime;
			this._serializableData.IsEndingSession = true;
		}

		// Token: 0x0600B014 RID: 45076 RVA: 0x0046DA30 File Offset: 0x0046BC30
		public bool IsDocumentCoauthored()
		{
			return this._serializableData.IsDocumentCoauthored;
		}

		// Token: 0x0600B015 RID: 45077 RVA: 0x0046DA3D File Offset: 0x0046BC3D
		public void SetDocumentCoauthored(bool fDocumentCoauthored)
		{
			this._serializableData.IsDocumentCoauthored = fDocumentCoauthored;
		}

		// Token: 0x0600B016 RID: 45078 RVA: 0x0046DA4B File Offset: 0x0046BC4B
		private object ClientIdToHashTableKey(Guid clientId)
		{
			return clientId.ToString("B");
		}

		// Token: 0x04006504 RID: 25860
		public SharedLockBlob.SerializableData _serializableData;

		// Token: 0x04006505 RID: 25861
		internal static readonly Guid SharedLockBlobPartitionId = SPFileFragmentManager.s_Partition3;

		// Token: 0x04006506 RID: 25862
		private static readonly Type[] KnownTypes = new Type[]
		{
			typeof(SharedLockBlob.SerializableData),
			typeof(bool),
			typeof(Hashtable),
			typeof(DateTime),
			typeof(Guid)
		};

		// Token: 0x0200111F RID: 4383
		[Serializable]
		public struct SerializableData
		{
			// Token: 0x04006507 RID: 25863
			public Hashtable ClientTable;

			// Token: 0x04006508 RID: 25864
			public bool IsEndingSession;

			// Token: 0x04006509 RID: 25865
			public DateTime EndingSessionTimeout;

			// Token: 0x0400650A RID: 25866
			public bool IsDocumentCoauthored;
		}
	}
}
