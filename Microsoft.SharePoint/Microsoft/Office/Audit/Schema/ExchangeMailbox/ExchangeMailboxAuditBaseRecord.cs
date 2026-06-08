using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox
{
	// Token: 0x020002F5 RID: 757
	[DataContract]
	public abstract class ExchangeMailboxAuditBaseRecord : AuditRecord
	{
		// Token: 0x060024D9 RID: 9433 RVA: 0x001E926B File Offset: 0x001E746B
		protected ExchangeMailboxAuditBaseRecord()
		{
			base.Workload = WorkloadType.Exchange.ToString();
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060024DA RID: 9434 RVA: 0x001E9284 File Offset: 0x001E7484
		// (set) Token: 0x060024DB RID: 9435 RVA: 0x001E928C File Offset: 0x001E748C
		[DataMember(IsRequired = true)]
		public LogonType LogonType { get; set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x060024DC RID: 9436 RVA: 0x001E9295 File Offset: 0x001E7495
		// (set) Token: 0x060024DD RID: 9437 RVA: 0x001E929D File Offset: 0x001E749D
		[DataMember(IsRequired = true)]
		public LogonType InternalLogonType { get; set; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x060024DE RID: 9438 RVA: 0x001E92A6 File Offset: 0x001E74A6
		// (set) Token: 0x060024DF RID: 9439 RVA: 0x001E92AE File Offset: 0x001E74AE
		[DataMember(EmitDefaultValue = false)]
		public Guid? MailboxGuid { get; set; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x060024E0 RID: 9440 RVA: 0x001E92B7 File Offset: 0x001E74B7
		// (set) Token: 0x060024E1 RID: 9441 RVA: 0x001E92BF File Offset: 0x001E74BF
		[DataMember(EmitDefaultValue = false)]
		public string MailboxOwnerUPN { get; set; }

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x060024E2 RID: 9442 RVA: 0x001E92C8 File Offset: 0x001E74C8
		// (set) Token: 0x060024E3 RID: 9443 RVA: 0x001E92D0 File Offset: 0x001E74D0
		[DataMember(EmitDefaultValue = false)]
		public string MailboxOwnerSid { get; set; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x001E92D9 File Offset: 0x001E74D9
		// (set) Token: 0x060024E5 RID: 9445 RVA: 0x001E92E1 File Offset: 0x001E74E1
		[DataMember(EmitDefaultValue = false)]
		public string MailboxOwnerMasterAccountSid { get; set; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x060024E6 RID: 9446 RVA: 0x001E92EA File Offset: 0x001E74EA
		// (set) Token: 0x060024E7 RID: 9447 RVA: 0x001E92F2 File Offset: 0x001E74F2
		[DataMember(EmitDefaultValue = false)]
		public string LogonUserSid { get; set; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x001E92FB File Offset: 0x001E74FB
		// (set) Token: 0x060024E9 RID: 9449 RVA: 0x001E9303 File Offset: 0x001E7503
		[DataMember(EmitDefaultValue = false)]
		public string LogonUserDisplayName { get; set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x001E930C File Offset: 0x001E750C
		// (set) Token: 0x060024EB RID: 9451 RVA: 0x001E9314 File Offset: 0x001E7514
		[DataMember(IsRequired = true)]
		public bool ExternalAccess { get; set; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x060024EC RID: 9452 RVA: 0x001E931D File Offset: 0x001E751D
		// (set) Token: 0x060024ED RID: 9453 RVA: 0x001E9325 File Offset: 0x001E7525
		[DataMember(EmitDefaultValue = false)]
		public string OriginatingServer { get; set; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x060024EE RID: 9454 RVA: 0x001E932E File Offset: 0x001E752E
		// (set) Token: 0x060024EF RID: 9455 RVA: 0x001E9336 File Offset: 0x001E7536
		[DataMember(EmitDefaultValue = false)]
		public string OrganizationName { get; set; }

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x001E933F File Offset: 0x001E753F
		// (set) Token: 0x060024F1 RID: 9457 RVA: 0x001E9347 File Offset: 0x001E7547
		[DataMember(EmitDefaultValue = false)]
		public string ClientInfoString { get; set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x001E9350 File Offset: 0x001E7550
		// (set) Token: 0x060024F3 RID: 9459 RVA: 0x001E9358 File Offset: 0x001E7558
		[DataMember(EmitDefaultValue = false)]
		public string ClientIPAddress { get; set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x001E9361 File Offset: 0x001E7561
		// (set) Token: 0x060024F5 RID: 9461 RVA: 0x001E9369 File Offset: 0x001E7569
		[DataMember(EmitDefaultValue = false)]
		public string ClientMachineName { get; set; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x060024F6 RID: 9462 RVA: 0x001E9372 File Offset: 0x001E7572
		// (set) Token: 0x060024F7 RID: 9463 RVA: 0x001E937A File Offset: 0x001E757A
		[DataMember(EmitDefaultValue = false)]
		public string ClientProcessName { get; set; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x001E9383 File Offset: 0x001E7583
		// (set) Token: 0x060024F9 RID: 9465 RVA: 0x001E938B File Offset: 0x001E758B
		[DataMember(EmitDefaultValue = false)]
		public string ClientVersion { get; set; }

		// Token: 0x060024FA RID: 9466 RVA: 0x001E9394 File Offset: 0x001E7594
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x001E939C File Offset: 0x001E759C
		public override void Validate()
		{
			base.Validate();
		}
	}
}
