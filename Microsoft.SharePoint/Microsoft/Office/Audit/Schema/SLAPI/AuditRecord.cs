using System;
using System.Runtime.Serialization;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI
{
	// Token: 0x02000298 RID: 664
	[DataContract]
	public class AuditRecord : BaseAuditRecord
	{
		// Token: 0x060020AE RID: 8366 RVA: 0x001D73AC File Offset: 0x001D55AC
		internal static void FillInActivityRecord(ActivityEvent activityEvent, AuditRecord auditRecord)
		{
			if (activityEvent == null || auditRecord == null)
			{
				return;
			}
			activityEvent.ActivityEventId = auditRecord.Id;
			activityEvent.OrgId = auditRecord.OrganizationId;
			activityEvent.Workload = auditRecord.Workload ?? string.Empty;
			activityEvent.Operation = auditRecord.Operation ?? string.Empty;
			activityEvent.UserKey = auditRecord.UserKey ?? string.Empty;
			activityEvent.UserLogin = auditRecord.UserId ?? string.Empty;
			activityEvent.InferredUserType = ActivityEventHelper.GetInferredUserTypeByUserKey(activityEvent.UserKey);
			activityEvent.IsHeartBeatTenant = ActivityEventHelper.IsHeartBeatTenantByUserLogin(activityEvent.UserLogin);
			activityEvent.FarmId = Guid.Empty;
			activityEvent.Level = string.Empty;
			activityEvent.ItemId = 0;
			activityEvent.SerializedData.Id = auditRecord.Id;
			activityEvent.SerializedData.RecordType = (int)auditRecord.RecordType;
			activityEvent.SerializedData.CreationTime = auditRecord.CreationTime;
			activityEvent.SerializedData.Operation = auditRecord.Operation ?? string.Empty;
			activityEvent.SerializedData.OrganizationId = auditRecord.OrganizationId;
			activityEvent.SerializedData.UserType = (int)auditRecord.UserType;
			activityEvent.SerializedData.UserKey = auditRecord.UserKey ?? string.Empty;
			activityEvent.SerializedData.Workload = auditRecord.Workload ?? string.Empty;
			activityEvent.SerializedData.ResultStatus = auditRecord.ResultStatus ?? string.Empty;
			activityEvent.SerializedData.Version = auditRecord.Version ?? 0;
			activityEvent.SerializedData.Scope = (int)auditRecord.Scope;
			activityEvent.SerializedData.Purpose = (int)auditRecord.Purpose;
			BaseActivityRecord baseActivityRecord = activityEvent.SerializedData as BaseActivityRecord;
			if (baseActivityRecord != null)
			{
				baseActivityRecord.ObjectId = auditRecord.ObjectId ?? string.Empty;
				baseActivityRecord.UserId = auditRecord.UserId ?? string.Empty;
				baseActivityRecord.ClientIp = auditRecord.ClientIP ?? string.Empty;
				activityEvent.ClientIp = baseActivityRecord.ClientIp;
				if (!SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
				{
					if (activityEvent.CorrelationId == Guid.Empty)
					{
						activityEvent.CorrelationId = ((SPMonitoredScope.Current != null) ? SPMonitoredScope.Current.Id : ULS.CorrelationGet());
						baseActivityRecord.CorrelationId = activityEvent.CorrelationId;
						return;
					}
				}
				else
				{
					baseActivityRecord.CorrelationId = activityEvent.CorrelationId;
				}
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x001D763D File Offset: 0x001D583D
		// (set) Token: 0x060020B1 RID: 8369 RVA: 0x001D7645 File Offset: 0x001D5845
		[DataMember(EmitDefaultValue = false, Name = "<ObjectId>")]
		public string ObjectId { get; set; }

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x001D764E File Offset: 0x001D584E
		// (set) Token: 0x060020B3 RID: 8371 RVA: 0x001D7656 File Offset: 0x001D5856
		[DataMember(EmitDefaultValue = false, IsRequired = true, Name = "<UserId>")]
		public string UserId { get; set; }

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x001D765F File Offset: 0x001D585F
		// (set) Token: 0x060020B5 RID: 8373 RVA: 0x001D7667 File Offset: 0x001D5867
		[DataMember(EmitDefaultValue = false, Name = "<ClientIP>")]
		public string ClientIP { get; set; }

		// Token: 0x060020B6 RID: 8374 RVA: 0x001D7670 File Offset: 0x001D5870
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x001D7678 File Offset: 0x001D5878
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x001D7680 File Offset: 0x001D5880
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
