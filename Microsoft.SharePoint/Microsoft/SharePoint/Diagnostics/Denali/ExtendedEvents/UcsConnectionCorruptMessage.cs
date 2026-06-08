using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A73 RID: 10867
	internal sealed class UcsConnectionCorruptMessage : SqlDenaliExtendedEvent
	{
		// Token: 0x17008388 RID: 33672
		// (get) Token: 0x0601A356 RID: 107350 RVA: 0x00943E51 File Offset: 0x00942051
		// (set) Token: 0x0601A357 RID: 107351 RVA: 0x00943E59 File Offset: 0x00942059
		public int MessageClass { get; set; }

		// Token: 0x17008389 RID: 33673
		// (get) Token: 0x0601A358 RID: 107352 RVA: 0x00943E62 File Offset: 0x00942062
		// (set) Token: 0x0601A359 RID: 107353 RVA: 0x00943E6A File Offset: 0x0094206A
		public int MessageProtocol { get; set; }

		// Token: 0x1700838A RID: 33674
		// (get) Token: 0x0601A35A RID: 107354 RVA: 0x00943E73 File Offset: 0x00942073
		// (set) Token: 0x0601A35B RID: 107355 RVA: 0x00943E7B File Offset: 0x0094207B
		public int MessageSize { get; set; }

		// Token: 0x1700838B RID: 33675
		// (get) Token: 0x0601A35C RID: 107356 RVA: 0x00943E84 File Offset: 0x00942084
		// (set) Token: 0x0601A35D RID: 107357 RVA: 0x00943E8C File Offset: 0x0094208C
		public int EncryptedOffset { get; set; }

		// Token: 0x1700838C RID: 33676
		// (get) Token: 0x0601A35E RID: 107358 RVA: 0x00943E95 File Offset: 0x00942095
		// (set) Token: 0x0601A35F RID: 107359 RVA: 0x00943E9D File Offset: 0x0094209D
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x1700838D RID: 33677
		// (get) Token: 0x0601A360 RID: 107360 RVA: 0x00943EA6 File Offset: 0x009420A6
		// (set) Token: 0x0601A361 RID: 107361 RVA: 0x00943EAE File Offset: 0x009420AE
		public Guid ConnectionId { get; set; }

		// Token: 0x1700838E RID: 33678
		// (get) Token: 0x0601A362 RID: 107362 RVA: 0x00943EB7 File Offset: 0x009420B7
		// (set) Token: 0x0601A363 RID: 107363 RVA: 0x00943EBF File Offset: 0x009420BF
		public string Address { get; set; }

		// Token: 0x1700838F RID: 33679
		// (get) Token: 0x0601A364 RID: 107364 RVA: 0x00943EC8 File Offset: 0x009420C8
		// (set) Token: 0x0601A365 RID: 107365 RVA: 0x00943ED0 File Offset: 0x009420D0
		public string MessageCorruption { get; set; }

		// Token: 0x17008390 RID: 33680
		// (get) Token: 0x0601A366 RID: 107366 RVA: 0x00943ED9 File Offset: 0x009420D9
		public override string EventName
		{
			get
			{
				return "ucs.ucs_connection_corrupt_message";
			}
		}

		// Token: 0x0601A367 RID: 107367 RVA: 0x00943EE0 File Offset: 0x009420E0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageClass = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageProtocol = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageSize = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.EncryptedOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 6:
				this.Address = value;
				return;
			case 7:
				this.MessageCorruption = value;
				return;
			default:
				return;
			}
		}
	}
}
