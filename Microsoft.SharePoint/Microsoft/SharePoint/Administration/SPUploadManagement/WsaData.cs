using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002C6 RID: 710
	[DataContract]
	internal class WsaData
	{
		// Token: 0x06002340 RID: 9024 RVA: 0x001E82E4 File Offset: 0x001E64E4
		internal WsaData(long startTime)
		{
			this.StartTime = startTime;
			this.EndTime = 0L;
			this.CorrelationId = null;
			this.Flags = 16U;
			this.DictWsaSatapoints = new Dictionary<uint, WsaDatapoint>();
			this.DictWsaStreams = new Dictionary<uint, WsaStreamEntry>();
			this.NumStreamBytes = 0U;
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x001E8332 File Offset: 0x001E6532
		// (set) Token: 0x06002342 RID: 9026 RVA: 0x001E833A File Offset: 0x001E653A
		[DataMember(IsRequired = true)]
		internal long StartTime { get; set; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x001E8343 File Offset: 0x001E6543
		// (set) Token: 0x06002344 RID: 9028 RVA: 0x001E834B File Offset: 0x001E654B
		[DataMember(IsRequired = true)]
		internal long EndTime { get; set; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06002345 RID: 9029 RVA: 0x001E8354 File Offset: 0x001E6554
		// (set) Token: 0x06002346 RID: 9030 RVA: 0x001E835C File Offset: 0x001E655C
		[DataMember(IsRequired = true)]
		internal uint Flags { get; set; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x001E8365 File Offset: 0x001E6565
		// (set) Token: 0x06002348 RID: 9032 RVA: 0x001E836D File Offset: 0x001E656D
		[DataMember(IsRequired = false)]
		internal string CorrelationId { get; set; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002349 RID: 9033 RVA: 0x001E8376 File Offset: 0x001E6576
		// (set) Token: 0x0600234A RID: 9034 RVA: 0x001E837E File Offset: 0x001E657E
		internal uint NumStreamBytes { get; set; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x0600234B RID: 9035 RVA: 0x001E8387 File Offset: 0x001E6587
		// (set) Token: 0x0600234C RID: 9036 RVA: 0x001E839C File Offset: 0x001E659C
		[DataMember(Name = "wsaDatapoints", IsRequired = true)]
		internal WsaDatapoint[] WsaDatapoints
		{
			get
			{
				return this.DictWsaSatapoints.Values.ToArray<WsaDatapoint>();
			}
			set
			{
				WsaData.ConfirmNotNull(value, "WsaDatapointsValue");
				for (int i = 0; i < value.Length; i++)
				{
					WsaDatapoint wsaDatapoint = value[i];
					WsaData.ConfirmNotNull(wsaDatapoint, "datapoint");
					this.DictWsaSatapoints[wsaDatapoint.Id] = wsaDatapoint;
				}
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x0600234D RID: 9037 RVA: 0x001E83E5 File Offset: 0x001E65E5
		// (set) Token: 0x0600234E RID: 9038 RVA: 0x001E83F8 File Offset: 0x001E65F8
		[DataMember(Name = "wsaStreams", IsRequired = true)]
		internal WsaStreamEntry[] WsaStreams
		{
			get
			{
				return this.DictWsaStreams.Values.ToArray<WsaStreamEntry>();
			}
			set
			{
				WsaData.ConfirmNotNull(value, "WsaStreamsValue");
				for (int i = 0; i < value.Length; i++)
				{
					WsaStreamEntry wsaStreamEntry = value[i];
					WsaData.ConfirmNotNull(wsaStreamEntry, "wsaStream");
					this.DictWsaStreams[wsaStreamEntry.Id] = wsaStreamEntry;
				}
			}
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x001E8441 File Offset: 0x001E6641
		internal static void ConfirmNotNull(object value, string parameterName)
		{
			if (value == null)
			{
				throw new ArgumentNullException(parameterName);
			}
		}

		// Token: 0x040017A5 RID: 6053
		internal Dictionary<uint, WsaDatapoint> DictWsaSatapoints;

		// Token: 0x040017A6 RID: 6054
		internal Dictionary<uint, WsaStreamEntry> DictWsaStreams;
	}
}
