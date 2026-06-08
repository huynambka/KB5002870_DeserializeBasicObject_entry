using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams
{
	// Token: 0x0200034E RID: 846
	[DataContract]
	public class MicrosoftTeamsAuditRecord : AuditRecord
	{
		// Token: 0x06002837 RID: 10295 RVA: 0x001EB220 File Offset: 0x001E9420
		public MicrosoftTeamsAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftTeams;
			base.Workload = WorkloadType.MicrosoftTeams.ToString();
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06002838 RID: 10296 RVA: 0x001EB242 File Offset: 0x001E9442
		// (set) Token: 0x06002839 RID: 10297 RVA: 0x001EB24A File Offset: 0x001E944A
		[DataMember(EmitDefaultValue = false)]
		public string MessageId { get; set; }

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x0600283A RID: 10298 RVA: 0x001EB253 File Offset: 0x001E9453
		// (set) Token: 0x0600283B RID: 10299 RVA: 0x001EB25B File Offset: 0x001E945B
		[DataMember(EmitDefaultValue = false)]
		public string MeetupId { get; set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x001EB264 File Offset: 0x001E9464
		// (set) Token: 0x0600283D RID: 10301 RVA: 0x001EB26C File Offset: 0x001E946C
		[DataMember(EmitDefaultValue = false)]
		public List<Member> Members { get; set; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600283E RID: 10302 RVA: 0x001EB275 File Offset: 0x001E9475
		// (set) Token: 0x0600283F RID: 10303 RVA: 0x001EB27D File Offset: 0x001E947D
		[DataMember(EmitDefaultValue = false)]
		public string TeamName { get; set; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x001EB286 File Offset: 0x001E9486
		// (set) Token: 0x06002841 RID: 10305 RVA: 0x001EB28E File Offset: 0x001E948E
		[DataMember(EmitDefaultValue = false)]
		public string TeamGuid { get; set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x001EB297 File Offset: 0x001E9497
		// (set) Token: 0x06002843 RID: 10307 RVA: 0x001EB29F File Offset: 0x001E949F
		[DataMember(EmitDefaultValue = false)]
		public string ChannelName { get; set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x001EB2A8 File Offset: 0x001E94A8
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x001EB2B0 File Offset: 0x001E94B0
		[DataMember(EmitDefaultValue = false)]
		public string ChannelGuid { get; set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x001EB2B9 File Offset: 0x001E94B9
		// (set) Token: 0x06002847 RID: 10311 RVA: 0x001EB2C1 File Offset: 0x001E94C1
		[DataMember(EmitDefaultValue = false)]
		public List<KeyValuePair> ExtraProperties { get; set; }

		// Token: 0x06002848 RID: 10312 RVA: 0x001EB2CC File Offset: 0x001E94CC
		public override void Initialize()
		{
			base.Initialize();
			if (this.Members != null)
			{
				foreach (Member member in this.Members)
				{
					member.Initialize();
				}
			}
			if (this.ExtraProperties != null)
			{
				foreach (KeyValuePair keyValuePair in this.ExtraProperties)
				{
					keyValuePair.Initialize();
				}
			}
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x001EB378 File Offset: 0x001E9578
		public override void Validate()
		{
			base.Validate();
			MicrosoftTeamsAuditOperation microsoftTeamsAuditOperation;
			if (!Enum.TryParse<MicrosoftTeamsAuditOperation>(base.Operation, false, out microsoftTeamsAuditOperation))
			{
				throw new InvalidAuditOperationException(base.RecordType, base.Operation);
			}
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x001EB3AD File Offset: 0x001E95AD
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x001EB3B6 File Offset: 0x001E95B6
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
