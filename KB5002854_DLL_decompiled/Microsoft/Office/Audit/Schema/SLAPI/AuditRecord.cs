using System;
using System.Runtime.Serialization;
using Cil;
using Cil.Events.Internal.Activity;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI;

[DataContract]
public class AuditRecord : BaseAuditRecord
{
	[DataMember(EmitDefaultValue = false, Name = "<ObjectId>")]
	public string ObjectId { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true, Name = "<UserId>")]
	public string UserId { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<ClientIP>")]
	public string ClientIP { get; set; }

	internal static void FillInActivityRecord(ActivityEvent activityEvent, AuditRecord auditRecord)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (activityEvent == null || auditRecord == null)
		{
			return;
		}
		activityEvent.ActivityEventId = auditRecord.Id;
		((ActivityEvent)activityEvent).OrgId = auditRecord.OrganizationId;
		((ActivityEvent)activityEvent).Workload = auditRecord.Workload ?? string.Empty;
		((ActivityEvent)activityEvent).Operation = auditRecord.Operation ?? string.Empty;
		((ActivityEvent)activityEvent).UserKey = auditRecord.UserKey ?? string.Empty;
		((ActivityEvent)activityEvent).UserLogin = auditRecord.UserId ?? string.Empty;
		((ActivityEvent)activityEvent).InferredUserType = NullableEnum.op_Implicit((Enum)(object)ActivityEventHelper.GetInferredUserTypeByUserKey(((ActivityEvent)activityEvent).UserKey));
		((ActivityEvent)activityEvent).IsHeartBeatTenant = ActivityEventHelper.IsHeartBeatTenantByUserLogin(((ActivityEvent)activityEvent).UserLogin);
		activityEvent.FarmId = Guid.Empty;
		activityEvent.Level = string.Empty;
		activityEvent.ItemId = 0;
		((ActivityEvent)activityEvent).SerializedData.Id = auditRecord.Id;
		((ActivityEvent)activityEvent).SerializedData.RecordType = (int)auditRecord.RecordType;
		((ActivityEvent)activityEvent).SerializedData.CreationTime = auditRecord.CreationTime;
		((ActivityEvent)activityEvent).SerializedData.Operation = auditRecord.Operation ?? string.Empty;
		((ActivityEvent)activityEvent).SerializedData.OrganizationId = auditRecord.OrganizationId;
		((ActivityEvent)activityEvent).SerializedData.UserType = (int)auditRecord.UserType;
		((ActivityEvent)activityEvent).SerializedData.UserKey = auditRecord.UserKey ?? string.Empty;
		((ActivityEvent)activityEvent).SerializedData.Workload = auditRecord.Workload ?? string.Empty;
		((ActivityEvent)activityEvent).SerializedData.ResultStatus = auditRecord.ResultStatus ?? string.Empty;
		((ActivityEvent)activityEvent).SerializedData.Version = auditRecord.Version ?? 0;
		((ActivityEvent)activityEvent).SerializedData.Scope = (int)auditRecord.Scope;
		((ActivityEvent)activityEvent).SerializedData.Purpose = (int)auditRecord.Purpose;
		BasicActivityRecord serializedData = ((ActivityEvent)activityEvent).SerializedData;
		BaseActivityRecord val = (BaseActivityRecord)(object)((serializedData is BaseActivityRecord) ? serializedData : null);
		if (val == null)
		{
			return;
		}
		((ActivityRecord)val).ObjectId = auditRecord.ObjectId ?? string.Empty;
		((ActivityRecord)val).UserId = auditRecord.UserId ?? string.Empty;
		((ActivityRecord)val).ClientIp = auditRecord.ClientIP ?? string.Empty;
		((ActivityEvent)activityEvent).ClientIp = ((ActivityRecord)val).ClientIp;
		if (!SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
		{
			if (activityEvent.CorrelationId == Guid.Empty)
			{
				activityEvent.CorrelationId = ((SPMonitoredScope.Current != null) ? SPMonitoredScope.Current.Id : ULS.CorrelationGet());
				val.CorrelationId = activityEvent.CorrelationId;
			}
		}
		else
		{
			val.CorrelationId = activityEvent.CorrelationId;
		}
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
