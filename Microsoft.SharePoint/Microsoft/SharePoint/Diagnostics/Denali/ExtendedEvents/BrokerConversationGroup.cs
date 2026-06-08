using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002889 RID: 10377
	internal sealed class BrokerConversationGroup : SqlDenaliExtendedEvent
	{
		// Token: 0x170077EC RID: 30700
		// (get) Token: 0x06018A34 RID: 100916 RVA: 0x00929214 File Offset: 0x00927414
		// (set) Token: 0x06018A35 RID: 100917 RVA: 0x0092921C File Offset: 0x0092741C
		public SqlserverBrokerConversationGroupAction ConversationGroupAction { get; set; }

		// Token: 0x170077ED RID: 30701
		// (get) Token: 0x06018A36 RID: 100918 RVA: 0x00929225 File Offset: 0x00927425
		// (set) Token: 0x06018A37 RID: 100919 RVA: 0x0092922D File Offset: 0x0092742D
		public Guid ConversationGroupId { get; set; }

		// Token: 0x170077EE RID: 30702
		// (get) Token: 0x06018A38 RID: 100920 RVA: 0x00929236 File Offset: 0x00927436
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_conversation_group";
			}
		}

		// Token: 0x06018A39 RID: 100921 RVA: 0x00929240 File Offset: 0x00927440
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ConversationGroupAction = (SqlserverBrokerConversationGroupAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ConversationGroupId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
