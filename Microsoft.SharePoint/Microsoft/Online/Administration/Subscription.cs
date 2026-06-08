using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000605 RID: 1541
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "Subscription", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class Subscription : IExtensibleDataObject
	{
		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x060038B3 RID: 14515 RVA: 0x001FA33C File Offset: 0x001F853C
		// (set) Token: 0x060038B4 RID: 14516 RVA: 0x001FA344 File Offset: 0x001F8544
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

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x060038B5 RID: 14517 RVA: 0x001FA34D File Offset: 0x001F854D
		// (set) Token: 0x060038B6 RID: 14518 RVA: 0x001FA355 File Offset: 0x001F8555
		[DataMember]
		public DateTime? DateCreated
		{
			get
			{
				return this.DateCreatedField;
			}
			set
			{
				this.DateCreatedField = value;
			}
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x060038B7 RID: 14519 RVA: 0x001FA35E File Offset: 0x001F855E
		// (set) Token: 0x060038B8 RID: 14520 RVA: 0x001FA366 File Offset: 0x001F8566
		[DataMember]
		public bool? IsTrial
		{
			get
			{
				return this.IsTrialField;
			}
			set
			{
				this.IsTrialField = value;
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x060038B9 RID: 14521 RVA: 0x001FA36F File Offset: 0x001F856F
		// (set) Token: 0x060038BA RID: 14522 RVA: 0x001FA377 File Offset: 0x001F8577
		[DataMember]
		public DateTime? NextLifecycleDate
		{
			get
			{
				return this.NextLifecycleDateField;
			}
			set
			{
				this.NextLifecycleDateField = value;
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x060038BB RID: 14523 RVA: 0x001FA380 File Offset: 0x001F8580
		// (set) Token: 0x060038BC RID: 14524 RVA: 0x001FA388 File Offset: 0x001F8588
		[DataMember]
		public Guid? ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x060038BD RID: 14525 RVA: 0x001FA391 File Offset: 0x001F8591
		// (set) Token: 0x060038BE RID: 14526 RVA: 0x001FA399 File Offset: 0x001F8599
		[DataMember]
		public Guid? OcpSubscriptionId
		{
			get
			{
				return this.OcpSubscriptionIdField;
			}
			set
			{
				this.OcpSubscriptionIdField = value;
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x060038BF RID: 14527 RVA: 0x001FA3A2 File Offset: 0x001F85A2
		// (set) Token: 0x060038C0 RID: 14528 RVA: 0x001FA3AA File Offset: 0x001F85AA
		[DataMember]
		public Guid? OwnerObjectId
		{
			get
			{
				return this.OwnerObjectIdField;
			}
			set
			{
				this.OwnerObjectIdField = value;
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x001FA3B3 File Offset: 0x001F85B3
		// (set) Token: 0x060038C2 RID: 14530 RVA: 0x001FA3BB File Offset: 0x001F85BB
		[DataMember]
		public string OwnerType
		{
			get
			{
				return this.OwnerTypeField;
			}
			set
			{
				this.OwnerTypeField = value;
			}
		}

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x060038C3 RID: 14531 RVA: 0x001FA3C4 File Offset: 0x001F85C4
		// (set) Token: 0x060038C4 RID: 14532 RVA: 0x001FA3CC File Offset: 0x001F85CC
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

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x060038C5 RID: 14533 RVA: 0x001FA3D5 File Offset: 0x001F85D5
		// (set) Token: 0x060038C6 RID: 14534 RVA: 0x001FA3DD File Offset: 0x001F85DD
		[DataMember]
		public Guid? SkuId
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

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x060038C7 RID: 14535 RVA: 0x001FA3E6 File Offset: 0x001F85E6
		// (set) Token: 0x060038C8 RID: 14536 RVA: 0x001FA3EE File Offset: 0x001F85EE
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

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x060038C9 RID: 14537 RVA: 0x001FA3F7 File Offset: 0x001F85F7
		// (set) Token: 0x060038CA RID: 14538 RVA: 0x001FA3FF File Offset: 0x001F85FF
		[DataMember]
		public SubscriptionStatus Status
		{
			get
			{
				return this.StatusField;
			}
			set
			{
				this.StatusField = value;
			}
		}

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x060038CB RID: 14539 RVA: 0x001FA408 File Offset: 0x001F8608
		// (set) Token: 0x060038CC RID: 14540 RVA: 0x001FA410 File Offset: 0x001F8610
		[DataMember]
		public int TotalLicenses
		{
			get
			{
				return this.TotalLicensesField;
			}
			set
			{
				this.TotalLicensesField = value;
			}
		}

		// Token: 0x04002694 RID: 9876
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002695 RID: 9877
		private DateTime? DateCreatedField;

		// Token: 0x04002696 RID: 9878
		private bool? IsTrialField;

		// Token: 0x04002697 RID: 9879
		private DateTime? NextLifecycleDateField;

		// Token: 0x04002698 RID: 9880
		private Guid? ObjectIdField;

		// Token: 0x04002699 RID: 9881
		private Guid? OcpSubscriptionIdField;

		// Token: 0x0400269A RID: 9882
		private Guid? OwnerObjectIdField;

		// Token: 0x0400269B RID: 9883
		private string OwnerTypeField;

		// Token: 0x0400269C RID: 9884
		private ServiceStatus[] ServiceStatusField;

		// Token: 0x0400269D RID: 9885
		private Guid? SkuIdField;

		// Token: 0x0400269E RID: 9886
		private string SkuPartNumberField;

		// Token: 0x0400269F RID: 9887
		private SubscriptionStatus StatusField;

		// Token: 0x040026A0 RID: 9888
		private int TotalLicensesField;
	}
}
