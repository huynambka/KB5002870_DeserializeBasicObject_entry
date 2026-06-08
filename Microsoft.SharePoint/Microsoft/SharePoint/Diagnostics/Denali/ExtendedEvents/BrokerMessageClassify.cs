using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002891 RID: 10385
	internal sealed class BrokerMessageClassify : SqlDenaliExtendedEvent
	{
		// Token: 0x1700782F RID: 30767
		// (get) Token: 0x06018AC2 RID: 101058 RVA: 0x00929B2E File Offset: 0x00927D2E
		// (set) Token: 0x06018AC3 RID: 101059 RVA: 0x00929B36 File Offset: 0x00927D36
		public int DelayedErrorNumber { get; set; }

		// Token: 0x17007830 RID: 30768
		// (get) Token: 0x06018AC4 RID: 101060 RVA: 0x00929B3F File Offset: 0x00927D3F
		// (set) Token: 0x06018AC5 RID: 101061 RVA: 0x00929B47 File Offset: 0x00927D47
		public SqlserverBrokerMessageSource MessageSource { get; set; }

		// Token: 0x17007831 RID: 30769
		// (get) Token: 0x06018AC6 RID: 101062 RVA: 0x00929B50 File Offset: 0x00927D50
		// (set) Token: 0x06018AC7 RID: 101063 RVA: 0x00929B58 File Offset: 0x00927D58
		public bool IsInitiator { get; set; }

		// Token: 0x17007832 RID: 30770
		// (get) Token: 0x06018AC8 RID: 101064 RVA: 0x00929B61 File Offset: 0x00927D61
		// (set) Token: 0x06018AC9 RID: 101065 RVA: 0x00929B69 File Offset: 0x00927D69
		public SqlserverBrokerRouteType RouteType { get; set; }

		// Token: 0x17007833 RID: 30771
		// (get) Token: 0x06018ACA RID: 101066 RVA: 0x00929B72 File Offset: 0x00927D72
		// (set) Token: 0x06018ACB RID: 101067 RVA: 0x00929B7A File Offset: 0x00927D7A
		public Guid ConversationId { get; set; }

		// Token: 0x17007834 RID: 30772
		// (get) Token: 0x06018ACC RID: 101068 RVA: 0x00929B83 File Offset: 0x00927D83
		// (set) Token: 0x06018ACD RID: 101069 RVA: 0x00929B8B File Offset: 0x00927D8B
		public string DelayedError { get; set; }

		// Token: 0x17007835 RID: 30773
		// (get) Token: 0x06018ACE RID: 101070 RVA: 0x00929B94 File Offset: 0x00927D94
		// (set) Token: 0x06018ACF RID: 101071 RVA: 0x00929B9C File Offset: 0x00927D9C
		public string NextHopBrokerInstance { get; set; }

		// Token: 0x17007836 RID: 30774
		// (get) Token: 0x06018AD0 RID: 101072 RVA: 0x00929BA5 File Offset: 0x00927DA5
		// (set) Token: 0x06018AD1 RID: 101073 RVA: 0x00929BAD File Offset: 0x00927DAD
		public string NextHopAddress { get; set; }

		// Token: 0x17007837 RID: 30775
		// (get) Token: 0x06018AD2 RID: 101074 RVA: 0x00929BB6 File Offset: 0x00927DB6
		// (set) Token: 0x06018AD3 RID: 101075 RVA: 0x00929BBE File Offset: 0x00927DBE
		public string ToBrokerInstance { get; set; }

		// Token: 0x17007838 RID: 30776
		// (get) Token: 0x06018AD4 RID: 101076 RVA: 0x00929BC7 File Offset: 0x00927DC7
		// (set) Token: 0x06018AD5 RID: 101077 RVA: 0x00929BCF File Offset: 0x00927DCF
		public string ToServiceName { get; set; }

		// Token: 0x17007839 RID: 30777
		// (get) Token: 0x06018AD6 RID: 101078 RVA: 0x00929BD8 File Offset: 0x00927DD8
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_message_classify";
			}
		}

		// Token: 0x06018AD7 RID: 101079 RVA: 0x00929BE0 File Offset: 0x00927DE0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DelayedErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageSource = (SqlserverBrokerMessageSource)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RouteType = (SqlserverBrokerRouteType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ConversationId = Guid.Parse(value);
				return;
			case 5:
				this.DelayedError = value;
				return;
			case 6:
				this.NextHopBrokerInstance = value;
				return;
			case 7:
				this.NextHopAddress = value;
				return;
			case 8:
				this.ToBrokerInstance = value;
				return;
			case 9:
				this.ToServiceName = value;
				return;
			default:
				return;
			}
		}
	}
}
