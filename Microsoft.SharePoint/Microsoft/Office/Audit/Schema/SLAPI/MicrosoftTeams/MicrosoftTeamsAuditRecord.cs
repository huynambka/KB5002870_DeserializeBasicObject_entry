using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftTeams
{
	// Token: 0x02000351 RID: 849
	[DataContract]
	public class MicrosoftTeamsAuditRecord : AuditRecord
	{
		// Token: 0x0600285B RID: 10331 RVA: 0x001EB444 File Offset: 0x001E9644
		public MicrosoftTeamsAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftTeams;
			base.Workload = WorkloadType.MicrosoftTeams.ToString();
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600285C RID: 10332 RVA: 0x001EB466 File Offset: 0x001E9666
		// (set) Token: 0x0600285D RID: 10333 RVA: 0x001EB46E File Offset: 0x001E966E
		[DataMember(EmitDefaultValue = false)]
		public string MessageId { get; set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600285E RID: 10334 RVA: 0x001EB477 File Offset: 0x001E9677
		// (set) Token: 0x0600285F RID: 10335 RVA: 0x001EB47F File Offset: 0x001E967F
		[DataMember(EmitDefaultValue = false)]
		public string MeetupId { get; set; }

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x001EB488 File Offset: 0x001E9688
		// (set) Token: 0x06002861 RID: 10337 RVA: 0x001EB490 File Offset: 0x001E9690
		[DataMember(EmitDefaultValue = false)]
		public List<Member> Members { get; set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002862 RID: 10338 RVA: 0x001EB499 File Offset: 0x001E9699
		// (set) Token: 0x06002863 RID: 10339 RVA: 0x001EB4A1 File Offset: 0x001E96A1
		[DataMember(EmitDefaultValue = false, Name = "<TeamName>")]
		public string TeamName { get; set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x001EB4AA File Offset: 0x001E96AA
		// (set) Token: 0x06002865 RID: 10341 RVA: 0x001EB4B2 File Offset: 0x001E96B2
		[DataMember(EmitDefaultValue = false)]
		public string TeamGuid { get; set; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06002866 RID: 10342 RVA: 0x001EB4BB File Offset: 0x001E96BB
		// (set) Token: 0x06002867 RID: 10343 RVA: 0x001EB4C3 File Offset: 0x001E96C3
		[DataMember(EmitDefaultValue = false, Name = "<ChannelName>")]
		public string ChannelName { get; set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06002868 RID: 10344 RVA: 0x001EB4CC File Offset: 0x001E96CC
		// (set) Token: 0x06002869 RID: 10345 RVA: 0x001EB4D4 File Offset: 0x001E96D4
		[DataMember(EmitDefaultValue = false)]
		public string ChannelGuid { get; set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x0600286A RID: 10346 RVA: 0x001EB4DD File Offset: 0x001E96DD
		// (set) Token: 0x0600286B RID: 10347 RVA: 0x001EB4E5 File Offset: 0x001E96E5
		[DataMember(EmitDefaultValue = false)]
		public List<KeyValuePair> ExtraProperties { get; set; }

		// Token: 0x0600286C RID: 10348 RVA: 0x001EB4F0 File Offset: 0x001E96F0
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

		// Token: 0x0600286D RID: 10349 RVA: 0x001EB59C File Offset: 0x001E979C
		public override void Validate()
		{
			base.Validate();
			MicrosoftTeamsAuditOperation microsoftTeamsAuditOperation;
			if (!Enum.TryParse<MicrosoftTeamsAuditOperation>(base.Operation, false, out microsoftTeamsAuditOperation))
			{
				throw new InvalidAuditOperationException(base.RecordType, base.Operation);
			}
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x001EB5D1 File Offset: 0x001E97D1
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
