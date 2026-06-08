using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A15 RID: 10773
	internal sealed class QueryRpcReleaseAccessor : SqlDenaliExtendedEvent
	{
		// Token: 0x17008191 RID: 33169
		// (get) Token: 0x06019F0A RID: 106250 RVA: 0x0093F5B7 File Offset: 0x0093D7B7
		// (set) Token: 0x06019F0B RID: 106251 RVA: 0x0093F5BF File Offset: 0x0093D7BF
		public ulong Accessor { get; set; }

		// Token: 0x17008192 RID: 33170
		// (get) Token: 0x06019F0C RID: 106252 RVA: 0x0093F5C8 File Offset: 0x0093D7C8
		// (set) Token: 0x06019F0D RID: 106253 RVA: 0x0093F5D0 File Offset: 0x0093D7D0
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008193 RID: 33171
		// (get) Token: 0x06019F0E RID: 106254 RVA: 0x0093F5D9 File Offset: 0x0093D7D9
		// (set) Token: 0x06019F0F RID: 106255 RVA: 0x0093F5E1 File Offset: 0x0093D7E1
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008194 RID: 33172
		// (get) Token: 0x06019F10 RID: 106256 RVA: 0x0093F5EA File Offset: 0x0093D7EA
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_release_accessor";
			}
		}

		// Token: 0x06019F11 RID: 106257 RVA: 0x0093F5F4 File Offset: 0x0093D7F4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
