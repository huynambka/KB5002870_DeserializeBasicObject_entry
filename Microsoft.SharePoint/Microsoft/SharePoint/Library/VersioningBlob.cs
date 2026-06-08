using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Microsoft.SharePoint.Library
{
	// Token: 0x02001157 RID: 4439
	internal class VersioningBlob : CobaltTransientDataBlob
	{
		// Token: 0x0600B1D2 RID: 45522 RVA: 0x0047B790 File Offset: 0x00479990
		public VersioningBlob()
		{
			this._serializableData = new VersioningBlob.SerializableData
			{
				ShouldCreateNewVersionFromCrossSave = false,
				NextNewVersionTime = default(DateTime),
				IsFirstSave = true
			};
		}

		// Token: 0x1700355B RID: 13659
		// (get) Token: 0x0600B1D3 RID: 45523 RVA: 0x0047B7CF File Offset: 0x004799CF
		internal override Guid PartitionId
		{
			get
			{
				return VersioningBlob.VersioningPartitionId;
			}
		}

		// Token: 0x0600B1D4 RID: 45524 RVA: 0x0047B7D8 File Offset: 0x004799D8
		internal override void SerializeBlob(Stream serializeTo)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(serializeTo, this._serializableData);
		}

		// Token: 0x0600B1D5 RID: 45525 RVA: 0x0047B800 File Offset: 0x00479A00
		internal override void DeserializeBlob(Stream serializeFrom)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			this._serializableData = (VersioningBlob.SerializableData)binaryFormatter.Deserialize(serializeFrom);
		}

		// Token: 0x1700355C RID: 13660
		// (get) Token: 0x0600B1D6 RID: 45526 RVA: 0x0047B825 File Offset: 0x00479A25
		// (set) Token: 0x0600B1D7 RID: 45527 RVA: 0x0047B832 File Offset: 0x00479A32
		public bool CreateNewVersionFromCrossSave
		{
			get
			{
				return this._serializableData.ShouldCreateNewVersionFromCrossSave;
			}
			set
			{
				this._serializableData.ShouldCreateNewVersionFromCrossSave = value;
			}
		}

		// Token: 0x1700355D RID: 13661
		// (get) Token: 0x0600B1D8 RID: 45528 RVA: 0x0047B840 File Offset: 0x00479A40
		// (set) Token: 0x0600B1D9 RID: 45529 RVA: 0x0047B84D File Offset: 0x00479A4D
		public DateTime NextNewVersionTime
		{
			get
			{
				return this._serializableData.NextNewVersionTime;
			}
			set
			{
				this._serializableData.NextNewVersionTime = value;
			}
		}

		// Token: 0x1700355E RID: 13662
		// (get) Token: 0x0600B1DA RID: 45530 RVA: 0x0047B85B File Offset: 0x00479A5B
		// (set) Token: 0x0600B1DB RID: 45531 RVA: 0x0047B868 File Offset: 0x00479A68
		public bool FirstSave
		{
			get
			{
				return this._serializableData.IsFirstSave;
			}
			set
			{
				this._serializableData.IsFirstSave = value;
			}
		}

		// Token: 0x040065C3 RID: 26051
		private VersioningBlob.SerializableData _serializableData;

		// Token: 0x040065C4 RID: 26052
		internal static readonly Guid VersioningPartitionId = SPFileFragmentManager.s_Partition6;

		// Token: 0x02001158 RID: 4440
		[Serializable]
		private struct SerializableData
		{
			// Token: 0x040065C5 RID: 26053
			internal bool ShouldCreateNewVersionFromCrossSave;

			// Token: 0x040065C6 RID: 26054
			internal DateTime NextNewVersionTime;

			// Token: 0x040065C7 RID: 26055
			internal bool IsFirstSave;
		}
	}
}
