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

namespace Microsoft.SharePoint.Library
{
	// Token: 0x02001104 RID: 4356
	internal class EditorsTableBlob : CobaltTransientDataBlob
	{
		// Token: 0x0600AF73 RID: 44915 RVA: 0x0046A060 File Offset: 0x00468260
		public EditorsTableBlob()
		{
			this._serializableData = new EditorsTableBlob.SerializableData
			{
				RandomSaltGenerator = new Random(),
				ClientTable = new Dictionary<Guid, EditorsTableEntry>(),
				ClientUpdates = new Dictionary<Guid, Tuple<long, string>>(),
				IsEndingSession = false,
				EndingSessionTimeout = new DateTime(0L),
				IsDocumentCoauthored = false,
				WaterlineKnowledge = (ulong)((ulong)((DateTime.UtcNow.Ticks - 619820479200000000L) / 10000000L) << 24)
			};
			this.IncrementWaterline();
		}

		// Token: 0x170034F4 RID: 13556
		// (get) Token: 0x0600AF74 RID: 44916 RVA: 0x0046A0FE File Offset: 0x004682FE
		public ulong Waterline
		{
			get
			{
				return this._serializableData.WaterlineKnowledge;
			}
		}

		// Token: 0x170034F5 RID: 13557
		// (get) Token: 0x0600AF75 RID: 44917 RVA: 0x0046A12C File Offset: 0x0046832C
		public Dictionary<ArrayGuid, EditorsTableEntryNew> EditorsTableAsDictionary
		{
			get
			{
				return this._serializableData.ClientTable.ToDictionary<KeyValuePair<Guid, EditorsTableEntry>, ArrayGuid, EditorsTableEntryNew>((KeyValuePair<Guid, EditorsTableEntry> kv) => new ArrayGuid(kv.Key, false, null), (KeyValuePair<Guid, EditorsTableEntry> kv) => kv.Value.GetEditorsTableEntryNew());
			}
		}

		// Token: 0x170034F6 RID: 13558
		// (get) Token: 0x0600AF76 RID: 44918 RVA: 0x0046A183 File Offset: 0x00468383
		// (set) Token: 0x0600AF77 RID: 44919 RVA: 0x0046A18B File Offset: 0x0046838B
		public string RoundtripId { get; set; }

		// Token: 0x170034F7 RID: 13559
		// (get) Token: 0x0600AF78 RID: 44920 RVA: 0x0046A194 File Offset: 0x00468394
		internal override Guid PartitionId
		{
			get
			{
				return EditorsTableBlob.EditorsPartitionId;
			}
		}

		// Token: 0x0600AF79 RID: 44921 RVA: 0x0046A19C File Offset: 0x0046839C
		internal override void SerializeBlob(Stream serializeTo)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(serializeTo, this._serializableData);
		}

