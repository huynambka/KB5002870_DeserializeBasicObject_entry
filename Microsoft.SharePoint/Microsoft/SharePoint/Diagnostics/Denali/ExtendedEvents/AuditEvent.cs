using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200282B RID: 10283
	internal sealed class AuditEvent : SqlDenaliExtendedEvent
	{
		// Token: 0x17007569 RID: 30057
		// (get) Token: 0x060184D0 RID: 99536 RVA: 0x009235DA File Offset: 0x009217DA
		// (set) Token: 0x060184D1 RID: 99537 RVA: 0x009235E2 File Offset: 0x009217E2
		public DateTime EventTime { get; set; }

		// Token: 0x1700756A RID: 30058
		// (get) Token: 0x060184D2 RID: 99538 RVA: 0x009235EB File Offset: 0x009217EB
		// (set) Token: 0x060184D3 RID: 99539 RVA: 0x009235F3 File Offset: 0x009217F3
		public int SequenceNumber { get; set; }

		// Token: 0x1700756B RID: 30059
		// (get) Token: 0x060184D4 RID: 99540 RVA: 0x009235FC File Offset: 0x009217FC
		// (set) Token: 0x060184D5 RID: 99541 RVA: 0x00923604 File Offset: 0x00921804
		public int ActionId { get; set; }

		// Token: 0x1700756C RID: 30060
		// (get) Token: 0x060184D6 RID: 99542 RVA: 0x0092360D File Offset: 0x0092180D
		// (set) Token: 0x060184D7 RID: 99543 RVA: 0x00923615 File Offset: 0x00921815
		public bool Succeeded { get; set; }

		// Token: 0x1700756D RID: 30061
		// (get) Token: 0x060184D8 RID: 99544 RVA: 0x0092361E File Offset: 0x0092181E
		// (set) Token: 0x060184D9 RID: 99545 RVA: 0x00923626 File Offset: 0x00921826
		public bool IsColumnPermission { get; set; }

		// Token: 0x1700756E RID: 30062
		// (get) Token: 0x060184DA RID: 99546 RVA: 0x0092362F File Offset: 0x0092182F
		// (set) Token: 0x060184DB RID: 99547 RVA: 0x00923637 File Offset: 0x00921837
		public short SessionId { get; set; }

		// Token: 0x1700756F RID: 30063
		// (get) Token: 0x060184DC RID: 99548 RVA: 0x00923640 File Offset: 0x00921840
		// (set) Token: 0x060184DD RID: 99549 RVA: 0x00923648 File Offset: 0x00921848
		public int ServerPrincipalId { get; set; }

		// Token: 0x17007570 RID: 30064
		// (get) Token: 0x060184DE RID: 99550 RVA: 0x00923651 File Offset: 0x00921851
		// (set) Token: 0x060184DF RID: 99551 RVA: 0x00923659 File Offset: 0x00921859
		public int DatabasePrincipalId { get; set; }

		// Token: 0x17007571 RID: 30065
		// (get) Token: 0x060184E0 RID: 99552 RVA: 0x00923662 File Offset: 0x00921862
		// (set) Token: 0x060184E1 RID: 99553 RVA: 0x0092366A File Offset: 0x0092186A
		public int TargetServerPrincipalId { get; set; }

		// Token: 0x17007572 RID: 30066
		// (get) Token: 0x060184E2 RID: 99554 RVA: 0x00923673 File Offset: 0x00921873
		// (set) Token: 0x060184E3 RID: 99555 RVA: 0x0092367B File Offset: 0x0092187B
		public int TargetDatabasePrincipalId { get; set; }

		// Token: 0x17007573 RID: 30067
		// (get) Token: 0x060184E4 RID: 99556 RVA: 0x00923684 File Offset: 0x00921884
		// (set) Token: 0x060184E5 RID: 99557 RVA: 0x0092368C File Offset: 0x0092188C
		public int ObjectId { get; set; }

		// Token: 0x17007574 RID: 30068
		// (get) Token: 0x060184E6 RID: 99558 RVA: 0x00923695 File Offset: 0x00921895
		// (set) Token: 0x060184E7 RID: 99559 RVA: 0x0092369D File Offset: 0x0092189D
		public short UserDefinedEventId { get; set; }

		// Token: 0x17007575 RID: 30069
		// (get) Token: 0x060184E8 RID: 99560 RVA: 0x009236A6 File Offset: 0x009218A6
		// (set) Token: 0x060184E9 RID: 99561 RVA: 0x009236AE File Offset: 0x009218AE
		public short ClassType { get; set; }

		// Token: 0x17007576 RID: 30070
		// (get) Token: 0x060184EA RID: 99562 RVA: 0x009236B7 File Offset: 0x009218B7
		// (set) Token: 0x060184EB RID: 99563 RVA: 0x009236BF File Offset: 0x009218BF
		public byte[] PermissionBitmask { get; set; }

		// Token: 0x17007577 RID: 30071
		// (get) Token: 0x060184EC RID: 99564 RVA: 0x009236C8 File Offset: 0x009218C8
		// (set) Token: 0x060184ED RID: 99565 RVA: 0x009236D0 File Offset: 0x009218D0
		public string SessionServerPrincipalName { get; set; }

		// Token: 0x17007578 RID: 30072
		// (get) Token: 0x060184EE RID: 99566 RVA: 0x009236D9 File Offset: 0x009218D9
		// (set) Token: 0x060184EF RID: 99567 RVA: 0x009236E1 File Offset: 0x009218E1
		public string ServerPrincipalName { get; set; }

		// Token: 0x17007579 RID: 30073
		// (get) Token: 0x060184F0 RID: 99568 RVA: 0x009236EA File Offset: 0x009218EA
		// (set) Token: 0x060184F1 RID: 99569 RVA: 0x009236F2 File Offset: 0x009218F2
		public byte[] ServerPrincipalSid { get; set; }

		// Token: 0x1700757A RID: 30074
		// (get) Token: 0x060184F2 RID: 99570 RVA: 0x009236FB File Offset: 0x009218FB
		// (set) Token: 0x060184F3 RID: 99571 RVA: 0x00923703 File Offset: 0x00921903
		public string DatabasePrincipalName { get; set; }

		// Token: 0x1700757B RID: 30075
		// (get) Token: 0x060184F4 RID: 99572 RVA: 0x0092370C File Offset: 0x0092190C
		// (set) Token: 0x060184F5 RID: 99573 RVA: 0x00923714 File Offset: 0x00921914
		public string TargetServerPrincipalName { get; set; }

		// Token: 0x1700757C RID: 30076
		// (get) Token: 0x060184F6 RID: 99574 RVA: 0x0092371D File Offset: 0x0092191D
		// (set) Token: 0x060184F7 RID: 99575 RVA: 0x00923725 File Offset: 0x00921925
		public byte[] TargetServerPrincipalSid { get; set; }

		// Token: 0x1700757D RID: 30077
		// (get) Token: 0x060184F8 RID: 99576 RVA: 0x0092372E File Offset: 0x0092192E
		// (set) Token: 0x060184F9 RID: 99577 RVA: 0x00923736 File Offset: 0x00921936
		public string TargetDatabasePrincipalName { get; set; }

		// Token: 0x1700757E RID: 30078
		// (get) Token: 0x060184FA RID: 99578 RVA: 0x0092373F File Offset: 0x0092193F
		// (set) Token: 0x060184FB RID: 99579 RVA: 0x00923747 File Offset: 0x00921947
		public string ServerInstanceName { get; set; }

		// Token: 0x1700757F RID: 30079
		// (get) Token: 0x060184FC RID: 99580 RVA: 0x00923750 File Offset: 0x00921950
		// (set) Token: 0x060184FD RID: 99581 RVA: 0x00923758 File Offset: 0x00921958
		public string DatabaseName { get; set; }

		// Token: 0x17007580 RID: 30080
		// (get) Token: 0x060184FE RID: 99582 RVA: 0x00923761 File Offset: 0x00921961
		// (set) Token: 0x060184FF RID: 99583 RVA: 0x00923769 File Offset: 0x00921969
		public string SchemaName { get; set; }

		// Token: 0x17007581 RID: 30081
		// (get) Token: 0x06018500 RID: 99584 RVA: 0x00923772 File Offset: 0x00921972
		// (set) Token: 0x06018501 RID: 99585 RVA: 0x0092377A File Offset: 0x0092197A
		public string ObjectName { get; set; }

		// Token: 0x17007582 RID: 30082
		// (get) Token: 0x06018502 RID: 99586 RVA: 0x00923783 File Offset: 0x00921983
		// (set) Token: 0x06018503 RID: 99587 RVA: 0x0092378B File Offset: 0x0092198B
		public string Statement { get; set; }

		// Token: 0x17007583 RID: 30083
		// (get) Token: 0x06018504 RID: 99588 RVA: 0x00923794 File Offset: 0x00921994
		// (set) Token: 0x06018505 RID: 99589 RVA: 0x0092379C File Offset: 0x0092199C
		public string AdditionalInformation { get; set; }

		// Token: 0x17007584 RID: 30084
		// (get) Token: 0x06018506 RID: 99590 RVA: 0x009237A5 File Offset: 0x009219A5
		// (set) Token: 0x06018507 RID: 99591 RVA: 0x009237AD File Offset: 0x009219AD
		public string UserDefinedInformation { get; set; }

		// Token: 0x17007585 RID: 30085
		// (get) Token: 0x06018508 RID: 99592 RVA: 0x009237B6 File Offset: 0x009219B6
		public override string EventName
		{
			get
			{
				return "SecAudit.audit_event";
			}
		}

		// Token: 0x06018509 RID: 99593 RVA: 0x009237C0 File Offset: 0x009219C0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.EventTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.SequenceNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ActionId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Succeeded = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.IsColumnPermission = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ServerPrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.DatabasePrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TargetServerPrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.TargetDatabasePrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.UserDefinedEventId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ClassType = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.PermissionBitmask = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 14:
				this.SessionServerPrincipalName = value;
				return;
			case 15:
				this.ServerPrincipalName = value;
				return;
			case 16:
				this.ServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 17:
				this.DatabasePrincipalName = value;
				return;
			case 18:
				this.TargetServerPrincipalName = value;
				return;
			case 19:
				this.TargetServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 20:
				this.TargetDatabasePrincipalName = value;
				return;
			case 21:
				this.ServerInstanceName = value;
				return;
			case 22:
				this.DatabaseName = value;
				return;
			case 23:
				this.SchemaName = value;
				return;
			case 24:
				this.ObjectName = value;
				return;
			case 25:
				this.Statement = value;
				return;
			case 26:
				this.AdditionalInformation = value;
				return;
			case 27:
				this.UserDefinedInformation = value;
				return;
			default:
				return;
			}
		}
	}
}
