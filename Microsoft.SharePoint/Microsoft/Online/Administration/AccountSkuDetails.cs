using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005FF RID: 1535
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "AccountSkuDetails", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class AccountSkuDetails : IExtensibleDataObject
	{
		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06003873 RID: 14451 RVA: 0x001FA11E File Offset: 0x001F831E
		// (set) Token: 0x06003874 RID: 14452 RVA: 0x001FA126 File Offset: 0x001F8326
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06003875 RID: 14453 RVA: 0x001FA12F File Offset: 0x001F832F
		// (set) Token: 0x06003876 RID: 14454 RVA: 0x001FA137 File Offset: 0x001F8337
		[DataMember]
		public string AccountName
		{
			get
			{
				return this.AccountNameField;
			}
			set
			{
				this.AccountNameField = value;
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x06003877 RID: 14455 RVA: 0x001FA140 File Offset: 0x001F8340
		// (set) Token: 0x06003878 RID: 14456 RVA: 0x001FA148 File Offset: 0x001F8348
		[DataMember]
		public Guid AccountObjectId
		{
			get
			{
				return this.AccountObjectIdField;
			}
			set
			{
				this.AccountObjectIdField = value;
			}
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x06003879 RID: 14457 RVA: 0x001FA151 File Offset: 0x001F8351
		// (set) Token: 0x0600387A RID: 14458 RVA: 0x001FA159 File Offset: 0x001F8359
		[DataMember]
		public string AccountSkuId
		{
			get
			{
				return this.AccountSkuIdField;
			}
			set
			{
				this.AccountSkuIdField = value;
			}
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x0600387B RID: 14459 RVA: 0x001FA162 File Offset: 0x001F8362
		// (set) Token: 0x0600387C RID: 14460 RVA: 0x001FA16A File Offset: 0x001F836A
		[DataMember]
		public int ActiveUnits
		{
			get
			{
				return this.ActiveUnitsField;
			}
			set
			{
				this.ActiveUnitsField = value;
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x0600387D RID: 14461 RVA: 0x001FA173 File Offset: 0x001F8373
		// (set) Token: 0x0600387E RID: 14462 RVA: 0x001FA17B File Offset: 0x001F837B
		[DataMember]
		public int ConsumedUnits
		{
			get
			{
				return this.ConsumedUnitsField;
			}
			set
			{
				this.ConsumedUnitsField = value;
			}
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x0600387F RID: 14463 RVA: 0x001FA184 File Offset: 0x001F8384
		// (set) Token: 0x06003880 RID: 14464 RVA: 0x001FA18C File Offset: 0x001F838C
		[DataMember]
		public int LockedOutUnits
		{
			get
			{
				return this.LockedOutUnitsField;
			}
			set
			{
				this.LockedOutUnitsField = value;
			}
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06003881 RID: 14465 RVA: 0x001FA195 File Offset: 0x001F8395
		// (set) Token: 0x06003882 RID: 14466 RVA: 0x001FA19D File Offset: 0x001F839D
		[DataMember]
		public ServiceStatus[] ServiceStatus
		{
			get
			{
				return this.ServiceStatusField;
			}
			set
			{
				this.ServiceStatusField = value;
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06003883 RID: 14467 RVA: 0x001FA1A6 File Offset: 0x001F83A6
		// (set) Token: 0x06003884 RID: 14468 RVA: 0x001FA1AE File Offset: 0x001F83AE
		[DataMember]
		public Guid SkuId
		{
			get
			{
				return this.SkuIdField;
			}
			set
			{
				this.SkuIdField = value;
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06003885 RID: 14469 RVA: 0x001FA1B7 File Offset: 0x001F83B7
		// (set) Token: 0x06003886 RID: 14470 RVA: 0x001FA1BF File Offset: 0x001F83BF
		[DataMember]
		public string SkuPartNumber
		{
			get
			{
				return this.SkuPartNumberField;
			}
			set
			{
				this.SkuPartNumberField = value;
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06003887 RID: 14471 RVA: 0x001FA1C8 File Offset: 0x001F83C8
		// (set) Token: 0x06003888 RID: 14472 RVA: 0x001FA1D0 File Offset: 0x001F83D0
		[DataMember]
		public Guid[] SubscriptionIds
		{
			get
			{
				return this.SubscriptionIdsField;
			}
			set
			{
				this.SubscriptionIdsField = value;
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06003889 RID: 14473 RVA: 0x001FA1D9 File Offset: 0x001F83D9
		// (set) Token: 0x0600388A RID: 14474 RVA: 0x001FA1E1 File Offset: 0x001F83E1
		[DataMember]
		public int SuspendedUnits
		{
			get
			{
				return this.SuspendedUnitsField;
			}
			set
			{
				this.SuspendedUnitsField = value;
			}
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x0600388B RID: 14475 RVA: 0x001FA1EA File Offset: 0x001F83EA
		// (set) Token: 0x0600388C RID: 14476 RVA: 0x001FA1F2 File Offset: 0x001F83F2
		[DataMember]
		public SkuTargetClass TargetClass
		{
			get
			{
				return this.TargetClassField;
			}
			set
			{
				this.TargetClassField = value;
			}
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x0600388D RID: 14477 RVA: 0x001FA1FB File Offset: 0x001F83FB
		// (set) Token: 0x0600388E RID: 14478 RVA: 0x001FA203 File Offset: 0x001F8403
		[DataMember]
		public int WarningUnits
		{
			get
			{
				return this.WarningUnitsField;
			}
			set
			{
				this.WarningUnitsField = value;
			}
		}

		// Token: 0x0400266C RID: 9836
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400266D RID: 9837
		private string AccountNameField;

		// Token: 0x0400266E RID: 9838
		private Guid AccountObjectIdField;

		// Token: 0x0400266F RID: 9839
		private string AccountSkuIdField;

		// Token: 0x04002670 RID: 9840
		private int ActiveUnitsField;

		// Token: 0x04002671 RID: 9841
		private int ConsumedUnitsField;

		// Token: 0x04002672 RID: 9842
		private int LockedOutUnitsField;

		// Token: 0x04002673 RID: 9843
		private ServiceStatus[] ServiceStatusField;

		// Token: 0x04002674 RID: 9844
		private Guid SkuIdField;

		// Token: 0x04002675 RID: 9845
		private string SkuPartNumberField;

		// Token: 0x04002676 RID: 9846
		private Guid[] SubscriptionIdsField;

		// Token: 0x04002677 RID: 9847
		private int SuspendedUnitsField;

		// Token: 0x04002678 RID: 9848
		private SkuTargetClass TargetClassField;

		// Token: 0x04002679 RID: 9849
		private int WarningUnitsField;
	}
}
