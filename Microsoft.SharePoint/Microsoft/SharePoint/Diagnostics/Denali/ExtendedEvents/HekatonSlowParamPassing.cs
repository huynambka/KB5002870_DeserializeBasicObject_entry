using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002977 RID: 10615
	internal sealed class HekatonSlowParamPassing : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D32 RID: 32050
		// (get) Token: 0x060195AE RID: 103854 RVA: 0x009352EF File Offset: 0x009334EF
		// (set) Token: 0x060195AF RID: 103855 RVA: 0x009352F7 File Offset: 0x009334F7
		public uint DatabaseId { get; set; }

		// Token: 0x17007D33 RID: 32051
		// (get) Token: 0x060195B0 RID: 103856 RVA: 0x00935300 File Offset: 0x00933500
		// (set) Token: 0x060195B1 RID: 103857 RVA: 0x00935308 File Offset: 0x00933508
		public uint ObjectId { get; set; }

		// Token: 0x17007D34 RID: 32052
		// (get) Token: 0x060195B2 RID: 103858 RVA: 0x00935311 File Offset: 0x00933511
		// (set) Token: 0x060195B3 RID: 103859 RVA: 0x00935319 File Offset: 0x00933519
		public SqlserverHekatonSlowParamPassReason Reason { get; set; }

		// Token: 0x17007D35 RID: 32053
		// (get) Token: 0x060195B4 RID: 103860 RVA: 0x00935322 File Offset: 0x00933522
		// (set) Token: 0x060195B5 RID: 103861 RVA: 0x0093532A File Offset: 0x0093352A
		public uint ParameterIndex { get; set; }

		// Token: 0x17007D36 RID: 32054
		// (get) Token: 0x060195B6 RID: 103862 RVA: 0x00935333 File Offset: 0x00933533
		// (set) Token: 0x060195B7 RID: 103863 RVA: 0x0093533B File Offset: 0x0093353B
		public string ParameterName { get; set; }

		// Token: 0x17007D37 RID: 32055
		// (get) Token: 0x060195B8 RID: 103864 RVA: 0x00935344 File Offset: 0x00933544
		public override string EventName
		{
			get
			{
				return "sqlserver.hekaton_slow_param_passing";
			}
		}

		// Token: 0x060195B9 RID: 103865 RVA: 0x0093534C File Offset: 0x0093354C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Reason = (SqlserverHekatonSlowParamPassReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ParameterIndex = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ParameterName = value;
				return;
			default:
				return;
			}
		}
	}
}
