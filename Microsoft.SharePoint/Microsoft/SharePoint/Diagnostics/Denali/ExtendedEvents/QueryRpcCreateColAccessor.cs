using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F3 RID: 10739
	internal sealed class QueryRpcCreateColAccessor : SqlDenaliExtendedEvent
	{
		// Token: 0x1700811E RID: 33054
		// (get) Token: 0x06019E02 RID: 105986 RVA: 0x0093E557 File Offset: 0x0093C757
		// (set) Token: 0x06019E03 RID: 105987 RVA: 0x0093E55F File Offset: 0x0093C75F
		public ulong Accessor { get; set; }

		// Token: 0x1700811F RID: 33055
		// (get) Token: 0x06019E04 RID: 105988 RVA: 0x0093E568 File Offset: 0x0093C768
		// (set) Token: 0x06019E05 RID: 105989 RVA: 0x0093E570 File Offset: 0x0093C770
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008120 RID: 33056
		// (get) Token: 0x06019E06 RID: 105990 RVA: 0x0093E579 File Offset: 0x0093C779
		// (set) Token: 0x06019E07 RID: 105991 RVA: 0x0093E581 File Offset: 0x0093C781
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008121 RID: 33057
		// (get) Token: 0x06019E08 RID: 105992 RVA: 0x0093E58A File Offset: 0x0093C78A
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_create_col_accessor";
			}
		}

		// Token: 0x06019E09 RID: 105993 RVA: 0x0093E594 File Offset: 0x0093C794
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