		// Token: 0x0600AF7A RID: 44922 RVA: 0x0046A1C4 File Offset: 0x004683C4
		internal override void DeserializeBlob(Stream serializeFrom)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			SPValidatingBinder spvalidatingBinder = new SPValidatingBinder(EditorsTableBlob.KnownTypes, true, false, null);
			binaryFormatter.Binder = spvalidatingBinder;
			try
			{
				this._serializableData = (EditorsTableBlob.SerializableData)binaryFormatter.Deserialize(serializeFrom);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(593764767U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "EditorsTableBlob.DeserializeBlob: {0}. ERROR HANDLED and IGNORED.", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x0600AF7B RID: 44923 RVA: 0x0046A23C File Offset: 0x0046843C
		internal override void OnWriteBlob()
		{
			this.IncrementWaterline();
			foreach (Guid guid in this.m_editorsUpdated)
			{
				this._serializableData.ClientUpdates[guid] = new Tuple<long, string>(DateTime.UtcNow.Ticks, this.RoundtripId);
			}
		}

		// Token: 0x0600AF7C RID: 44924 RVA: 0x0046A2B8 File Offset: 0x004684B8
		private ulong IncrementWaterline()
		{
			this._serializableData.WaterlineKnowledge = this._serializableData.WaterlineKnowledge + 16777216UL;
			this._serializableData.WaterlineKnowledge = this._serializableData.WaterlineKnowledge & 18446744073692774400UL;
			this._serializableData.WaterlineKnowledge = this._serializableData.WaterlineKnowledge + (ulong)this._serializableData.RandomSaltGenerator.Next(16777216);
			return this.Waterline;
		}

		// Token: 0x0600AF7D RID: 44925 RVA: 0x0046A324 File Offset: 0x00468524
		public void AddClient(Guid clientId, SPFile spfile, bool hasEditPermission, uint nTimeout)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			nTimeout = Math.Min(nTimeout, 43200U);
			try
			{
				SPUser currentUser = spfile.Web.CurrentUser;
				text = currentUser.Name;
				text2 = currentUser.LoginName;
				text4 = currentUser.Email;
				try
				{
					text3 = currentUser.SipAddress;
				}
				catch (SystemException)
				{
				}
				catch (ApplicationException)
				{
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17363782U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "AddClient threw error: {0}. ERROR HANDLED and IGNORED.", new object[] { ex.Message.ToString() });
			}
			this.AddClient(clientId, text, text2, text3, text4, hasEditPermission, nTimeout, spfile);
		}

		// Token: 0x0600AF7E RID: 44926 RVA: 0x0046A3EC File Offset: 0x004685EC
		public void AddClient(Guid clientId, string userName, string userLogin, string sipAddress, string emailAddress, bool hasEditPermission, uint nTimeout, SPFile spFile)
		{
			DateTime dateTime = DateTime.UtcNow.AddSeconds(nTimeout);
			if (this._serializableData.ClientTable.ContainsKey(clientId))
			{
				this.CheckClientNotUpdatedTooRecently(clientId);
				if (dateTime.CompareTo(this._serializableData.ClientTable[clientId].DtTimeout) > 0)
				{
					DoNotUseThisImmutableDictionary<string, Atom> properties = this._serializableData.ClientTable[clientId].Properties;
					EditorsTableEntry editorsTableEntry = new EditorsTableEntry(dateTime, clientId, userName, userLogin, sipAddress, emailAddress, hasEditPermission, properties);
					this._serializableData.ClientTable[clientId] = editorsTableEntry;
					this.m_editorsUpdated.Add(clientId);
				}
			}
			else
			{
				EditorsTableEntry editorsTableEntry2 = new EditorsTableEntry(dateTime, clientId, userName, userLogin, sipAddress, emailAddress, hasEditPermission, DoNotUseThisImmutableDictionary<string, Atom>.Empty);
				this._serializableData.ClientTable.Add(clientId, editorsTableEntry2);
				this.m_editorsUpdated.Add(clientId);
			}
			ULS.SendTraceTag(17363783U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Editors Table: Client added [File={0}] [ClientId={1}] [Username={2}] [HasEditorPermission={3}] [TotalEditors={4}] [Timeout={5}]", new object[]
			{
				spFile.Path,
				clientId,
				userName,
				hasEditPermission.ToString(),
				this.CountOfClients(),
				dateTime.ToString()
			});
		}

		// Token: 0x0600AF7F RID: 44927 RVA: 0x0046A534 File Offset: 0x00468734
		private void CheckClientNotUpdatedTooRecently(Guid clientId)
		{
			if (CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled())
			{
				return;
			}
			if (DateTime.UtcNow.Ticks < this._serializableData.ClientUpdates[clientId].Item1 + 5000000L && this._serializableData.ClientUpdates[clientId].Item2 != this.RoundtripId)
			{
				ULS.SendTraceTag(20574495U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Editors Table: ClientUpdatedTooRecently [ClientId={0}]", new object[] { clientId });
				throw new ErrorException(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U), 0U);
			}
		}

		// Token: 0x0600AF80 RID: 44928 RVA: 0x0046A5D4 File Offset: 0x004687D4
		public void AddProperty(Guid clientId, SPFile spfile, string clientKey, Atom clientValue)
		{
			if (!this._serializableData.ClientTable.ContainsKey(clientId))
			{
				throw new ErrorException(ErrorValue.EditorClientIdNotFound, 0U);
			}
			EditorsTableEntry editorsTableEntry = this._serializableData.ClientTable[clientId];
			DoNotUseThisImmutableDictionary<string, Atom> properties = editorsTableEntry.Properties;
			if (editorsTableEntry.Properties.Count >= 64)
			{
				throw new ErrorException(ErrorValue.EditorMetadataQuotaReached, 0U);
			}
			if (clientKey.Length >= 256 || clientValue.Length >= 10240L)
			{
				throw new ErrorException(ErrorValue.EditorMetadataStringExceedsLengthLimit, 0U);
			}
			if (properties.ContainsKey(clientKey))
			{
				this.CheckClientNotUpdatedTooRecently(clientId);
				EditorsTableEntry editorsTableEntry2 = EditorsTableEntry.CreateFromCopy(editorsTableEntry, null, null, null, null, null, null, new bool?(false), editorsTableEntry.Properties.SetItemX(clientKey, clientValue));
				this._serializableData.ClientTable[clientId] = editorsTableEntry2;
				this.m_editorsUpdated.Add(clientId);
			}
			else
			{
				this._serializableData.ClientTable[clientId] = EditorsTableEntry.CreateFromCopy(editorsTableEntry, null, null, null, null, null, null, new bool?(false), properties.AddX(clientKey, clientValue));
				this.m_editorsUpdated.Add(clientId);
			}
			ULS.SendTraceTag(17363784U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Editors Table: Property added [File={0}] [ClientId={1}] [Username={2}] [Property key={3} value={4}]", new object[]
			{
				spfile.Path,
				clientId,
				spfile.Web.CurrentUser.Name,
				clientKey,
				clientValue
			});
		}

		// Token: 0x0600AF81 RID: 44929 RVA: 0x0046A75C File Offset: 0x0046895C
		public void RemoveClient(Guid clientId, SPFile spfile)
		{
			this._serializableData.ClientTable.Remove(clientId);
			this._serializableData.ClientUpdates.Remove(clientId);
			ULS.SendTraceTag(17363785U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Editors Table: Client removed [File={0}] [ClientId={1}] [Username={2}] [TotalEditors={3}]", new object[]
			{
				spfile.Path,
				clientId,
				spfile.Web.CurrentUser.Name,
				this.CountOfClients()
			});
		}

		// Token: 0x0600AF82 RID: 44930 RVA: 0x0046A7E0 File Offset: 0x004689E0
		public void ClearProperty(Guid clientId, SPFile spfile, string clientKey)
		{
			this.CheckClientNotUpdatedTooRecently(clientId);
			EditorsTableEntry editorsTableEntry = this._serializableData.ClientTable[clientId];
			DoNotUseThisImmutableDictionary<string, Atom> properties = editorsTableEntry.Properties;
			this._serializableData.ClientTable[clientId] = EditorsTableEntry.CreateFromCopy(editorsTableEntry, null, null, null, null, null, null, new bool?(false), properties.RemoveX(clientKey));
			this.m_editorsUpdated.Add(clientId);
			ULS.SendTraceTag(17363786U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Editors Table: Property removed [File={0}] [ClientId={1}] [Username={2}] [Property key={3} value={4}]", new object[]
			{
				spfile.Path,
				clientId,
				spfile.Web.CurrentUser.Name,
				clientKey
			});
		}

		// Token: 0x0600AF83 RID: 44931 RVA: 0x0046A8A0 File Offset: 0x00468AA0
		public bool IsClientPresent(Guid clientId)
		{
			return this._serializableData.ClientTable.ContainsKey(clientId) && DateTime.UtcNow.CompareTo(this._serializableData.ClientTable[clientId].DtTimeout) < 0;
		}

		// Token: 0x0600AF84 RID: 44932 RVA: 0x0046A8E8 File Offset: 0x00468AE8
		public int CountOfClients()
		{
			int num = 0;
			if (this._serializableData.ClientTable.Count > 0)
			{
				foreach (EditorsTableEntry editorsTableEntry in this._serializableData.ClientTable.Values)
				{
					if (DateTime.UtcNow.CompareTo(editorsTableEntry.DtTimeout) < 0)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x0600AF85 RID: 44933 RVA: 0x0046A970 File Offset: 0x00468B70
		public void PurgeExpiredClients()
		{
			List<Guid> list = new List<Guid>();
			foreach (EditorsTableEntry editorsTableEntry in this._serializableData.ClientTable.Values)
			{
				if (DateTime.UtcNow.CompareTo(editorsTableEntry.DtTimeout) >= 0)
				{
					list.Add(editorsTableEntry.ClientId);
				}
			}
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					this._serializableData.ClientTable.Remove(list[i]);
				}
			}
		}

		// Token: 0x0600AF86 RID: 44934 RVA: 0x0046AA24 File Offset: 0x00468C24
		public bool IsEndingSession()
		{
			if (DateTime.UtcNow.CompareTo(this._serializableData.EndingSessionTimeout) > 0)
			{
				this._serializableData.IsEndingSession = false;
			}
			return this._serializableData.IsEndingSession;
		}

		// Token: 0x0600AF87 RID: 44935 RVA: 0x0046AA64 File Offset: 0x00468C64
		public void SetEndingSessionFlag()
		{
			DateTime dateTime = DateTime.UtcNow.AddSeconds(60.0);
			this._serializableData.EndingSessionTimeout = dateTime;
			this._serializableData.IsEndingSession = true;
		}

		// Token: 0x0600AF88 RID: 44936 RVA: 0x0046AAA0 File Offset: 0x00468CA0
		public bool DocumentCoauthored()
		{
			return this._serializableData.IsDocumentCoauthored;
		}

		// Token: 0x0600AF89 RID: 44937 RVA: 0x0046AAAD File Offset: 0x00468CAD
		public void SetDocumentCoauthored(bool fDocumentCoauthored)
		{
			this._serializableData.IsDocumentCoauthored = fDocumentCoauthored;
		}

		// Token: 0x04006477 RID: 25719
		private const int MaxClientProperties = 64;

		// Token: 0x04006478 RID: 25720
		private const int MaxClientKeyLength = 256;

		// Token: 0x04006479 RID: 25721
		private const int MaxClientValueLength = 10240;

		// Token: 0x0400647A RID: 25722
		private const ulong s_waterlineIncrement = 16777216UL;

		// Token: 0x0400647B RID: 25723
		private const ulong s_waterlineMask = 18446744073692774400UL;

		// Token: 0x0400647C RID: 25724
		private const int s_waterlineShift = 24;

		// Token: 0x0400647D RID: 25725
		private const long WaterlineTimeBaseInTicks = 619820479200000000L;

		// Token: 0x0400647E RID: 25726
		private const long HalfSecondInTicks = 5000000L;

		// Token: 0x0400647F RID: 25727
		private List<Guid> m_editorsUpdated = new List<Guid>();

		// Token: 0x04006480 RID: 25728
		internal static readonly Guid EditorsPartitionId = SPFileFragmentManager.s_Partition2;

		// Token: 0x04006481 RID: 25729
		public EditorsTableBlob.SerializableData _serializableData;

		// Token: 0x04006482 RID: 25730
		private static readonly Type[] KnownTypes = new Type[]
		{
			typeof(EditorsTableBlob.SerializableData),
			Type.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.Guid]]", false),
			Type.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.String]]", false),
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

		// Token: 0x02001105 RID: 4357
		[Serializable]
		public struct SerializableData
		{
			// Token: 0x04006486 RID: 25734
			internal Dictionary<Guid, EditorsTableEntry> ClientTable;

			// Token: 0x04006487 RID: 25735
			internal Dictionary<Guid, Tuple<long, string>> ClientUpdates;

			// Token: 0x04006488 RID: 25736
			internal bool IsEndingSession;

			// Token: 0x04006489 RID: 25737
			internal DateTime EndingSessionTimeout;

			// Token: 0x0400648A RID: 25738
			internal bool IsDocumentCoauthored;

			// Token: 0x0400648B RID: 25739
			internal ulong WaterlineKnowledge;

			// Token: 0x0400648C RID: 25740
			internal Random RandomSaltGenerator;
		}
	}
}
