using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AC7 RID: 10951
	internal sealed class AuditEvent : SqlExtendedEvent
	{
		// Token: 0x1700841F RID: 33823
		// (get) Token: 0x0601A499 RID: 107673 RVA: 0x0094539A File Offset: 0x0094359A
		// (set) Token: 0x0601A49A RID: 107674 RVA: 0x009453A2 File Offset: 0x009435A2
		public DateTime EventTime { get; set; }

		// Token: 0x17008420 RID: 33824
		// (get) Token: 0x0601A49B RID: 107675 RVA: 0x009453AB File Offset: 0x009435AB
		// (set) Token: 0x0601A49C RID: 107676 RVA: 0x009453B3 File Offset: 0x009435B3
		public int SequenceNumber { get; set; }

		// Token: 0x17008421 RID: 33825
		// (get) Token: 0x0601A49D RID: 107677 RVA: 0x009453BC File Offset: 0x009435BC
		// (set) Token: 0x0601A49E RID: 107678 RVA: 0x009453C4 File Offset: 0x009435C4
		public int ActionId { get; set; }

		// Token: 0x17008422 RID: 33826
		// (get) Token: 0x0601A49F RID: 107679 RVA: 0x009453CD File Offset: 0x009435CD
		// (set) Token: 0x0601A4A0 RID: 107680 RVA: 0x009453D5 File Offset: 0x009435D5
		public bool Succeeded { get; set; }

		// Token: 0x17008423 RID: 33827
		// (get) Token: 0x0601A4A1 RID: 107681 RVA: 0x009453DE File Offset: 0x009435DE
		// (set) Token: 0x0601A4A2 RID: 107682 RVA: 0x009453E6 File Offset: 0x009435E6
		public long PermissionBitmask { get; set; }

		// Token: 0x17008424 RID: 33828
		// (get) Token: 0x0601A4A3 RID: 107683 RVA: 0x009453EF File Offset: 0x009435EF
		// (set) Token: 0x0601A4A4 RID: 107684 RVA: 0x009453F7 File Offset: 0x009435F7
		public bool IsColumnPermission { get; set; }

		// Token: 0x17008425 RID: 33829
		// (get) Token: 0x0601A4A5 RID: 107685 RVA: 0x00945400 File Offset: 0x00943600
		// (set) Token: 0x0601A4A6 RID: 107686 RVA: 0x00945408 File Offset: 0x00943608
		public short SessionId { get; set; }

		// Token: 0x17008426 RID: 33830
		// (get) Token: 0x0601A4A7 RID: 107687 RVA: 0x00945411 File Offset: 0x00943611
		// (set) Token: 0x0601A4A8 RID: 107688 RVA: 0x00945419 File Offset: 0x00943619
		public int ServerPrincipalId { get; set; }

		// Token: 0x17008427 RID: 33831
		// (get) Token: 0x0601A4A9 RID: 107689 RVA: 0x00945422 File Offset: 0x00943622
		// (set) Token: 0x0601A4AA RID: 107690 RVA: 0x0094542A File Offset: 0x0094362A
		public int DatabasePrincipalId { get; set; }

		// Token: 0x17008428 RID: 33832
		// (get) Token: 0x0601A4AB RID: 107691 RVA: 0x00945433 File Offset: 0x00943633
		// (set) Token: 0x0601A4AC RID: 107692 RVA: 0x0094543B File Offset: 0x0094363B
		public int TargetServerPrincipalId { get; set; }

		// Token: 0x17008429 RID: 33833
		// (get) Token: 0x0601A4AD RID: 107693 RVA: 0x00945444 File Offset: 0x00943644
		// (set) Token: 0x0601A4AE RID: 107694 RVA: 0x0094544C File Offset: 0x0094364C
		public int TargetDatabasePrincipalId { get; set; }

		// Token: 0x1700842A RID: 33834
		// (get) Token: 0x0601A4AF RID: 107695 RVA: 0x00945455 File Offset: 0x00943655
		// (set) Token: 0x0601A4B0 RID: 107696 RVA: 0x0094545D File Offset: 0x0094365D
		public int ObjectId { get; set; }

		// Token: 0x1700842B RID: 33835
		// (get) Token: 0x0601A4B1 RID: 107697 RVA: 0x00945466 File Offset: 0x00943666
		// (set) Token: 0x0601A4B2 RID: 107698 RVA: 0x0094546E File Offset: 0x0094366E
		public short ClassType { get; set; }

		// Token: 0x1700842C RID: 33836
		// (get) Token: 0x0601A4B3 RID: 107699 RVA: 0x00945477 File Offset: 0x00943677
		// (set) Token: 0x0601A4B4 RID: 107700 RVA: 0x0094547F File Offset: 0x0094367F
		public string SessionServerPrincipalName { get; set; }

		// Token: 0x1700842D RID: 33837
		// (get) Token: 0x0601A4B5 RID: 107701 RVA: 0x00945488 File Offset: 0x00943688
		// (set) Token: 0x0601A4B6 RID: 107702 RVA: 0x00945490 File Offset: 0x00943690
		public string ServerPrincipalName { get; set; }

		// Token: 0x1700842E RID: 33838
		// (get) Token: 0x0601A4B7 RID: 107703 RVA: 0x00945499 File Offset: 0x00943699
		// (set) Token: 0x0601A4B8 RID: 107704 RVA: 0x009454A1 File Offset: 0x009436A1
		public byte[] ServerPrincipalSid { get; set; }

		// Token: 0x1700842F RID: 33839
		// (get) Token: 0x0601A4B9 RID: 107705 RVA: 0x009454AA File Offset: 0x009436AA
		// (set) Token: 0x0601A4BA RID: 107706 RVA: 0x009454B2 File Offset: 0x009436B2
		public string DatabasePrincipalName { get; set; }

		// Token: 0x17008430 RID: 33840
		// (get) Token: 0x0601A4BB RID: 107707 RVA: 0x009454BB File Offset: 0x009436BB
		// (set) Token: 0x0601A4BC RID: 107708 RVA: 0x009454C3 File Offset: 0x009436C3
		public string TargetServerPrincipalName { get; set; }

		// Token: 0x17008431 RID: 33841
		// (get) Token: 0x0601A4BD RID: 107709 RVA: 0x009454CC File Offset: 0x009436CC
		// (set) Token: 0x0601A4BE RID: 107710 RVA: 0x009454D4 File Offset: 0x009436D4
		public byte[] TargetServerPrincipalSid { get; set; }

		// Token: 0x17008432 RID: 33842
		// (get) Token: 0x0601A4BF RID: 107711 RVA: 0x009454DD File Offset: 0x009436DD
		// (set) Token: 0x0601A4C0 RID: 107712 RVA: 0x009454E5 File Offset: 0x009436E5
		public string TargetDatabasePrincipalName { get; set; }

		// Token: 0x17008433 RID: 33843
		// (get) Token: 0x0601A4C1 RID: 107713 RVA: 0x009454EE File Offset: 0x009436EE
		// (set) Token: 0x0601A4C2 RID: 107714 RVA: 0x009454F6 File Offset: 0x009436F6
		public string ServerInstanceName { get; set; }

		// Token: 0x17008434 RID: 33844
		// (get) Token: 0x0601A4C3 RID: 107715 RVA: 0x009454FF File Offset: 0x009436FF
		// (set) Token: 0x0601A4C4 RID: 107716 RVA: 0x00945507 File Offset: 0x00943707
		public string DatabaseName { get; set; }

		// Token: 0x17008435 RID: 33845
		// (get) Token: 0x0601A4C5 RID: 107717 RVA: 0x00945510 File Offset: 0x00943710
		// (set) Token: 0x0601A4C6 RID: 107718 RVA: 0x00945518 File Offset: 0x00943718
		public string SchemaName { get; set; }

		// Token: 0x17008436 RID: 33846
		// (get) Token: 0x0601A4C7 RID: 107719 RVA: 0x00945521 File Offset: 0x00943721
		// (set) Token: 0x0601A4C8 RID: 107720 RVA: 0x00945529 File Offset: 0x00943729
		public string ObjectName { get; set; }

		// Token: 0x17008437 RID: 33847
		// (get) Token: 0x0601A4C9 RID: 107721 RVA: 0x00945532 File Offset: 0x00943732
		// (set) Token: 0x0601A4CA RID: 107722 RVA: 0x0094553A File Offset: 0x0094373A
		public string Statement { get; set; }

		// Token: 0x17008438 RID: 33848
		// (get) Token: 0x0601A4CB RID: 107723 RVA: 0x00945543 File Offset: 0x00943743
		// (set) Token: 0x0601A4CC RID: 107724 RVA: 0x0094554B File Offset: 0x0094374B
		public string AdditionalInformation { get; set; }

		// Token: 0x17008439 RID: 33849
		// (get) Token: 0x0601A4CD RID: 107725 RVA: 0x00945554 File Offset: 0x00943754
		public override string EventName
		{
			get
			{
				return "SecAudit.audit_event";
			}
		}

		// Token: 0x0601A4CE RID: 107726 RVA: 0x0094555C File Offset: 0x0094375C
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
				this.PermissionBitmask = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.IsColumnPermission = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ServerPrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.DatabasePrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.TargetServerPrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.TargetDatabasePrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ClassType = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.SessionServerPrincipalName = value;
				return;
			case 14:
				this.ServerPrincipalName = value;
				return;
			case 15:
				this.ServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 16:
				this.DatabasePrincipalName = value;
				return;
			case 17:
				this.TargetServerPrincipalName = value;
				return;
			case 18:
				this.TargetServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 19:
				this.TargetDatabasePrincipalName = value;
				return;
			case 20:
				this.ServerInstanceName = value;
				return;
			case 21:
				this.DatabaseName = value;
				return;
			case 22:
				this.SchemaName = value;
				return;
			case 23:
				this.ObjectName = value;
				return;
			case 24:
				this.Statement = value;
				return;
			case 25:
				this.AdditionalInformation = value;
				return;
			default:
				return;
			}
		}
	}
}
